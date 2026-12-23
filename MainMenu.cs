using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private SceneFader sceneFader;
    [SerializeField] private GameObject credits;



    public void PlayGame()
    {
        sceneFader.FadeToScene("HellRoom"); // remplace "GameScene" par le nom exact de ta scène de jeu
    }

    public void Credits()
    {
        if (credits.activeSelf)
            credits.SetActive(false);
        else
            credits.SetActive(true);
    }



    public void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }
}
