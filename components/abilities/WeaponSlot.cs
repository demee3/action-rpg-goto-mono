using Godot;

//public partial class WeaponComponent : Node3D
//{
	//[Export] public float Damage = 10.0f;
	//[Export] public float Range = 100.0f;
	//[Export] public float FireRate = 0.2f; // Задержка между выстрелами
//
	//private RayCast3D _rayCast;
	//private double _timer = 0;
//
	//public override void _Ready()
	//{
		//// Создаем программно или ищем RayCast
		//_rayCast = GetNode<RayCast3D>("RayCast3D");
		//_rayCast.TargetPosition = new Vector3(0, 0, -Range); // Стреляем вперед
	//}
//
	//public void Shoot()
	//{
		//if (!_rayCast.IsColliding()) return;
//
		//var target = _rayCast.GetCollider();
		////GD.Print($"Попал в: {target.GetName()}");
//
		//// Если у объекта есть метод Damage, вызываем его
		//if (target.HasMethod("TakeDamage"))
		//{
			//target.Call("TakeDamage", Damage);
		//}
	//}
//}
