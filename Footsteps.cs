using UnityEngine;

public class Footsteps : MonoBehaviour
{
    public GameObject audioSource;

    [Header("Pitch Shifting")]
    [Range(0.1f, 3f)] public float pitchMin = 0.9f;
    [Range(0.1f, 3f)] public float pitchMax = 1.1f;

    public void PlayFootstep()
    {

        audioSource.GetComponent<AudioSource>().pitch = Random.Range(pitchMin, pitchMax);
        Instantiate(audioSource, gameObject.transform);
    }
}