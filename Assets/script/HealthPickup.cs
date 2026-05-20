using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public int healthAmount = 2;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        NewMonoBehaviourScript player =
            other.GetComponent<NewMonoBehaviourScript>();

        if (player != null)
        {
            player.Heal(healthAmount);

            Destroy(gameObject);
        }
    }
}