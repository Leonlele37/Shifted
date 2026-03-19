using UnityEngine;
using TMPro;

public class TMPDisplayPlayerName : MonoBehaviour
{
    public TMP_Text playerNameText;  // Reference to the TMP text component

    void Start()
    {
        UpdatePlayerName();
    }

    void UpdatePlayerName()
    {
        // Ensure GameManager.Instance and playerName are not null
        if (GameManager.Instance != null && !string.IsNullOrEmpty(GameManager.Instance.playerName))
        {
            playerNameText.text = $"Currently playing as {GameManager.Instance.playerName}";
        }
        else
        {
            playerNameText.text = "ENTER NAME !";
        }
    }

    // If player name changes dynamically, you might need this method to be public and call it after changing the player name
    public void OnPlayerNameChanged()
    {
        UpdatePlayerName();
    }
}