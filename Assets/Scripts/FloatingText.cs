using UnityEngine;
using TMPro;

public class FloatingText : MonoBehaviour
{
    public TextMeshProUGUI text;
    public float moveUpSpeed = 40f;
    public float fadeDuration = 0.8f;

    private CanvasGroup canvasGroup;
    private RectTransform rect;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void Show(Vector3 startPos, string message)
    {
        rect.position = startPos;
        text.text = message;

        StartCoroutine(FadeAndRise());
    }

    private System.Collections.IEnumerator FadeAndRise()
    {
        float t = 0;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;

            // Yukarı kay
            rect.position += Vector3.up * moveUpSpeed * Time.deltaTime;

            // Şeffaflaş
            canvasGroup.alpha = 1 - (t / fadeDuration);

            yield return null;
        }

        Destroy(gameObject);
    }
}