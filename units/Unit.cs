using Godot;
using System;

public partial class Unit : CharacterBody3D, IEntity
{
	[Export] public string Name_ { get; set; } = "Инженер СКЗИ";
	[Export] public PackedScene CorpsePrefab;
	// Заменяем Array<ItemData> на обычный массив

	[Export] public ItemData[] LootPool;
	private HealthComponent _health;
	private Skeleton3D _skeleton;
	private AnimationPlayer _animPlayer;
	//private AnimationTree _animTree;
	private PhysicalBoneSimulator3D _simulator; // Выносим в переменную
	public IEntity attacker;

	public float gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();
	private bool _isDead = false;
	private Vector3 _pendingImpulse = Vector3.Zero;

	public override void _Ready()
	{
		_health = GetNode<HealthComponent>("HealthComponent");
		// Автоматический поиск скелета и симулятора, чтобы не гадать с путями
		_skeleton = GetNodeOrNull<Skeleton3D>("visuals/character-1/rig/Skeleton3D");
		
		_animPlayer = GetNodeOrNull<AnimationPlayer>("AnimationPlayer") 
				  ?? GetNodeOrNull<AnimationPlayer>("visuals/character-1/AnimationPlayer");

		if (_animPlayer != null)
		{
			// Запускаем idle. Убедись, что имя анимации в плеере совпадает!
			_animPlayer.Play("animations-0/idle-0"); 
		}
		
		if (_skeleton != null)
		{
			// Симулятор обычно лежит ПРЯМО внутри скелета
			_simulator = _skeleton.GetNodeOrNull<PhysicalBoneSimulator3D>("PhysicalBoneSimulator3D");
		}
		//_animTree = GetNodeOrNull<AnimationTree>("AnimationTree") ?? GetNodeOrNull<AnimationTree>("visuals/AnimationTree");
		if (_health != null) _health.Died += OnDeath;
		
		_health = GetNode<HealthComponent>("HealthComponent");

		if (_health != null) 
		{
			_health.Damaged += OnDamaged;
			_health.Died += OnDeath; 
		}
		
	}

	public override void _PhysicsProcess(double delta)
	{
		if (!_isDead)
		{
			Vector3 velocity = Velocity;
			if (!IsOnFloor()) velocity.Y -= gravity * (float)delta;
			Velocity = velocity;
			MoveAndSlide();
		}
	}

	private void SpawnCorpse()
	{
		GD.PrintErr("make COPRSE!");
		if (CorpsePrefab == null)
		{
			GD.PrintErr("Unit: Не назначен CorpsePrefab!");
			return;
		}

		// Инстанцируем сцену трупа
		var corpseInstance = CorpsePrefab.Instantiate<LootableCorpse>();
		
		// Добавляем в дерево сцены (на уровень выше, чтобы труп не удалился вместе с юнитом)
		GetParent().AddChild(corpseInstance);
		
		// Копируем трансформ
		corpseInstance.GlobalPosition = this.GlobalPosition;
		corpseInstance.GlobalRotation = this.GlobalRotation;

		// Передаем лут. Так как в LootableCorpse мы использовали Godot.Collections.Array,
		// конвертируем наш массив обратно при передаче.
		if (LootPool != null)
		{
			corpseInstance.LootItems = new Godot.Collections.Array<ItemData>(LootPool);
		}
	}
	
	public void Die()
	{
 
		
		GameLog.Instance.AddMessage($"{attacker.Name_} ликвидировал {this.Name_}");
		//GameLog.Instance.AddMessage($"{killerName} ликвидировал {this.Name_}", new Color(1.0f, 0.0f, 0.0f));
		
	
		//GameLog.Instance.AddMessage($"{attacker.Name} , new Color(1.0f, 0.0f, 0.0f));
		SpawnCorpse();
		QueueFree(); // Удаляем живого врага
	}
	
	// Этот метод вызывается ПРИ КАЖДОМ попадании
	public void OnDamaged(float amount, Node dmg_attacker)
	{
	// Пытаемся превратить Node в IEntity (Cast)
		if (dmg_attacker is IEntity entity)
		{
			// Теперь компилятор спокоен: мы точно знаем, что это IEntity
			attacker = entity;
			GD.Print($"{attacker.Name_} наносит {amount} урона!");
		}
		else
		{
			// Если урон нанес объект без интерфейса (например, упал кирпич или зона)
			GD.Print($"Объект {dmg_attacker?.Name} нанес урон, но он не зарегистрирован как IEntity");
		}
		//attacker = dmg_attacker;
		//GD.Print($"{attacker.Name_}  наносит {amount} урона!");
		// Тут можно реализовать логику:
		// - Повернуть врага к атакующему
		// - Установить атакующего как текущую цель (Агро)
		// - Спавнить искры/кровь
	}
	
	public void ApplyHitImpulse(Vector3 impulse)
	{
		_pendingImpulse = impulse;
	}

	private void OnDeath() => OnDeathWithImpulse(_pendingImpulse);

	public void OnDeathWithImpulse(Vector3 bulletDirection)
{
	if (_isDead) return;
	_isDead = true;

	GD.Print("СМЕРТЬ: Активация физики костей.");

	// 1. Останавливаем анимацию
	if (_animPlayer != null) _animPlayer.Stop();

	// 2. Отключаем капсулу
	var capsule = GetNodeOrNull<CollisionShape3D>("CollisionShape3D");
	if (capsule != null) capsule.SetDeferred(CollisionShape3D.PropertyName.Disabled, true);
	
	Die();
	// 3. Активируем регдолл
	if (_skeleton != null)
	{
		if (_simulator != null) 
		{
			_simulator.Active = true;
			_skeleton.PhysicalBonesStartSimulation();

			Vector3 force = bulletDirection.Length() > 0.1f ? bulletDirection : Vector3.Back * 5f;

			// ВАЖНО: Ищем кости ВНУТРИ симулятора
			foreach (var child in _simulator.GetChildren())
			{
				if (child is PhysicalBone3D bone)
				{
					GD.Print($"Импульс приложен к: {bone.Name}");
					bone.ApplyCentralImpulse(force + Vector3.Up * 2.5f);
				}
			}
		}
		else
		{
			GD.PrintErr("Ошибка: PhysicalBoneSimulator3D не найден!");
		}
	}
}
}
