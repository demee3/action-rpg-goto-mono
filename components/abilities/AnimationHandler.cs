using Godot;
using System;

public partial class AnimationHandler : Node
{
	[Export] public int TargetFps = 16;
	[Export] public NodePath AnimationTreePath;
	[Export] public NodePath MeshPath;
	[Export] public float AimSmoothSpeed = 10.0f;

	private AnimationTree _animTree;
	private AnimationNodeStateMachinePlayback _stateMachine; // Для управления стейтами
	private Node3D _mesh;
	private double _accumulator = 0.0;
	private float _lastAngle = 0.0f;
	private float _currentWeaponWeight = 0.0f;

	public override void _Ready()
	{
		_animTree = GetNode<AnimationTree>(AnimationTreePath);
		_mesh = GetNode<Node3D>(MeshPath);

		// Достаем контроллер стейт-машины (проверь путь в инспекторе, если менял название нод)
		_stateMachine = (AnimationNodeStateMachinePlayback)_animTree.Get("parameters/movingStates/playback");

		_animTree.ProcessCallback = AnimationTree.AnimationProcessCallback.Manual;
		_animTree.Active = true;
	}

	// Добавим Vector2 lookInput, чтобы знать куда направлен правый стик/мышь
	public void UpdateVisuals(Vector3 velocity, bool isSprinting, bool hasWeapon, Vector2 lookInput, float delta)
	{
		if (_animTree == null || _stateMachine == null) return;

		float speed = new Vector2(velocity.X, velocity.Z).Length();

		// 1. УПРАВЛЕНИЕ СТЕЙТАМИ (Idle vs Move)
		if (speed < 0.2f)
		{
			_stateMachine.Travel("idle-0");
		}
		else
		{
			_stateMachine.Travel("walk"); // Твой BlendSpace2D внутри стейт-машины

			// Считаем локальную скорость для стрейфов
			// Нам нужно знать, куда мы идем относительно взгляда (Mesh.Rotation)
			Vector3 relativeDir = velocity.Rotated(Vector3.Up, -_mesh.GlobalRotation.Y).Normalized();
			
			// Закидываем X и Z в BlendSpace2D (там где мы расставляли точки)
			// parameters/movingStates/walk/blend_position - путь может отличаться, проверь в AnimationTree
			_animTree.Set("parameters/movingStates/walk/blend_position", new Vector2(relativeDir.X, -relativeDir.Z));
		}

		// 2. ПЛАВНОЕ ПРИЦЕЛИВАНИЕ (Твой старый код)
		float targetWeight = hasWeapon ? 1.0f : 0.0f;
		_currentWeaponWeight = Mathf.Lerp(_currentWeaponWeight, targetWeight, delta * AimSmoothSpeed);
		_animTree.Set("parameters/UpperBodyMix/blend_amount", _currentWeaponWeight);

		// 3. ЛОГИКА ПОВОРОТА (Японский стиль)
		if (hasWeapon && lookInput.Length() > 0.1f)
		{
			// Если целимся — поворачиваемся за правым стиком
			_lastAngle = Mathf.Atan2(-lookInput.X, -lookInput.Y);
		}
		else if (speed > 0.1f)
		{
			// Если просто бежим — поворачиваемся по вектору движения
			_lastAngle = Mathf.Atan2(velocity.X, velocity.Z);
		}

		// 4. "РВАНЫЙ ФРЕЙМРЕЙТ"
		_accumulator += delta;
		float frameTime = 1.0f / TargetFps;

		if (_accumulator >= frameTime)
		{
			_animTree.Advance((float)_accumulator);
			
			// Поворачиваем только Y
			float newY = (float)Mathf.LerpAngle(_mesh.Rotation.Y, _lastAngle, 0.5f);
			_mesh.Rotation = new Vector3(_mesh.Rotation.X, newY, _mesh.Rotation.Z);

			_accumulator = 0.0;
		}
	}
}
