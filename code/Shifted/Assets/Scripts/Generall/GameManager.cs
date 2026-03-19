using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public GameObject playerPrefab;
    public Transform respawnPoint;
    private CameraFollow cameraFollow;
    private float startTime;
    private bool isRunning;
    public bool isFullRun;
    
    private float bestTime;
    private float currentTime;
    
    private float totalStartTime;
    private float levelStartTime;
    public float totalTime;
    public float levelTime;
    
    private string filePath;
    public GameData gameData;
    private GameObject player;

    public string playerName;

    public AudioClip commonTrack; // The shared music track for scenes 0, 1, 2, and 3
    public AudioClip level1Music;
    public AudioClip level2Music;
    public AudioClip level3Music;
    private AudioSource audioSource;

    // New variable for controlling the volume
    [Range(0.0f, 1.0f)] 
    public float musicVolume = 0.35f; // Default volume

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        cameraFollow = Camera.main.GetComponent<CameraFollow>();

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.loop = true; // Ensure the music loops
        audioSource.volume = musicVolume; // Set the initial volume
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        GameObject startPointObject = GameObject.Find("StartPoint");
        if (startPointObject != null)
        {
            respawnPoint = startPointObject.transform;
        }
        PlayMusicForScene(scene.name);
    }


    private void Start()
    {
        totalStartTime = Time.time;
        levelStartTime = Time.time;
        filePath = Path.Combine(Application.persistentDataPath, "gamedata.json");
        LoadData();
    }

    void Update()
    {
        UpdateTimers();
    }

    public void UpdateSpawn(Transform checkpoint)
    {
        respawnPoint = checkpoint;
    }

    public void StartLevelTimer()
    {
        levelStartTime = Time.time;
    }

    public void UpdateTimers()
    {
        if (isFullRun)
        {
            totalTime = Time.time - totalStartTime;
        }
        levelTime = Time.time - levelStartTime;
    }

    public float GetTotalTime()
    {
        return totalTime;
    }

    public float GetLevelTime()
    {
        return levelTime;
    }

    public void SaveData()
    {
        string json = JsonConvert.SerializeObject(gameData, Formatting.Indented);
        File.WriteAllText(filePath, json);
    }

    public void LoadData()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            gameData = JsonConvert.DeserializeObject<GameData>(json);
        }
        else
        {
            gameData = new GameData();
        }
    }

    public void AddPlayerTime(int level, string playerName, float levelTime, float totalTime)
    {
        if (!gameData.levels.ContainsKey(level))
        {
            gameData.levels[level] = new LevelData();
        }

        List<PlayerData> bestPlayers = gameData.levels[level].bestPlayers;

        PlayerData existingPlayerData = bestPlayers.FirstOrDefault(p => p.playerName == playerName);
        if (existingPlayerData != null)
        {
            if (levelTime < existingPlayerData.levelTime)
            {
                existingPlayerData.levelTime = levelTime;
                existingPlayerData.totalTime = totalTime;
            }
        }
        else
        {
            bestPlayers.Add(new PlayerData(playerName, levelTime, totalTime));
        }

        bestPlayers.Sort((p1, p2) => p1.levelTime.CompareTo(p2.levelTime));

        if (bestPlayers.Count > 10)
        {
            bestPlayers.RemoveAt(bestPlayers.Count - 1);
        }
       

        SaveData();
    }

    public void AddOverallPlayerTime(string playerName, float totalTime)
    {
        PlayerData existingPlayerData = gameData.bestOverallPlayers.FirstOrDefault(p => p.playerName == playerName);
        if (existingPlayerData != null)
        {
            if (totalTime < existingPlayerData.totalTime)
            {
                existingPlayerData.totalTime = totalTime;
            }
        }
        else
        {
            gameData.bestOverallPlayers.Add(new PlayerData(playerName, 0, totalTime));
        }

        gameData.bestOverallPlayers.Sort((p1, p2) => p1.totalTime.CompareTo(p2.totalTime));

        if (gameData.bestOverallPlayers.Count > 10)
        {
            gameData.bestOverallPlayers.RemoveAt(gameData.bestOverallPlayers.Count - 1);
        }

        SaveData();
    }

    public void OnLevelCompleted(int level)
    {
        float levelTime = GetLevelTime();
        float totalTime = GetTotalTime();

        AddPlayerTime(level, playerName, levelTime, totalTime);

        if (isFullRun)
        {
            if (IsLastLevel(level))
            {
                AddOverallPlayerTime(playerName, totalTime);
                LoadMainMenu();
            }
            else
            {
                StartLevelTimer();
            }
        }
        else
        {
            LoadMainMenu();
        }
    }

    private bool IsLastLevel(int level)
    {
        return level == 7; 
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void StartFullRun()
    {
        isFullRun = true;
        totalStartTime = Time.time;
        StartLevelTimer();
    }

    public void StartSingleLevel()
    {
        isFullRun = false;
        StartLevelTimer();
    }

    public void SetPlayerName(string name)
    {
        playerName = name;

        TMPDisplayPlayerName displayPlayerName = FindObjectOfType<TMPDisplayPlayerName>();
        if (displayPlayerName != null)
        {
            displayPlayerName.OnPlayerNameChanged();
        }
    }

    private void PlayMusicForScene(string sceneName)
    {
        AudioClip clipToPlay = null;

        switch (sceneName)
        {
            case "MainMenu":
            case "EnterName":
            case "Records":
            case "Level2":
            case "Level3":
            case "Records 1":
                clipToPlay = commonTrack;
                break;
            case "Level 1":
            case "Level 4":
                clipToPlay = level1Music;
                break;
            case "Level 2":
            case "Tutorial":
                clipToPlay = level2Music;
                break;
            case "Level 3":
            case "Level 5":
                clipToPlay = level3Music;
                break;
          
            default:
                break;
        }

        if (clipToPlay != null && audioSource.clip != clipToPlay)
        {
            audioSource.clip = clipToPlay;
            audioSource.Play();
        }
    }
}
