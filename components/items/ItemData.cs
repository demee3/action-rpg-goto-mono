using Godot;

[GlobalClass] // ВОТ ЭТА СУКА НУЖНА, чтобы он появился в меню
public partial class ItemData : Resource
{
	[Export] public string ItemName = "Объект";
	[Export] public string LogMessage = "получен доступ к предмету";
	[Export] public Texture2D Icon;
}
