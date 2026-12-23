using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BridgeCollapse : MonoBehaviour
{
    private PlayerMovement player;

    [SerializeField] private AudioClip rumble;
    [SerializeField] private GameObject bridge;
    [SerializeField] private AudioSource music;

    [Header("Timings")]
    [SerializeField] private float sequenceDuration = 3f;  // Durée totale de la séquence
    [SerializeField] private float smokeFadeDuration = 1f; // Durée du fade in de la fumée
    public GameObject audioSource;
    public void PlayBridge()
    {
        Instantiate(audioSource, gameObject.transform);
    }

    private GameObject[] dust;
    private bool triggered = false;

    private void Start()
    {
        dust = GameObject.FindGameObjectsWithTag("Rubble");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;
        if (other.CompareTag("Player"))
        {
            triggered = true;
            player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
            player.stop();
            foreach (GameObject go in dust)
                StartCoroutine(FadeIn(go.GetComponent<SpriteRenderer>()));

            StartCoroutine(PlayRumble());
        }
    }

    private IEnumerator PlayRumble()
    {
        music.Stop();
        music.PlayOneShot(rumble);
        yield return new WaitForSeconds(sequenceDuration / 2);
        PlayBridge();
        bridge.GetComponent<SpriteRenderer>().enabled = false;
        bridge.GetComponent<Rigidbody2D>().simulated = false;
        yield return new WaitForSeconds(sequenceDuration / 2);
        player.resume();
    }

    private IEnumerator FadeIn(SpriteRenderer SR)
    {
        float t = 0f;
        Color color = SR.color;
        color.a = 0f;
        SR.color = color;
        while (t < smokeFadeDuration)
        {
            t += Time.deltaTime;
            color.a = Mathf.Lerp(0, 1, t / smokeFadeDuration);
            SR.color = color;
            yield return null;
        }
        color.a = 1f;
        SR.color = color;
    }
}