using UnityEngine;

public class CameraAutoFitFixed : MonoBehaviour
{
    public Camera cam;
    public GridManager grid;
    public float padding = 0.7f; // kenar boşluğu

    void Start()
    {
        if (cam == null) cam = Camera.main;

        // Blok world boyutu
        float blockSize = grid.blockPrefab.GetComponent<SpriteRenderer>().bounds.size.x;
        float cellSize = blockSize + grid.spacing;

        // Grid toplam genişliği
        float gridWorldWidth = cellSize * grid.gridWidth;

        // Ekran oranı
        float aspect = (float)Screen.width / Screen.height;

        // Kamera world genişliği
        float worldHeight = cam.orthographicSize * 2f;
        float worldWidth = worldHeight * aspect;

        // Grid sığmıyorsa kamera büyür
        if (gridWorldWidth + padding > worldWidth)
        {
            float neededOrtho = (gridWorldWidth + padding) / (2f * aspect);
            cam.orthographicSize = neededOrtho;
        }

        // Grid yatay ortalanır
        Vector3 p = grid.transform.position;
        p.x = 0;
        grid.transform.position = p;
    }
}