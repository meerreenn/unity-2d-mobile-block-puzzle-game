using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance;

    private Vector3 originalPos;

    void Awake()
    {
        Instance = this;
        originalPos = transform.localPosition;
    }

    public void Shake(float amount, float duration)
    {
        StartCoroutine(ShakeRoutine(amount, duration));
    }

    IEnumerator ShakeRoutine(float amount, float duration)
    {
        float t = 0;

        while (t < duration)
        {
            t += Time.deltaTime;
            transform.localPosition = originalPos + (Vector3)Random.insideUnitCircle * amount;
            yield return null;
        }

        transform.localPosition = originalPos;
    }
}