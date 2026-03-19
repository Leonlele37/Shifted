using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OverallTime : MonoBehaviour
{
    public GameObject scorePanel;
    public TextMeshProUGUI scoreText;
    public GameData gameData;
    
    
    void Start()
    {
        LoadData();
        ShowOverallScores();
    }

    
    private void LoadData()
    {
        string filePath = System.IO.Path.Combine(Application.persistentDataPath, "gamedata.json");
        if (System.IO.File.Exists(filePath))
        {
            string json = System.IO.File.ReadAllText(filePath);
            gameData = JsonConvert.DeserializeObject<GameData>(json);
        }
        else
        {
            gameData = new GameData();
        }
    }
    public void ShowOverallScores()
    {
        
        List<PlayerData> bestOverallPlayers = gameData.bestOverallPlayers;
        int place = 1; // Start with place 1
        foreach (var player in bestOverallPlayers)
        {
            int minutes = (int)(player.totalTime / 60);
            int seconds = (int)(player.totalTime % 60);

            string colorTag;
            string sizeTagStart;
            string sizeTagEnd = "</size>";

            if (place == 1)
            {
                colorTag = "<color=#FFD700>"; // Gold
                sizeTagStart = "<size=22>"; // Largest size
            }
            else if (place == 2)
            {
                colorTag = "<color=#C0C0C0>"; // Silver
                sizeTagStart = "<size=20>"; // Medium size
            }
            else if (place == 3)
            {
                colorTag = "<color=#CD7F32>"; // Bronze
                sizeTagStart = "<size=18>"; // Smaller size
            }
            else
            {
                colorTag = "<color=#FFFFFF>"; // Default (White or no color)
                sizeTagStart = "<size=16>"; // Default small size
            }

            scoreText.text += $"{colorTag}{sizeTagStart}{place}. {player.playerName}: {minutes:D2}:{seconds:D2}{sizeTagEnd}</color> \n";
            place++; // Increment the place counter
        }
    }
    public  void LoadNextLevel(int level)
    {
        GameManager.Instance.StartFullRun();
        SceneManager.LoadScene(level);
    }
}
