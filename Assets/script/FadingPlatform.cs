using System.Collections;
using UnityEngine;

public class FadePlatform : MonoBehaviour
{
    private SpriteRenderer[] renderers;
    private Collider2D col;

    [Header("Fade Settings")]
    public float visibleDuration = 2f;
    public float hiddenDuration = 2f;
    public float fadeDuration = 0.5f;

    [Header("Sound")]
    public AudioSource audioSource;
    public AudioClip fadeOutSound;

    private void Start()
    {
        renderers = GetComponentsInChildren<SpriteRenderer>();
        col = GetComponent<Collider2D>();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        StartCoroutine(PlatformLoop());
    }

    IEnumerator PlatformLoop()
    {
        while (true)
        {
        
            yield return StartCoroutine(Fade(1f));

            col.enabled = true;

            yield return new WaitForSeconds(visibleDuration);

            
            if (audioSource != null && fadeOutSound != null)
            {
                audioSource.PlayOneShot(fadeOutSound);
            }

            col.enabled = false;

            
            yield return StartCoroutine(Fade(0f));

            yield return new WaitForSeconds(hiddenDuration);
        }
    }

    IEnumerator Fade(float targetAlpha)
    {
        float startAlpha = GetAlpha();
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            float alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                elapsed / fadeDuration
            );

            SetAlpha(alpha);

            yield return null;
        }

        SetAlpha(targetAlpha);
    }

    float GetAlpha()
    {
        if (renderers.Length > 0)
            return renderers[0].color.a;

        return 1f;
    }

    void SetAlpha(float alpha)
    {
        foreach (SpriteRenderer sr in renderers)
        {
            Color c = sr.color;
            c.a = alpha;
            sr.color = c;
        }
    }
}