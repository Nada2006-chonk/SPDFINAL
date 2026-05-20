using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private Animator anim;
    private bool activated = false;

    private void Start()
    {
        anim = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !activated)
        {
            activated = true;
            CheckpointManager.Instance.SetCheckpoint(transform.position);

            if (anim != null)
                anim.SetTrigger("Activate");
        }
    }
}