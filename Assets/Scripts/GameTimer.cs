using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    public static GameTimer Instance;

    public float timeLeft = 15f;
    public TextMeshProUGUI timerText;

    private bool gameOver = false;
    private Camera cam;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        cam = Camera.main;

        Debug.Log("<color=cyan>[TIMER] Start() çağrıldı. timeLeft = " + timeLeft + "</color>");
    }

    void Update()
    {
        // Oyun başlamadıysa timer çalışmasın
        if (GameController.Instance != null &&
            !GameController.Instance.IsGameRunning())
        {
            return;
        }

        if (gameOver)
        {
            return;
        }

        float before = timeLeft;

        // SAF GERİ SAYIM
        timeLeft -= Time.deltaTime;

        if (timeLeft < 0f)
            timeLeft = 0f;

        // 🔍 DEBUG — zamandaki değişimi izle
        if (Mathf.Floor(before) != Mathf.Floor(timeLeft))
        {
            Debug.Log("<color=yellow>[TIMER] timeLeft = " + Mathf.Ceil(timeLeft) + "</color>");
        }

        // UI
        if (timerText != null)
            timerText.text = Mathf.Ceil(timeLeft).ToString();

        // TAM 0 OLDUĞUNDA
        if (timeLeft <= 0f && !gameOver)
        {
            Debug.LogError("<color=red>🚨 TIMER GameOver TETİKLEDİ — timeLeft = 0</color>");

            gameOver = true;
            GameController.Instance.GameOver();
            return;
        }

        UpdateBackgroundColor();
    }

    public void ResetTimer()
    {
        Debug.Log("<color=magenta>[TIMER] ResetTimer() çağrıldı</color>");

        timeLeft = 15f;
        gameOver = false;

        if (timerText != null)
            timerText.text = Mathf.Ceil(timeLeft).ToString();
    }

    public void AddTime(float amount)
    {
        float before = timeLeft;

        timeLeft += amount;
        if (timeLeft > 15f) timeLeft = 15f;

        Debug.Log("<color=green>[TIMER] AddTime(" + amount + ") → " + before + " → " + timeLeft + "</color>");
    }

    void UpdateBackgroundColor()
    {
        if (cam == null) return;

        float t = Mathf.Clamp01(timeLeft / 15f);
        Color darkGreen = new Color(0.12f, 0.24f, 0.18f);
        Color darkYellow = new Color(0.24f, 0.23f, 0.12f);
        Color darkOrange = new Color(0.24f, 0.15f, 0.12f);
        Color darkRed = new Color(0.24f, 0.12f, 0.12f);

        Color target;

        if (timeLeft > 10f)
            target = Color.Lerp(darkGreen, darkYellow, (15f - timeLeft) / 5f);
        else if (timeLeft > 5f)
            target = Color.Lerp(darkYellow, darkOrange, (10f - timeLeft) / 5f);
        else
            target = Color.Lerp(darkOrange, darkRed, (5f - timeLeft) / 5f);

        cam.backgroundColor = Color.Lerp(cam.backgroundColor, target, Time.deltaTime * 3f);
    }
}