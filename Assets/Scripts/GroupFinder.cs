using System.Collections.Generic;
using UnityEngine;

public class GroupFinder : MonoBehaviour
{
    public static GroupFinder Instance;
    private GridManager grid;

    void Awake() => Instance = this;
    void Start() => grid = GridManager.Instance;

    public List<Block> GetConnectedGroup(Block start)
    {
        List<Block> group = new List<Block>();
        bool[,] visited = new bool[grid.gridWidth, grid.gridHeight];

        Flood(start.gridX, start.gridY, start.blockColor, visited, group);
        return group;
    }

    void Flood(int x, int y, Color color, bool[,] visited, List<Block> group)
    {
        if (x < 0 || y < 0 || x >= grid.gridWidth || y >= grid.gridHeight) return;
        if (visited[x, y]) return;

        Block b = grid.grid[x, y];
        if (b == null || b.blockColor != color) return;

        visited[x, y] = true;
        group.Add(b);

        Flood(x + 1, y, color, visited, group);
        Flood(x - 1, y, color, visited, group);
        Flood(x, y + 1, color, visited, group);
        Flood(x, y - 1, color, visited, group);
    }

    bool IsHorizontal(List<Block> g)
    {
        int minX = int.MaxValue, maxX = int.MinValue;
        int minY = int.MaxValue, maxY = int.MinValue;

        foreach (var b in g)
        {
            minX = Mathf.Min(minX, b.gridX);
            maxX = Mathf.Max(maxX, b.gridX);
            minY = Mathf.Min(minY, b.gridY);
            maxY = Mathf.Max(maxY, b.gridY);
        }

        int width = maxX - minX;
        int height = maxY - minY;

        return width >= height;
    }

    bool IsVertical(List<Block> g) => !IsHorizontal(g);

    public void BlastGroup(List<Block> group)
    {
        int count = group.Count;
        if (count < 2) return;

        Block center = group[0];

        // normal puan
        GameScore.Instance.AddScore(count * 10);

        // POWER-UP üretimi (zaman EKLEME yok – sadece puan)
        if (count >= 5)
        {
            center.MakeBomb();
            GameScore.Instance.AddScore(60);
        }
        else if (count == 4)
        {
            bool horizontal = IsHorizontal(group);
            center.MakeRocket(horizontal);
            GameScore.Instance.AddScore(40);
        }
        else
        {
            center = null;
        }

        // grup yok et
        foreach (Block b in group)
        {
            if (center != null && b == center) continue;

            grid.grid[b.gridX, b.gridY] = null;
            StartCoroutine(b.ExplodeAndDestroy());
        }

        StartCoroutine(grid.ApplyGravity());
    }
}