using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    public static bool GameIsPaused = false;

    [SerializeField] private GameObject pauseMenuUI;
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private SceneFader sceneFader;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private MusicManager musicManager;


    void Start()
    {
        // Initialise le slider avec le volume actuel
        if (volumeSlider != null)
        {
            volumeSlider.value = musicManager.GetMusicVolume();
            volumeSlider.onValueChanged.AddListener(musicManager.SetMusicVolume);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (GameIsPaused)
                Resume();
            else
                Pause();
        }
    }

    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        GameIsPaused = false;
    }

    public void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        GameIsPaused = true;
    }

    public void ExitToMenu()
    {
        Time.timeScale = 1f; // On remet le temps à la normale avant de changer de scène
        sceneFader.FadeToScene(mainMenuSceneName);
    }

    public void ExitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }

}
