using UnityEngine;

public class IntroPanel : MonoBehaviour
{
    public GameObject introPanel;

    void Start()
    {
        introPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void BeginLevel()
    {
        introPanel.SetActive(false);
        Time.timeScale = 1f;
    }
}