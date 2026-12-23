using System.Collections;
using UnityEngine;
using TMPro;

public class TypewriterEffect : MonoBehaviour
{
    [SerializeField] private float typingSpeed = 0.03f;

    private TMP_Text textMesh;
    private string fullText;
    private Coroutine typingCoroutine;
    private int currentPageIndex = 0;
    private bool currentPageFinished = false;
    private string[] pageTexts; // Texte de chaque page sans les tags

    void Awake()
    {
        textMesh = GetComponent<TMP_Text>();
        fullText = textMesh.text;

        // Séparer le texte en pages en utilisant le tag <page>
        pageTexts = fullText.Split(new string[] { "<page>", "<PAGE>" }, System.StringSplitOptions.None);

        // Nettoyer les espaces au début/fin de chaque page
        for (int i = 0; i < pageTexts.Length; i++)
        {
            pageTexts[i] = pageTexts[i].Trim();
        }

        textMesh.text = "";
    }

    public void StartTyping()
    {
        currentPageIndex = 0;
        currentPageFinished = false;
        textMesh.text = "";

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeCurrentPage());
    }

    public void NextPage()
    {
        if (!HasNextPage())
            return;

        currentPageIndex++;
        currentPageFinished = false;
        textMesh.text = "";

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeCurrentPage());
    }

    public void SkipCurrentPage()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        // Afficher tout le texte de la page actuelle
        textMesh.text = pageTexts[currentPageIndex];
        currentPageFinished = true;
    }

    public void Reset()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        textMesh.text = "";
        currentPageIndex = 0;
        currentPageFinished = false;
    }

    public bool IsCurrentPageFinished()
    {
        return currentPageFinished;
    }

    public bool HasNextPage()
    {
        return currentPageIndex < pageTexts.Length - 1;
    }

    public int GetCurrentPageIndex()
    {
        return currentPageIndex;
    }

    public int GetTotalPages()
    {
        return pageTexts.Length;
    }

    private IEnumerator TypeCurrentPage()
    {
        textMesh.text = "";
        string currentPageText = pageTexts[currentPageIndex];

        foreach (char c in currentPageText)
        {
            textMesh.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }

        currentPageFinished = true;
    }
}