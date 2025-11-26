
using System.Collections;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance;

    [Header("Prefabs")]
    public GameObject blockPrefab;
    public GameObject rocketFlyPrefab;
    public GameObject bombExplosionPrefab;

    [Header("Grid Settings")]
    public int gridWidth = 5;
    public int gridHeight = 7;
    public float spacing = 0.2f;  // world-space boşluk

    public Block[,] grid;

    public Color[] colors = new Color[]
    {
        new Color(0.95f, 0.3f, 0.4f),
        new Color(1f, 0.8f, 0.2f),
        new Color(0.3f, 0.8f, 0.4f),
        new Color(0.3f, 0.6f, 1f),
        new Color(0.8f, 0.4f, 1f),
    };

    void Awake() => Instance = this;

    void Start()
    {
        grid = new Block[gridWidth, gridHeight];
        GenerateGrid();
    }

    // ✔✔✔ DÜZELTİLMİŞ WorldPos — blok boyutunu ve spacing'i doğru kullanır
    public Vector3 WorldPos(int x, int y)
    {
        float blockSize = blockPrefab.GetComponent<SpriteRenderer>().bounds.size.x;

        // Bir hücrenin toplam world-space genişliği = blok + spacing
        float cellSize = blockSize + spacing;

        float startX = -(gridWidth * cellSize) / 2f + cellSize / 2f;
        float startY = -(gridHeight * cellSize) / 2f + cellSize / 2f;

        return new Vector3(startX + x * cellSize, startY + y * cellSize, 0);
    }

    void GenerateGrid()
    {
        for (int x = 0; x < gridWidth; x++)
            for (int y = 0; y < gridHeight; y++)
                SpawnNewBlock(x, y, false);
    }

    public void SpawnNewBlock(int x, int y, bool dropFromTop)
    {
        Vector3 target = WorldPos(x, y);
        Vector3 spawn = dropFromTop ? target + Vector3.up * 3f : target;

        GameObject obj = Instantiate(blockPrefab, spawn, Quaternion.identity, transform);
        Block b = obj.GetComponent<Block>();

        b.gridX = x;
        b.gridY = y;

        b.SetColor(colors[Random.Range(0, colors.Length)]);
        grid[x, y] = b;

        if (dropFromTop)
            StartCoroutine(MoveBlock(b, target));
    }

    IEnumerator MoveBlock(Block b, Vector3 target)
    {
        float t = 0f;
        float dur = 0.18f;
        Vector3 start = b.transform.position;

        while (t < 1f)
        {
            t += Time.deltaTime / dur;
            b.transform.position = Vector3.Lerp(start, target, t);
            yield return null;
        }

        b.transform.position = target;
    }

    public IEnumerator ApplyGravity()
    {
        yield return new WaitForSeconds(0.15f);

        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                if (grid[x, y] != null) continue;

                for (int y2 = y + 1; y2 < gridHeight; y2++)
                {
                    if (grid[x, y2] != null)
                    {
                        Block f = grid[x, y2];

                        grid[x, y] = f;
                        grid[x, y2] = null;
                        f.gridY = y;

                        StartCoroutine(MoveBlock(f, WorldPos(x, y)));
                        break;
                    }
                }
            }
        }

        yield return new WaitForSeconds(0.25f);

        for (int x = 0; x < gridWidth; x++)
            for (int y = 0; y < gridHeight; y++)
                if (grid[x, y] == null)
                    SpawnNewBlock(x, y, true);
    }

    public void SpawnRocketFly(Block b)
    {
        if (rocketFlyPrefab == null) return;

        GameObject r = Instantiate(rocketFlyPrefab, b.transform.position, Quaternion.identity);
        var fly = r.GetComponent<RocketFly>();

        if (b.rocketDirection == Block.RocketDirection.Horizontal)
            fly.Launch(Vector3.right);
        else
            fly.Launch(Vector3.up);
    }

    public void SpawnBombExplosion(Block b)
    {
        if (bombExplosionPrefab == null) return;
        Instantiate(bombExplosionPrefab, b.transform.position, Quaternion.identity);
    }

    public IEnumerator DestroyRow(int y)
    {
        int removed = 0;

        for (int x = 0; x < gridWidth; x++)
        {
            Block b = grid[x, y];
            if (b != null)
            {
                removed++;
                grid[x, y] = null;
                StartCoroutine(b.ExplodeAndDestroy());
            }
        }

        GameScore.Instance.AddScore(removed * 10);

        yield return new WaitForSeconds(0.15f);
        StartCoroutine(ApplyGravity());
    }

    public IEnumerator DestroyColumn(int x)
    {
        int removed = 0;

        for (int y = 0; y < gridHeight; y++)
        {
            Block b = grid[x, y];
            if (b != null)
            {
                removed++;
                grid[x, y] = null;
                StartCoroutine(b.ExplodeAndDestroy());
            }
        }

        GameScore.Instance.AddScore(removed * 10);

        yield return new WaitForSeconds(0.15f);
        StartCoroutine(ApplyGravity());
    }

    public IEnumerator ExplodeBomb(Block bomb)
    {
        int cx = bomb.gridX;
        int cy = bomb.gridY;

        int removed = 0;

        for (int x = cx - 1; x <= cx + 1; x++)
        {
            for (int y = cy - 1; y <= cy + 1; y++)
            {
                if (x < 0 || y < 0 || x >= gridWidth || y >= gridHeight) continue;

                Block b = grid[x, y];
                if (b != null)
                {
                    removed++;
                    grid[x, y] = null;
                    StartCoroutine(b.ExplodeAndDestroy());
                }
            }
        }

        GameScore.Instance.AddScore(removed * 10);

        yield return new WaitForSeconds(0.2f);
        StartCoroutine(ApplyGravity());
    }
}