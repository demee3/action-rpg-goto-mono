using Godot;
using System;

public partial class LootableCorpse : StaticBody3D
{
	[Export] public Godot.Collections.Array<ItemData> LootItems = new();
	public bool IsLooted = false;
	private InteractionHighlighter _highlighter; // Наш класс из прошлого ответа

	public override void _Ready()
	{
		var mesh = GetNode<MeshInstance3D>("visuals/character-1/rig/Skeleton3D/toan/toan");
		_highlighter = new InteractionHighlighter(mesh);
	}

	public override void SetHighlight(bool enabled) => _highlighter.SetHighlight(enabled);

	public override void OnInteractionComplete(Player player)
	{
		if (IsLooted) return;
		IsLooted = true;
		
		foreach (var item in LootItems)
		{
			GameLog.Instance.AddMessage($">> ИЗЪЯТО: {item.ItemName}", new Color(0.0f, 1.0f, 0.15f));
		}
		if (LootItems.Count == 0) GameLog.Instance.AddMessage("ОБЪЕКТ ПУСТ");
		
		SetHighlight(false);
	}
}
