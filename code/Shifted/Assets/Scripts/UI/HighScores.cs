using System.Collections.Generic;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HighScores : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public GameData gameData;
    public int level;

    private void Start()
    {
        LoadData();
        ShowLevelScores(level);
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

    public void ShowLevelScores(int level)
    {
        
        scoreText.text = ""; // Uncomment if needed to clear previous content

        if (gameData.levels.ContainsKey(level))
        {
            List<PlayerData> bestPlayers = gameData.levels[level].bestPlayers;
            int place = 1; // Start with place 1
            foreach (var player in bestPlayers)
            {
                int minutes = (int)(player.levelTime / 60);
                int seconds = (int)(player.levelTime % 60);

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
        else
        {
            scoreText.text += "No data available.";
        }
    }
    
    public void LoadMainMenu()
    {
        // Assuming you have a method to load the main menu scene
        SceneManager.LoadScene("MainMenu");
    }
    public void LoadThisLevel(int level)
    {
        GameManager.Instance.StartSingleLevel();
        SceneManager.LoadScene(level);
    }
    public void LoadOtherRecords(int records)
    {
        SceneManager.LoadScene(records);
    }
}