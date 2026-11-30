
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    private Label resultLabel;
    private void OnEnable()
    {
        UIDocument uiDocument = GetComponent<UIDocument>();
        Button startButton = uiDocument.rootVisualElement.Q<Button>("StartButton");
        resultLabel = uiDocument.rootVisualElement.Q<Label>("ResultMessage");

        startButton.clicked += StartGame;

        if (GameController.Instance != null)
        {
            resultLabel.text = GameController.Instance.GameResult;
        }
    }

    private void StartGame()
    {
        GameController.Instance.StartNewGame();
        SceneManager.LoadScene("Level1");
    }
}

