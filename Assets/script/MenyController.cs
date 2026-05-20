using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenyController : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject creditsPanel;

    [Header("Audio")]
    [SerializeField] private Slider volumeSlider;

    private void Start()
    {
        AudioListener.volume = 1;

        if (volumeSlider != null)
            volumeSlider.value = 1;
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("Level1");
    }

    
    public void OpenCredits()
    {
        creditsPanel.SetActive(true);
        mainMenuPanel.SetActive(false);
    }

    public void CloseCredits()
    {
        creditsPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
    }

    

    public void ToggleFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }

   

    public void QuitGame()
    {
        Debug.Log("QUIT GAME");
        Application.Quit();
    }
}