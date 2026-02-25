using Godot;
using System;

public partial class LogEntry : Label
{
	public override void _Ready()
	{
		// Создаем твин для плавного появления и исчезновения
		var tween = CreateTween();
		
		// 1. Появление: вылетает слева направо (опционально) и проявляется
		SelfModulate = new Color(1, 1, 1, 0); // Начинаем с прозрачного
		tween.TweenProperty(this, "self_modulate:a", 1.0f, 0.3f);
		
		// 2. Ожидание и исчезновение
		tween.TweenInterval(4.0f); // Сколько висит текст
		tween.TweenProperty(this, "self_modulate:a", 0.0f, 1.5f); // Плавное затухание
		
		// 3. Самоуничтожение
		tween.Finished += () => QueueFree();
	}
}
