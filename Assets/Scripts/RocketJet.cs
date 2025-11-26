using UnityEngine;

public class RocketJet : MonoBehaviour
{
    public ParticleSystem jet;

    public void Play()
    {
        if (jet != null)
            jet.Play();
    }
}