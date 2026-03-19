using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerNameInput : MonoBehaviour
{
    public TMP_InputField nameInputField;
    public Button submitButton;
    public TextMeshProUGUI feedbackText; // Reference to the feedback text UI

    private void Start()
    {
        submitButton.onClick.AddListener(OnSubmitName);
        feedbackText.text = "Enter name"; // Ensure the feedback text is empty initially
    }

    private void OnSubmitName()
    {
        string playerName = nameInputField.text;
        if (string.IsNullOrWhiteSpace(playerName))
        {
            feedbackText.text = "Please enter a valid name.";
            feedbackText.color = Color.red; // Set feedback color to red for an error
        }
        else
        {
            GameManager.Instance.SetPlayerName(playerName);
            feedbackText.text = "Name submitted successfully!";
            feedbackText.color = Color.green; // Set feedback color to green for success
        }
    }
}