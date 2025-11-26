using UnityEngine;

public class ColorFlowBackground : MonoBehaviour
{
    public float speed = 0.4f;  // Renk geçiş hızı

    private Camera cam;
    private float t = 0f;

    // Parlak renk paleti
    private Color[] colors = new Color[]
    {
        new Color(0.20f, 0.60f, 1.00f), // Mavi
        new Color(1.00f, 0.30f, 0.60f), // Pembe
        new Color(0.70f, 0.40f, 1.00f), // Mor
        new Color(1.00f, 0.60f, 0.20f), // Turuncu
        new Color(1.00f, 0.90f, 0.20f), // Sarı
        new Color(0.20f, 0.80f, 0.40f)  // Yeşil
    };

    private int currentIndex = 0;
    private int nextIndex = 1;

    void Start()
    {
        cam = Camera.main;
        cam.backgroundColor = colors[currentIndex];
    }

    void Update()
    {
        t += Time.deltaTime * speed;

        cam.backgroundColor = Color.Lerp(colors[currentIndex], colors[nextIndex], t);

        if (t >= 1f)
        {
            t = 0f;
            currentIndex = nextIndex;
            nextIndex = (nextIndex + 1) % colors.Length;
        }
    }
}