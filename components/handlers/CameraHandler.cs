using Godot;
using System;

public partial class CameraHandler : Node
{
	// Ссылка для вызова из других скриптов: CameraHandler.Instance.Shake(...)
	public static CameraHandler Instance { get; private set; }

	[Export] public Camera3D Camera;
	[Export] public float DefaultFov = 41.0f;
	[Export] public float SprintFov = 52.0f;
	[Export] public float InteractFov = 35.0f;
	[Export] public float LerpSpeed = 5.0f; // Увеличил, чтобы FOV менялся заметнее

	public enum CameraMode { Normal, Sprint, Interact }
	private CameraMode _currentMode = CameraMode.Normal;

	public override void _Ready()
	{
		Instance = this;
		
		// Если камера не назначена в инспекторе, попробуем найти её в детях
		if (Camera == null) Camera = GetNodeOrNull<Camera3D>("Camera3D");
	}

	public void SetMode(CameraMode mode) => _currentMode = mode;

	public async void Shake(float intensity, float duration)
	{
		if (Camera == null) return;

		// Трясем локальную позицию самой камеры относительно этого узла
		Vector3 originalPos = Camera.Position;
		float elapsed = 0.0f;
		RandomNumberGenerator rng = new RandomNumberGenerator();

		while (elapsed < duration)
		{
			Camera.Position = originalPos + new Vector3(
				rng.RandfRange(-intensity, intensity),
				rng.RandfRange(-intensity, intensity),
				0
			);
			
			elapsed += (float)GetProcessDeltaTime();
			await ToSignal(GetTree(), "process_frame");
		}

		Camera.Position = originalPos;
	}

	public override void _Process(double delta)
	{
		if (Camera == null) return;

		float targetFov = _currentMode switch
		{
			CameraMode.Sprint => SprintFov,
			CameraMode.Interact => InteractFov,
			_ => DefaultFov
		};

		Camera.Fov = Mathf.Lerp(Camera.Fov, targetFov, (float)delta * LerpSpeed);
	}
}
