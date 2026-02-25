using Godot;

public partial class HealthComponent : Node
{
	[Export] public float MaxHealth = 100f;
	private float _currentHealth;
	[Signal] public delegate void DamagedEventHandler(float amount, Node attacker);
	[Signal] public delegate void DiedEventHandler();

	public override void _Ready()
	{
		_currentHealth = MaxHealth;
	}

	public void ApplyDamage(float amount, Node attacker)
	{
		_currentHealth -= amount;
		EmitSignal(SignalName.Damaged, amount, attacker);
		//GD.Print($"Враг получил урон! Осталось: {_currentHealth}");

		if (_currentHealth <= 0)
		{
			EmitSignal(SignalName.Died);
		}
	}
}
