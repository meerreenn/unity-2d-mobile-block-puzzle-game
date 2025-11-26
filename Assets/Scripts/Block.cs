using System.Collections;
using UnityEngine;

public class Block : MonoBehaviour
{
    private SpriteRenderer sr;

    [Header("BLOCK COLOR")]
    public Color blockColor;
    private Color originalColor;
    private Vector3 originalScale;

    [Header("GRID POSITION")]
    public int gridX;
    public int gridY;

    public enum PowerType { None, Rocket, Bomb }
    public PowerType powerType = PowerType.None;

    public enum RocketDirection { None, Horizontal, Vertical }
    public RocketDirection rocketDirection = RocketDirection.None;

    public bool isPowerup => powerType != PowerType.None;

    [Header("SPRITES")]
    public Sprite normalSprite;
    public Sprite rocketSprite;
    public Sprite bombSprite;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        originalScale = transform.localScale;
    }

    public void SetColor(Color c)
    {
        blockColor = c;
        originalColor = c;

        sr.sprite = normalSprite;
        sr.color = c;

        powerType = PowerType.None;
        rocketDirection = RocketDirection.None;

        transform.localScale = originalScale;
    }

    public void Highlight(bool on)
    {
        if (on)
        {
            sr.color = Color.white;
            transform.localScale = originalScale * 1.15f;
        }
        else
        {
            sr.color = originalColor;
            transform.localScale = originalScale;
        }
    }

    public IEnumerator ExplodeAndDestroy()
    {
        float t = 0f;
        float duration = 0.15f;

        Vector3 startScale = transform.localScale;
        Vector3 endScale = startScale * 0.2f;

        Color startColor = sr.color;
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 0);

        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            transform.localScale = Vector3.Lerp(startScale, endScale, t);
            sr.color = Color.Lerp(startColor, endColor, t);
            yield return null;
        }

        Destroy(gameObject);
    }

    public void MakeRocket(bool horizontal)
    {
        powerType = PowerType.Rocket;
        rocketDirection = horizontal ? RocketDirection.Horizontal : RocketDirection.Vertical;

        sr.sprite = rocketSprite;
        sr.color = Color.white;
        transform.localScale = originalScale;

        // Roket OLUŞTUĞU AN +3 sn
        if (GameTimer.Instance != null)
            GameTimer.Instance.AddTime(3f);
    }

    public void MakeBomb()
    {
        powerType = PowerType.Bomb;
        sr.sprite = bombSprite;
        sr.color = Color.white;
        transform.localScale = originalScale;

        // Bomba OLUŞTUĞU AN +5 sn
        if (GameTimer.Instance != null)
            GameTimer.Instance.AddTime(5f);
    }

    void OnMouseDown()
    {
        BlockSelector.Instance.SelectBlock(this);
    }
}