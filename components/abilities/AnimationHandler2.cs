using Godot;
using System;

public partial class AnimationHandler2 : Node
{
	[Export] public int TargetFps = 16;
	[Export] public NodePath AnimationTreePath;
	[Export] public NodePath MeshPath;
	[Export] public NodePath SkeletonPath;
	[Export] public float AimSmoothSpeed = 15.0f;
	[Export] public string TorsoBoneName = "tweak_spine.003";

	private AnimationTree _animTree;
	private AnimationNodeStateMachinePlayback _stateMachine;
	private Node3D _mesh;
	private Skeleton3D _skeleton;

	private double _accumulator = 0.0;
	private float _lastMeshAngle = 0.0f;
	private float _currentTorsoAngle = 0.0f;
	private float _currentWeaponWeight = 0.0f;
	private bool _isLooting = false;

	public override void _Ready()
	{
		_animTree = GetNode<AnimationTree>(AnimationTreePath);
		_mesh = GetNode<Node3D>(MeshPath);
		_skeleton = GetNode<Skeleton3D>(SkeletonPath);

		var playbackKey = "parameters/movingStates/playback";
		var playbackObj = _animTree.Get(playbackKey);
		if (playbackObj.VariantType != Variant.Type.Nil)
			_stateMachine = playbackObj.As<AnimationNodeStateMachinePlayback>();

		_animTree.ProcessCallback = AnimationTree.AnimationProcessCallback.Manual;
		_animTree.Active = true;
	}

	public void UpdateVisuals(Vector3 velocity, bool isSprinting, bool hasWeapon, Vector2 lookInput, bool isLooting, float delta)
	{
		if (_animTree == null || _stateMachine == null || _skeleton == null) return;

		_isLooting = isLooting;

		// --- ПЕРЕКЛЮЧЕНИЕ СОСТОЯНИЯ ---
		// Используем transition_request со строкой или индексом. 
		// Если в AnimationTree входы названы "action" и "looting", используем их:
		string request = _isLooting ? "looting" : "action";
		_animTree.Set("parameters/looting_state/transition_request", request);

		if (_isLooting)
		{
			// Плавно убираем оружие и выравниваем торс во время лутания
			_currentWeaponWeight = Mathf.Lerp(_currentWeaponWeight, 0.0f, delta * AimSmoothSpeed);
			_currentTorsoAngle = Mathf.LerpAngle(_currentTorsoAngle, 0.0f, delta * AimSmoothSpeed);
			_animTree.Set("parameters/UpperBodyMix/blend_amount", _currentWeaponWeight);
		}
		else
		{
			UpdateMovementAndAim(velocity, hasWeapon, lookInput, delta);
		}

		// --- ОБНОВЛЕНИЕ КАДРОВ (Target FPS) ---
		_accumulator += delta;
		float frameTime = 1.0f / TargetFps;

		if (_accumulator >= frameTime)
		{
			_animTree.Advance((float)_accumulator);
			
			if (!_isLooting)
			{
				float smoothedY = (float)Mathf.LerpAngle(_mesh.Rotation.Y, _lastMeshAngle, 0.5f);
				_mesh.Rotation = new Vector3(0, smoothedY, 0);
			}

			ApplyTorsoRotation();
			_accumulator = 0.0;
		}
	}

	private void UpdateMovementAndAim(Vector3 velocity, bool hasWeapon, Vector2 lookInput, float delta)
	{
		float speed = new Vector2(velocity.X, velocity.Z).Length();

		if (speed < 0.2f) _stateMachine.Travel("idle-0");
		else
		{
			_stateMachine.Travel("walk");
			Vector3 localVel = velocity.Rotated(Vector3.Up, -_mesh.GlobalRotation.Y);
			_animTree.Set("parameters/movingStates/walk/blend_position", new Vector2(localVel.X, -localVel.Z));
		}

		float targetWeight = hasWeapon ? 1.0f : 0.0f;
		_currentWeaponWeight = Mathf.Lerp(_currentWeaponWeight, targetWeight, delta * AimSmoothSpeed);
		_animTree.Set("parameters/UpperBodyMix/blend_amount", _currentWeaponWeight);

		if (speed > 0.1f) _lastMeshAngle = Mathf.Atan2(velocity.X, velocity.Z);

		float targetTorsoAngle = 0.0f;
		if (hasWeapon && lookInput.Length() > 0.1f)
		{
			float lookAngle = Mathf.Atan2(-lookInput.X, -lookInput.Y);
			targetTorsoAngle = Mathf.AngleDifference(_lastMeshAngle, lookAngle);
		}
		_currentTorsoAngle = Mathf.LerpAngle(_currentTorsoAngle, targetTorsoAngle, delta * AimSmoothSpeed);
	}

	private void ApplyTorsoRotation()
	{
		int boneIdx = _skeleton.FindBone(TorsoBoneName);
		if (boneIdx != -1)
		{
			Quaternion rot = new Quaternion(Vector3.Up, _currentTorsoAngle);
			_skeleton.SetBonePoseRotation(boneIdx, rot);
			
			int spine001Idx = _skeleton.FindBone("DEF-spine.001");
			if (spine001Idx != -1) _skeleton.SetBonePoseRotation(spine001Idx, rot);
		}
	}
}
