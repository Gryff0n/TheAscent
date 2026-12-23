using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Torch : MonoBehaviour
{
    [SerializeField] private GameObject fireSFX;
    [Range(0.1f, 3f)] public float pitchMin = 0.9f;
    [Range(0.1f, 3f)] public float pitchMax = 1.1f;

    private bool isTurnedOn = false;
    public void TurnOn()
    {
        transform.GetChild(0).gameObject.SetActive(true);
        PlayFire();
    }

    public void PlayFire()
    {
        fireSFX.GetComponent<AudioSource>().pitch = Random.Range(pitchMin, pitchMax);
        Instantiate(fireSFX, gameObject.transform);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("light") && !isTurnedOn)
        {
            isTurnedOn = true;
            TurnOn();
        }
    }
}
