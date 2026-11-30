
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    private Label resultLabel;
    private Label finalScoreLabel;

    private void OnEnable()
    {
        UIDocument uiDocument = GetComponent<UIDocument>();

        Button startButton = uiDocument.rootVisualElement.Q<Button>("StartButton");
        resultLabel = uiDocument.rootVisualElement.Q<Label>("ResultMessage");
        finalScoreLabel = uiDocument.rootVisualElement.Q<Label>("FinalScoreLabel");

        startButton.clicked += StartGame;

        if (GameController.Instance != null)
        {
            resultLabel.text = GameController.Instance.GameResult;
            finalScoreLabel.text = "Final Score: " + GameController.Instance.Score;
        }
        else
        {
            resultLabel.text = "";
            finalScoreLabel.text = "";
        }
    }

    private void StartGame()
    {
        GameController.Instance.StartNewGame();
        SceneManager.LoadScene("Level1");
    }
}
    