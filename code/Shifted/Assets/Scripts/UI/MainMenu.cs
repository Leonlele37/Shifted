using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{
    private GameManager gameManager;
    // Start is called before the first frame update
    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
    }
    public  void LoadNextLevel(int level)
    {
        GameManager.Instance.StartFullRun();
        SceneManager.LoadScene(level);
        if (gameManager != null)
        {
            gameManager.levelTime = 0f;
            gameManager.totalTime = 0f;
        }
        
    }
    
    public void QuitGame()
    {
        Debug.Log("Quit!");
        Application.Quit();
    }
    public  void LoadHighscore()
    {
        SceneManager.LoadScene(2);
    }
    public  void LoadTutorial()
    {
        SceneManager.LoadScene(8);
    }

}
