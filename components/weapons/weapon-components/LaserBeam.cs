using Godot;
using System;

public partial class LaserBeam : MeshInstance3D
{
	[Export] public RayCast3D LaserRay; // Твой RayCast из пушки

	public override void _Process(double delta)
	{
		// Приводим Mesh к типу CylinderMesh, чтобы достучаться до Height
		var cylinder = Mesh as CylinderMesh;
		
		if (cylinder == null) return;

		//if (LaserRay.IsColliding())
		//{
			//Vector3 collisionPoint = LaserRay.GetCollisionPoint();
			// Считаем дистанцию от дула до точки удара
			//float distance = GlobalPosition.DistanceTo(collisionPoint);

			// Устанавливаем длину цилиндра
			//cylinder.Height = distance;
			
			// Центрируем меш. В Godot цилиндр растет в обе стороны от центра,
			// поэтому смещаем его на половину длины вперед по локальной оси Z
			//Position = new Vector3(0, 0, -distance / 2f); 
		//}
		//else
		//{
		//float maxDist = 50f;
		//cylinder.Height = maxDist;
		//Position = new Vector3(0, 0, -maxDist / 2f);
		//}
	}
}
