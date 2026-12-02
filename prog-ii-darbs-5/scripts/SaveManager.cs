using Godot;

public partial class SaveManager : Node
{
	private const string ScorePath = "user://score.bin";

	public void SaveScore(int score)
	{
		using FileAccess file = FileAccess.Open(ScorePath, FileAccess.ModeFlags.Write);
		if (file != null)
		{
			file.Store32((uint)score);
			GD.Print($"[SaveManager] Rezultāts {score} saglabāts failā {ScorePath}");
		}
	}

	public int LoadScore()
	{
		using FileAccess file = FileAccess.Open(ScorePath, FileAccess.ModeFlags.Read);
		if (file != null)
		{
			int loaded = (int)file.Get32();
			GD.Print($"[SaveManager] Ielādēts rezultāts: {loaded}");
			return loaded;
		}
		return 0;
	}
}
