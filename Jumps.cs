using UnityEngine;

public class Jumps : MonoBehaviour
{
    public GameObject Jump;
    public GameObject Land;

    [Header("Pitch Shifting")]
    [Range(0.1f, 3f)] public float pitchMin = 0.9f;
    [Range(0.1f, 3f)] public float pitchMax = 1.1f;

    public void PlayJumps()
    {

        Jump.GetComponent<AudioSource>().pitch = Random.Range(pitchMin, pitchMax);
        Instantiate(Jump, gameObject.transform);
    }

    public void PlayLand()
    {

        Land.GetComponent<AudioSource>().pitch = Random.Range(pitchMin, pitchMax);
        Instantiate(Land, gameObject.transform);
    }
}