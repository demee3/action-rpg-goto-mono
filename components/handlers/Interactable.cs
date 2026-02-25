using Godot;
using System;

public partial class Interactable : StaticBody3D
{
	[Export] public string ObjectName = "Объект";
	[Export] public string ActionText = "ВЗАИМОДЕЙСТВИЕ";
	[Export] public float InteractionTime = 1.5f;

	public virtual bool CanInteract(Player player) => true;
	public virtual void SetHighlight(bool enabled) { }
	public abstract void OnInteractionComplete(Player player);
}
