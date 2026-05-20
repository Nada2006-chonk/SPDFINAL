using System.Collections;
using UnityEngine;
using TMPro;

public class OvenButton : MonoBehaviour
{
    [Header("References")]
    public QuestManager questManager;
    public SpriteRenderer ovenSpriteRenderer;

    [Header("Popup")]
    public GameObject popupPanel;
    public TMP_Text popupText;

    [Header("Oven Sprites")]
    public Sprite idleSprite;
    public Sprite heatingSprite;
    public Sprite fireSprite;
    public Sprite doneSprite;

    [Header("Sound")]
    public AudioSource audioSource;
    public AudioClip bakeSound;

    [Header("Settings")]
    public bool bakeOnTouch = false;
    public KeyCode interactKey = KeyCode.E;
    public float bakeTime = 1.5f;

    private bool playerInside = false;
    private bool isBaking = false;

    private void Start()
    {
        if (popupPanel != null)
            popupPanel.SetActive(false);

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (playerInside && !isBaking)
        {
            if (questManager.CanBakeCake())
                ShowPopup("Press E to start oven");
            else
                ShowPopup("Collect all ingredients first!");

            if (questManager.CanBakeCake() && Input.GetKeyDown(interactKey))
            {
                TryStartBake();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerInside = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playerInside = false;
        HidePopup();
    }

    private void TryStartBake()
    {
        if (isBaking) return;

        if (questManager == null)
        {
            Debug.LogWarning("OvenButton saknar QuestManager reference.");
            return;
        }

        if (!questManager.CanBakeCake())
        {
            ShowPopup("Collect all ingredients first!");
            return;
        }

        HidePopup();

        
        if (audioSource != null && bakeSound != null)
        {
            audioSource.PlayOneShot(bakeSound);
        }

        StartCoroutine(BakeRoutine());
    }

    private IEnumerator BakeRoutine()
    {
        isBaking = true;

        SetOvenSprite(heatingSprite);
        yield return new WaitForSeconds(bakeTime * 0.5f);

        SetOvenSprite(fireSprite);
        yield return new WaitForSeconds(bakeTime * 0.5f);

        bool baked = questManager.BakeCake();

        if (baked)
        {
            SetOvenSprite(doneSprite);
            yield return new WaitForSeconds(0.8f);
        }

        SetOvenSprite(idleSprite);
        isBaking = false;
    }

    private void ShowPopup(string message)
    {
        if (popupPanel != null)
            popupPanel.SetActive(true);

        if (popupText != null)
            popupText.text = message;
    }

    private void HidePopup()
    {
        if (popupPanel != null)
            popupPanel.SetActive(false);
    }

    private void SetOvenSprite(Sprite sprite)
    {
        if (ovenSpriteRenderer != null && sprite != null)
            ovenSpriteRenderer.sprite = sprite;
    }
}