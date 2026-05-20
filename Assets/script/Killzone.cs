using UnityEngine;

public class Killzone : MonoBehaviour
{
    [SerializeField] private Transform spawnPosition;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Vector3 respawnPos = (CheckpointManager.Instance != null &&
                                  CheckpointManager.Instance.currentCheckpoint != Vector3.zero)
                ? CheckpointManager.Instance.currentCheckpoint
                : spawnPosition.position;

            other.transform.position = respawnPos;
            other.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        }
    }
}