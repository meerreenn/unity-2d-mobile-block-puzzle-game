using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    public static GameController Instance { get; private set; }

    private bool gameRunning = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;
        gameRunning = true;

        Debug.Log("<color=cyan>[GC] GameController.Start()</color>");

        if (GameTimer.Instance != null)
            GameTimer.Instance.ResetTimer();

        if (GameScore.Instance != null)
            GameScore.Instance.ResetScore();
    }

    public bool IsGameRunning()
    {
        return gameRunning;
    }

    public void GameOver()
    {
        Debug.LogError("<color=red>❌ GAMEOVER ÇAĞRILDI! STACK TRACE ↓↓↓</color>\n" + 
                       new System.Diagnostics.StackTrace());

        if (!gameRunning) return;

        gameRunning = false;

        Time.timeScale = 1f;
        SceneManager.LoadScene("GameOverScene");
    }

    public void RestartGame()
    {
        gameRunning = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameScene");
    }
}