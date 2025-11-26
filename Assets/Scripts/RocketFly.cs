using System.Collections;
using UnityEngine;

public class RocketFly : MonoBehaviour
{
    public float speed = 12f;
    public GameObject jetEffect;

    private Vector3 direction;

    public void Launch(Vector3 dir)
    {
        direction = dir.normalized;

        if (jetEffect != null)
        {
            GameObject jet = Instantiate(jetEffect, transform.position, Quaternion.identity, transform);
            jet.transform.localPosition = new Vector3(0, -0.4f, 0);
        }

        StartCoroutine(FlyRoutine());
    }

    IEnumerator FlyRoutine()
    {
        float life = 2f; // erken yok olma önlemi

        while (life > 0)
        {
            life -= Time.deltaTime;
            transform.position += direction * speed * Time.deltaTime;
            yield return null;
        }

        Destroy(gameObject);
    }
}