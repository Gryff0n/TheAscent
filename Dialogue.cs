using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Dialogue : MonoBehaviour
{
    [SerializeField] private GameObject textPanel;
    [SerializeField] private GameObject talkPrompt;
    [SerializeField] private float fadeDuration = 0.5f;

    private Image dialogueBox;
    private AudioSource audioS;
    private TextMeshProUGUI talkTM;
    private PlayerMovement player;
    private TypewriterEffect typewriter;

    private bool isPlayerNear;
    private bool dialogueEngaged = false;
    private bool isTransitioning = false;

    private void Start()
    {
        audioS = GetComponent<AudioSource>();
        dialogueBox = GameObject.FindGameObjectWithTag("DialogueBox").GetComponent<Image>();
        talkTM = talkPrompt.GetComponent<TextMeshProUGUI>();
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
        typewriter = textPanel.GetComponent<TypewriterEffect>();
    }

    private void Update()
    {
        if (isTransitioning)
            return;

        if (dialogueEngaged)
        {
            bool typingFinished = typewriter.IsCurrentPageFinished();

            if (!typingFinished && Input.GetKeyDown(KeyCode.E))
            {
                typewriter.SkipCurrentPage();
            }
            else if (typingFinished && Input.GetKeyDown(KeyCode.E))
            {
                if (typewriter.HasNextPage())
                {
                    typewriter.NextPage();
                }
                else
                {
                    StartCoroutine(EndDialogue());
                }
            }
        }
        else if (isPlayerNear && Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(StartDialogue());
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = true;
            StartCoroutine(Fade(talkTM, true));
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNear = false;
            if (!dialogueEngaged && gameObject.activeInHierarchy)
                StartCoroutine(Fade(talkTM, false));
        }
    }

    private IEnumerator StartDialogue()
    {
        if (isTransitioning) yield break;
        isTransitioning = true;
        dialogueEngaged = true;

        player.stop();
        typewriter.Reset();
        audioS.Play(); 

        yield return StartCoroutine(Fade(talkTM, false));
        yield return StartCoroutine(Fade(dialogueBox, true, 0.8f));

        textPanel.SetActive(true);

        typewriter.StartTyping();

        isTransitioning = false;
    }

    private IEnumerator EndDialogue()
    {
        if (isTransitioning) yield break;
        isTransitioning = true;

        textPanel.SetActive(false);

        yield return StartCoroutine(Fade(dialogueBox, false, 0.8f));

        if (isPlayerNear)
            yield return StartCoroutine(Fade(talkTM, true));

        player.resume();
        dialogueEngaged = false;
        isTransitioning = false;
    }

    private IEnumerator Fade(Graphic graphic, bool fadeIn, float targetAlpha = 1f)
    {
        float startAlpha = fadeIn ? 0f : graphic.color.a;
        float endAlpha = fadeIn ? targetAlpha : 0f;
        float t = 0f;
        Color color = graphic.color;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            color.a = Mathf.Lerp(startAlpha, endAlpha, t / fadeDuration);
            graphic.color = color;
            yield return null;
        }

        color.a = endAlpha;
        graphic.color = color;
    }
}