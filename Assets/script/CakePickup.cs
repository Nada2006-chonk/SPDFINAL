using UnityEngine;

public class CakePickup : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (QuestChecker.Instance != null)
        {
            QuestChecker.Instance.PickUpCake();
        }

        Destroy(gameObject);
    }
}