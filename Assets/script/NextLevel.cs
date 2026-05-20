using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class NextLevelDoor : MonoBehaviour
{
    [Header("Next Level")]
    public string nextSceneName;

    [Header("Door Settings")]
    public bool useInteractKey = true;
    public KeyCode interactKey = KeyCode.E;

    [Header("Popup")]
    public GameObject popupPanel;
    public TMP_Text popupText;

    private bool playerInside = false;

    private void Start()
    {
        if (popupPanel != null)
            popupPanel.SetActive(false);
    }

    private void Update()
    {
        if (!playerInside) return;

        if (QuestChecker.Instance.CanGoToNextLevel())
        {
            ShowPopup("Press E to enter door");

            if (useInteractKey && Input.GetKeyDown(interactKey))
            {
                TryEnterDoor();
            }
        }
        else
        {
            ShowPopup("You need the cake first!");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerInside = true;

        if (!useInteractKey)
        {
            TryEnterDoor();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerInside = false;

        if (popupPanel != null)
            popupPanel.SetActive(false);
    }

    private void TryEnterDoor()
    {
        if (QuestChecker.Instance == null)
        {
            Debug.LogWarning("No QuestChecker found in scene.");
            return;
        }

        if (!QuestChecker.Instance.CanGoToNextLevel())
        {
            ShowPopup("You need the cake first!");
            return;
        }

        SceneManager.LoadScene(nextSceneName);
    }

    private void ShowPopup(string message)
    {
        if (popupPanel != null)
            popupPanel.SetActive(true);

        if (popupText != null)
            popupText.text = message;
    }
}