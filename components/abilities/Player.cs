using Godot;
using System;

public partial class Player : CharacterBody3D, IEntity
{
	private MovementHandler _movement;
	private AnimationHandler2 _animate;
	private CameraHandler _cameraHandler;
	
	[Export] public string Name_ { get; set; } = "Драугнов";
	[Export] public PackedScene InitialWeapon;
	private Weapon _currentWeapon;

	[Export] public RayCast3D InteractRay;
	[Export] public ProgressBar LootProgressBar;
	
	private float _lootProgress = 0.0f;
	public bool IsInteracting = false; 
	
	// Ссылка на любой интерактивный объект
	private Interactable _currentInteractable;

	public override void _Ready()
	{
		_movement = GetNode<MovementHandler>("MovementHandler");
		_animate = GetNode<AnimationHandler2>("AnimationHandler2");
		_cameraHandler = GetNode<CameraHandler>("CameraHandler");

		if (InitialWeapon == null)
			InitialWeapon = GD.Load<PackedScene>("res://components/weapons/pistol-0.tscn");
		
		if (InitialWeapon != null) EquipWeapon(InitialWeapon);
		if (LootProgressBar != null) LootProgressBar.Visible = false;
	}

	private void HandleLooting(float delta)
	{
		// 1. ПРОВЕРКА ЛУЧА (RAYCAST)
		if (InteractRay.IsColliding())
		{
			var collider = InteractRay.GetCollider();
			
			// Пытаемся получить базовый класс взаимодействия
			if (collider is Interactable interactable)
			{
				// Если мы навели на НОВЫЙ объект
				if (_currentInteractable != interactable)
				{
					ClearLootHover(); // Снимаем подсветку со старого
					_currentInteractable = interactable;
					_currentInteractable.SetHighlight(true);
					
					GameLog.Instance.AddMessage($"ОБНАРУЖЕН: {_currentInteractable.ObjectName}");
				}

				// Логика НАЧАЛА взаимодействия (нажатие F)
				if (Input.IsActionJustPressed("interact_key") && !IsInteracting)
				{
					// Проверяем, можно ли вообще юзать этот объект (напр. не пуст ли он)
					if (interactable.CanInteract(this)) 
					{
						IsInteracting = true;
						_lootProgress = 0.0f;
						GameLog.Instance.AddMessage($"{interactable.ActionText}...", new Color(0.8f, 0.8f, 1.0f));
					}
				}
			}
			else { ClearLootHover(); }
		}
		else { ClearLootHover(); }

		// 2. ЛОГИКА ПРОГРЕССА (УДЕРЖАНИЕ)
		if (IsInteracting && _currentInteractable != null)
		{
			// Если игрок отпустил кнопку — сбрасываем (опционально)
			if (!Input.IsActionPressed("interact_key"))
			{
				FinishLooting();
				return;
			}

			_lootProgress += delta;
			
			if (LootProgressBar != null)
			{
				LootProgressBar.Visible = true;
				// Время берем из самого объекта!
				LootProgressBar.Value = (_lootProgress / _currentInteractable.InteractionTime) * 100f;
			}

			// УСПЕШНОЕ ЗАВЕРШЕНИЕ
			if (_lootProgress >= _currentInteractable.InteractionTime) 
			{
				_currentInteractable.OnInteractionComplete(this);
				FinishLooting();
			}
		}
	}

	private void ClearLootHover()
	{
		if (_currentInteractable != null)
		{
			_currentInteractable.SetHighlight(false);
			_currentInteractable = null;
		}
		
		// Если мы не в процессе взаимодействия, прячем бар
		if (!IsInteracting && LootProgressBar != null) 
			LootProgressBar.Visible = false;
	}

	private void FinishLooting()
	{
		IsInteracting = false;
		_lootProgress = 0.0f;
		if (LootProgressBar != null) LootProgressBar.Visible = false;
	}

	public override void _PhysicsProcess(double delta)
	{
		float fDelta = (float)delta;
		HandleLooting(fDelta);

		// Блокируем движение при взаимодействии
		Vector2 inputDir = IsInteracting ? Vector2.Zero : Input.GetVector("move_left", "move_right", "move_up", "move_down");
		_movement.HandleMovement(this, inputDir, fDelta);

		Vector2 lookDirection = Input.GetVector("look_left", "look_right", "look_up", "look_down");
		bool hasWeapon = Input.IsActionPressed("test_aim") && !IsInteracting; 

		_animate.UpdateVisuals(
			Velocity, 
			_movement.IsSprinting, 
			hasWeapon, 
			lookDirection, 
			IsInteracting, 
			fDelta
		);

		if (_currentWeapon != null)
		{
			_currentWeapon.SetAiming(hasWeapon);
			if (hasWeapon && Input.IsActionJustPressed("attack_key")) _currentWeapon.TryShoot();
		}

		MoveAndSlide();
		
		// Обновление камеры
		if (IsInteracting)
			_cameraHandler.SetMode(CameraHandler.CameraMode.Interact);
		else if (_movement.IsSprinting && Velocity.Length() > 1.0f)
			_cameraHandler.SetMode(CameraHandler.CameraMode.Sprint);
		else
			_cameraHandler.SetMode(CameraHandler.CameraMode.Normal);
	}

	public void EquipWeapon(PackedScene weaponScene)
	{
		Node3D weaponSlot = GetNode<Node3D>("visuals/character-1/rig/Skeleton3D/BoneAttachment3D/weapon_slot");
		foreach (Node child in weaponSlot.GetChildren()) child.QueueFree();
		Weapon newWeapon = weaponScene.Instantiate<Weapon>();
		weaponSlot.AddChild(newWeapon);
		newWeapon.Setup(GetNode<AnimationTree>("AnimationTree"));
		_currentWeapon = newWeapon;
	}
	
	public void AnimationTriggerFire()
	{
		if (_currentWeapon != null) _currentWeapon.ActualFire();
	}
}
