using Godot;
using System;

public partial class Weapon : Node3D
{
	private AnimationTree _playerAnimTree;
	private OmniLight3D _flash;
	private double _shootTimer = 0;



	[Export] public float FireRate = 0.15f;
	[Export] public float Damage = 35.0f;
	[Export] public float ImpactForce = 21.0f; // Увеличил для заметности
	
	[Export] public Node3D LaserBeam;
	[Export] public RayCast3D ShotRay;
	[Export] public PackedScene BloodEffect;
	[Export] public PackedScene BloodDecalScene;

	public override void _Ready()
	{
		_flash = GetNodeOrNull<OmniLight3D>("Muzzle/MuzzleFlash");
		if (_flash != null) _flash.Visible = false;
		
		if (ShotRay == null) ShotRay = GetNodeOrNull<RayCast3D>("Muzzle/Node3D/RayCast3D");
	}

	public void Setup(AnimationTree animTree)
	{
		_playerAnimTree = animTree;
	}

	public override void _Process(double delta)
	{
		if (_shootTimer > 0) _shootTimer -= delta;
	}

	public void SetAiming(bool isAiming)
	{
		if (LaserBeam != null) LaserBeam.Visible = isAiming;
	}

	public void TryShoot()
	{
		if (_shootTimer > 0) return;
		_shootTimer = FireRate;

		if (_playerAnimTree != null)
		{
			_playerAnimTree.Set("parameters/ShootPunch/request", (int)AnimationNodeOneShot.OneShotRequest.Fire);
		}
	}

	public void ActualFire()
	{
		ShowMuzzleFlash();
		
		if (ShotRay != null)
		{
			 ShotRay.ForceRaycastUpdate();

			if (ShotRay.IsColliding())
			{
				var target = ShotRay.GetCollider() as Node3D;
				Vector3 hitPos = ShotRay.GetCollisionPoint();
				Vector3 hitNormal = ShotRay.GetCollisionNormal();
				Vector3 shootDir = -ShotRay.GlobalTransform.Basis.Z.Normalized();

				GD.Print($"Попадание в: {target.Name}");

				// 1. Ищем Unit или HealthComponent
				// Проверяем самого колайдера и его родителя (на случай если попали в кость или меш)
				var health = target.GetNodeOrNull<HealthComponent>("HealthComponent") 
						  ?? target.GetParent().GetNodeOrNull<HealthComponent>("HealthComponent");
				
				
				
				if (health != null)
				{
					var myFather = GetParent().GetParent().GetParent().GetParent().GetParent().GetParent().GetParent() as Player;;
					//GameLog.Instance.AddMessage($"ОБНАРУЖЕН: {myFather.Name_}");
					health.ApplyDamage(Damage, myFather);
					SpawnBlood(hitPos, shootDir, hitNormal);
					
					// 2. Если у цели есть метод для получения импульса (Unit.cs)
					var unit = health.GetParent() as Unit; 
					if (unit != null)
					{
						unit.ApplyHitImpulse(shootDir * ImpactForce);
					}
				}


				// 3. Прямой импульс, если попали в уже существующую физ-кость
				if (target is PhysicalBone3D bone)
				{
					bone.ApplyCentralImpulse(shootDir * ImpactForce);
				}


				if (target is RigidBody3D rb)
				{
					// Прикладываем импульс в точку попадания, чтобы объект мог закрутиться
					// shootDir * ImpactForce — сила и направление
					// hitPos - rb.GlobalPosition — вектор от центра объекта к точке попадания
					rb.ApplyCentralImpulse(shootDir * ImpactForce * 20.0f);
					GD.Print($"Физический импульс приложен к: {rb.Name}");
				}
				//else if (target is PhysicalBone3D bone)
				//{
				//	bone.ApplyCentralImpulse(shootDir * ImpactForce);
				//}






			}
		}
		//GD.Print("БУМ!");
	}

	// Остальные методы без изменений (SpawnBlood, ShowMuzzleFlash)
	private void SpawnBlood(Vector3 pos, Vector3 shootDir, Vector3 hitNormal)
	{
		if (BloodEffect == null) return;
		var blood = BloodEffect.Instantiate<GpuParticles3D>();
		GetTree().Root.AddChild(blood);
		blood.GlobalPosition = pos;
		blood.LookAt(pos - shootDir, Vector3.Up);
		blood.Emitting = true;
		// Удаляем после завершения
		GetTree().CreateTimer(2.5f).Timeout += () => blood.QueueFree();
		
		var decal = BloodDecalScene.Instantiate<Decal>();
		GetTree().Root.AddChild(decal);
		decal.GlobalPosition = pos + hitNormal * 0.01f;
		decal.Size = new Vector3(5.5f, 5.5f, 5.5f);

		//if (hitNormal.Length() > 0.1f)
		//{
			//// Если нормаль почти совпадает с вектором "Вверх", используем "Вперед" как вспомогательный
			//Vector3 up = Mathf.Abs(hitNormal.Dot(Vector3.Up)) > 0.99f ? Vector3.Forward : Vector3.Up;
			//decal.LookAt(pos - hitNormal, up);
		//}
					
				
		//GetTree().Root.AddChild(blood);
		//blood.GlobalPosition = pos;
	}

	private async void ShowMuzzleFlash()
	{
		CameraHandler.Instance.Shake(0.1f, 0.15f);
		if (_flash == null) return;
		_flash.Visible = true;
		await ToSignal(GetTree().CreateTimer(0.05), "timeout");
		_flash.Visible = false;
	}
}
