using Godot.Collections;
using Godot;

public partial class FileDemo : Node
{
	private const string TextPath = "user://save.txt";

	public override void _Ready()
	{
		// 1. Ierakstām tekstu failā user://save.txt
		using (FileAccess writeFile = FileAccess.Open(TextPath, FileAccess.ModeFlags.Write))
		{
			if (writeFile != null)
			{
				writeFile.StoreString("Sveiks, fails! Šis teksts glabājas diskā.");
			}
		}

		// 2. Nolasām tekstu atpakaļ no faila
		using (FileAccess readFile = FileAccess.Open(TextPath, FileAccess.ModeFlags.Read))
		{
			if (readFile != null)
			{
				string content = readFile.GetAsText();
				GD.Print("[FileDemo] Nolasītais teksts: ", content);
			}
		}

		GD.Print("[FileDemo] Pilnais ceļš diskā: ", ProjectSettings.GlobalizePath("user://"));

		SaveManager saveManager = new();
		saveManager.SaveJson("Anna", 5, 150);
		Dictionary loaded = saveManager.LoadJson();
		string name = loaded["player_name"].AsString();
		int level = loaded["level"].AsInt32();
		int score = loaded["score"].AsInt32();

		GD.Print($"[FileDemo] Ielādēts — Spēlētājs: {name}, Līmenis: {level} (+1 = {level + 1}), Punkti: {score}");

		saveManager.SaveScore(150);
		int savedScore = saveManager.LoadScore();
		GD.Print("[FileDemo] Pašreizējais rekords: ", savedScore);
	}
}
