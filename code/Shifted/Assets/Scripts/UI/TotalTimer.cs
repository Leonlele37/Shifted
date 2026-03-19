using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TotalTimer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timerText;
    private GameManager gameManager;
        

    private void Start()
    {
        
        gameManager = FindObjectOfType<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (gameManager != null)
        {
            if (gameManager.isFullRun)
            {
                float time = gameManager.totalTime;
                int minutes = Mathf.FloorToInt(time / 60f);
                int seconds = Mathf.FloorToInt(time % 60f);
                timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
            }
            else
            {
                timerText.text = "Single Run";
            }
        }
        else
        {
            gameManager = FindObjectOfType<GameManager>();
            Debug.LogWarning("GameManager reference not set in Timer.");
        }
    }
}
