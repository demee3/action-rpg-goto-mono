using Godot;
using System;

public partial class GameLog : VBoxContainer
{
	public static GameLog Instance { get; private set; }


	[Export] public PackedScene EntryPrefab;

	public override void _Ready()
	{
		Instance = this;
	}

	public void AddMessage(string text, Color? color = null)
	{
		var entry = EntryPrefab.Instantiate<LogEntry>();
		
		// Форматируем текст в твоем стиле
		entry.Text = $"> {DateTime.Now:HH:mm:ss} --> {text.ToUpper()}";
		
		if (color.HasValue)
			entry.AddThemeColorOverride("font_color", color.Value);
		else
			entry.AddThemeColorOverride("font_color", new Color(0.4f, 1.0f, 0.4f)); // Твой зеленый по дефолту

		AddChild(entry);
	}
}
