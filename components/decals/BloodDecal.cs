using Godot;
using System;

public partial class BloodDecal : Decal {
	public override void _Ready() {
		// Плавное исчезновение через 30 секунд
		var tween = CreateTween();
		tween.TweenProperty(this, "modulate:a", 0.0f, 10.0f).SetDelay(20.0f);
		tween.Finished += () => QueueFree();
	}
}
