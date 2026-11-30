
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    public static GameController Instance { get; private set; }

    public int Score { get; private set; }
    public int Lives { get; private set; }
    public int CurrentLevel { get; private set; }
    public string GameResult { get; private set; }
    public int startingLives = 3;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void StartNewGame()
    {
        Score = 0;
        Lives = startingLives;
        CurrentLevel = 1;
        GameResult = "";
    }

    public void AddScore(int points)
    {
        Score += points;

        if (CurrentLevel == 1 && Score >= 3200)
        {
            CompleteLevel();
        }
        else if (CurrentLevel == 2 && Score >= 6400)
        {
            EndGame(true);
        }
    }

    public void LoseLife()
    {
        Lives--;

        if (Lives <= 0)
        {
            EndGame(false);
        }
    }

    public void CompleteLevel()
    {
        if (CurrentLevel == 1)
        {
            CurrentLevel = 2;
            SceneManager.LoadScene("Level2");
        }
        else
        {
            EndGame(true);
        }
    }

    public void EndGame(bool won)
    {
        GameResult = won ? "You Win!" : "Game Over";
        SceneManager.LoadScene("MainMenu");
    }
}
