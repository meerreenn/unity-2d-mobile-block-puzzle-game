using UnityEngine;

public class BlockSelector : MonoBehaviour
{
    public static BlockSelector Instance;

    private void Awake()
    {
        Instance = this;
    }

    public void SelectBlock(Block block)
    {
        if (block.isPowerup)
        {
            TriggerPowerup(block);
            return;
        }

        var group = GroupFinder.Instance.GetConnectedGroup(block);
        if (group.Count < 2) return;

        GroupFinder.Instance.BlastGroup(group);
    }

    void TriggerPowerup(Block b)
    {
        GridManager grid = GridManager.Instance;

        if (b.powerType == Block.PowerType.Rocket)
        {
            // ❌ zaman ekleme kaldırıldı (sadece oluştuğunda ekleniyor)
            CameraShake.Instance.Shake(0.15f, 0.2f);
            grid.SpawnRocketFly(b);

            if (b.rocketDirection == Block.RocketDirection.Horizontal)
                grid.StartCoroutine(grid.DestroyRow(b.gridY));
            else
                grid.StartCoroutine(grid.DestroyColumn(b.gridX));
        }
        else if (b.powerType == Block.PowerType.Bomb)
        {
            // ❌ zaman ekleme kaldırıldı (sadece oluştuğunda ekleniyor)
            CameraShake.Instance.Shake(0.25f, 0.35f);
            grid.SpawnBombExplosion(b);

            grid.StartCoroutine(grid.ExplodeBomb(b));
        }

        grid.grid[b.gridX, b.gridY] = null;
        StartCoroutine(b.ExplodeAndDestroy());
    }
}