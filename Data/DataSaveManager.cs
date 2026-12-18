using Godot;
using System;
using System.Text.Json;


public class GameData
{
	public int HighScore{get;set;}
}

public sealed class DataSaveManager
{
	private readonly string _savePath = "user://savedata.json";
	public GameData Data = new GameData(); 
	private static readonly Lazy<DataSaveManager> _instance = 
		new Lazy<DataSaveManager>(() => new DataSaveManager());

	// Global access point
	public static DataSaveManager Instance => _instance.Value;

	private DataSaveManager()
	{
		LoadGame();
	}

	public void SaveGame()
	{
		string jsonString = JsonSerializer.Serialize(Data);
		using var file = FileAccess.Open(_savePath, FileAccess.ModeFlags.Write);
		file.StoreString(jsonString);
		GD.Print("Game Saved!");
	}

	private void LoadGame()
	{
		if (FileAccess.FileExists(_savePath))
		{
			using var file = FileAccess.Open(_savePath, FileAccess.ModeFlags.Read);
			string jsonString = file.GetAsText();
			Data = JsonSerializer.Deserialize<GameData>(jsonString);
			GD.Print("Game Loaded!");
			GD.Print("High Score: " + Data.HighScore.ToString());
			
		}else
		{
			GD.Print("No save file found. Creating a new one with default values...");
			SaveGame(); 
		}
	}
}
