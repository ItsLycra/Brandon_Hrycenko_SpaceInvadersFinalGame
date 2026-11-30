using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    private void OnEnable()
    {
        UIDocument uiDocument = GetComponent<UIDocument>();
        Button startButton = uiDocument.rootVisualElement.Q<Button>("StartButton");
        startButton.clicked += StartGame;
    }
    private void StartGame()
    {
        GameController.Instance.StartNewGame();
        SceneManager.LoadScene("Level1");
    }

}
