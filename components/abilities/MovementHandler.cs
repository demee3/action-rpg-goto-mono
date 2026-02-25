using Godot;

public partial class MovementHandler : Node
{
	[Export] public float WalkSpeed = 5.0f;
	[Export] public float SprintSpeed = 9.0f; // Лимит скорости при спринте
	[Export] public float JumpVelocity = 4.5f;

	public float CurrentSpeed { get; private set; }
	public bool IsSprinting { get; private set; }

	public void HandleMovement(CharacterBody3D body, Vector2 inputDir, float delta)
	{
		Vector3 velocity = body.Velocity;

		if (!body.IsOnFloor())
			velocity += body.GetGravity() * delta;

		if (Input.IsActionJustPressed("ui_accept") && body.IsOnFloor())
			velocity.Y = JumpVelocity;

		// Проверяем зажат ли спринт (обычно Shift)
		IsSprinting = Input.IsActionPressed("sprint_key"); // Не забудь добавить "sprint" в Input Map!
		CurrentSpeed = IsSprinting ? SprintSpeed : WalkSpeed;

		Vector3 direction = (body.Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
		
		if (direction != Vector3.Zero)
		{
			velocity.X = direction.X * CurrentSpeed;
			velocity.Z = direction.Z * CurrentSpeed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(velocity.X, 0, CurrentSpeed);
			velocity.Z = Mathf.MoveToward(velocity.Z, 0, CurrentSpeed);
		}

		body.Velocity = velocity;
	}
}
