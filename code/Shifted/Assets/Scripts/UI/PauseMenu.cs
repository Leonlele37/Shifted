using System;
using UnityEngine;
using UnityEngine.SceneManagement;
public class PauseMenu : MonoBehaviour
{
    public static bool isPaused = false;

   

    private void OnEnable()
    {
        Time.timeScale = 0f;
        isPaused = true;
       
    }

    private void OnDisable()
    {
        Time.timeScale = 1f;
        isPaused = false;
        
    }
    public void LoadMainMenu ()
    {
        Debug.Log("test");
        SceneManager.LoadScene(0);
    }
}