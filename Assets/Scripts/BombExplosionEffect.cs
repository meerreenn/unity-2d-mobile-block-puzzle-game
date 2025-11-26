using UnityEngine;

public class BombExplosionEffect : MonoBehaviour
{
    public float lifetime = 1.2f;

    void Start()
    {
        CameraShake.Instance.Shake(0.12f, 0.25f);
        Destroy(gameObject, lifetime);
    }
}