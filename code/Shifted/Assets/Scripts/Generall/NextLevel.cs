using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NextLevel : MonoBehaviour
{
    private PlayerController player;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            GameManager gameManager = GameManager.Instance;
            gameManager.OnLevelCompleted(SceneManager.GetActiveScene().buildIndex);
            LoadNextLevel(SceneManager.GetActiveScene().buildIndex + 1);
         
        }
    }
    public  void LoadNextLevel(int level)
    {
        if (GameManager.Instance.isFullRun)
        {
            if (level >= 8)
            {SceneManager.LoadScene(0);
            
            }
            else
            {
                SceneManager.LoadScene(level);
            }
        }
        
        else
        {
            SceneManager.LoadScene(0);
        }
    }
}
