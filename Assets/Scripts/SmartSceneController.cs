using UnityEngine;
using UnityEngine.SceneManagement;

public class SmartSceneController : MonoBehaviour
{
    public void RestartGame()
    {
        SceneManager.LoadScene("GameScene");
    }
}