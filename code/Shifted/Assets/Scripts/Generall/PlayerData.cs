using System;
using System.Collections.Generic;

[Serializable]
public class PlayerData
{
    public string playerName;
    public float levelTime;
    public float totalTime;

    public PlayerData(string playerName, float levelTime, float totalTime)
    {
        this.playerName = playerName;
        this.levelTime = levelTime;
        this.totalTime = totalTime;
    }
}

[Serializable]
public class LevelData
{
    public List<PlayerData> bestPlayers = new List<PlayerData>();
}

[Serializable]
public class GameData
{
    public Dictionary<int, LevelData> levels = new Dictionary<int, LevelData>();
    public List<PlayerData> bestOverallPlayers = new List<PlayerData>();
}