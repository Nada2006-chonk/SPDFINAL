using UnityEngine;

public class IngredientPickup : MonoBehaviour
{
    [Header("Ingredient")]
    public int ingredientID;
    public QuestManager questManager;

    [Header("Sound")]
    public AudioClip pickupSound;

    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !collected)
        {
            collected = true;

            
            if (questManager != null)
            {
                questManager.CollectIngredient(ingredientID);
            }

            Debug.Log("Ingrediens upplockad!");

            
            if (pickupSound != null)
            {
                AudioSource.PlayClipAtPoint(
                    pickupSound,
                    transform.position
                );
            }

            
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.enabled = false;
            }

            
            Collider2D col = GetComponent<Collider2D>();
            if (col != null)
            {
                col.enabled = false;
            }

            
            Destroy(gameObject, 1f);
        }
    }
}