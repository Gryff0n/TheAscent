using System.Collections;
using TMPro;
using UnityEngine;

public class InfoPanel : MonoBehaviour
{
    [SerializeField] private GameObject textPanel;
    [SerializeField] private GameObject Read;
    [SerializeField] private float fadeDuration;

    private bool isPlayerNear;
    private bool isReading; // nouveau
    private TextMeshProUGUI ReadTM;

    private void Start()
    {
        ReadTM = Read.GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        if (isPlayerNear && Input.GetKeyDown(KeyCode.E) && !isReading)
        {
            isReading = true;
            Read.SetActive(false);
            textPanel.SetActive(true);
            textPanel.GetComponent<TypewriterEffect>().StartTyping();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return; // fix du if mal fermé
        isPlayerNear = true;
        if (!isReading) // ne réaffiche pas Read si on est en train de lire
        {
            Read.SetActive(true);
            StartCoroutine(FadeIn());
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        isPlayerNear = false;
        isReading = false;
        textPanel.SetActive(false);
        Read.SetActive(false);
        StartCoroutine(FadeOut());
    }

    private IEnumerator FadeIn()
    {
        float t = 0f;
        Color color = ReadTM.color;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            color.a = Mathf.Lerp(0, 1, t / fadeDuration);
            ReadTM.color = color;
            yield return null;
        }
    }

    private IEnumerator FadeOut()
    {
        float t = 0f;
        Color color = ReadTM.color;
        color.a = 1f;
        ReadTM.color = color;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            color.a = Mathf.Lerp(1, 0, t / fadeDuration);
            ReadTM.color = color;
            yield return null;
        }
    }
}