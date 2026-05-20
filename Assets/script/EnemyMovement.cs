using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2.0f;
    [SerializeField] private float bounciness = 6f;
    [SerializeField] private float knockbackForce = 2f;
    [SerializeField] private float upwardForce = 3f;
    [SerializeField] private int damageGiven = 1;

    private SpriteRenderer rend;
    private Rigidbody2D rb;
    private bool canMove = true;

    private void Start()
    {
        rend = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (!canMove)
            return;

        rb.linearVelocity = new Vector2(moveSpeed, rb.linearVelocity.y);

        if (moveSpeed > 0)
            rend.flipX = false;

        if (moveSpeed < 0)
            rend.flipX = true;
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("EnemyBlock") ||
            other.gameObject.CompareTag("Enemy"))
        {
            moveSpeed = -moveSpeed;
        }

        if (other.gameObject.CompareTag("Player"))
        {
            NewMonoBehaviourScript player =
                other.gameObject.GetComponent<NewMonoBehaviourScript>();

            if (player == null)
                return;

            player.TakeDamage(damageGiven);

            if (other.transform.position.x > transform.position.x)
                player.TakeKnockback(knockbackForce, upwardForce);
            else
                player.TakeKnockback(-knockbackForce, upwardForce);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        Rigidbody2D playerRb = other.GetComponent<Rigidbody2D>();

        if (playerRb == null)
            return;

        bool playerIsFalling = playerRb.linearVelocity.y <= 0;
        bool playerIsAboveEnemy = other.transform.position.y > transform.position.y;

        if (playerIsFalling && playerIsAboveEnemy)
        {
            playerRb.linearVelocity =
                new Vector2(playerRb.linearVelocity.x, 0f);

            playerRb.AddForce(
                Vector2.up * bounciness,
                ForceMode2D.Impulse
            );

            GetComponent<Animator>().SetTrigger("Hit");

            GetComponent<BoxCollider2D>().enabled = false;
            GetComponent<CircleCollider2D>().enabled = false;

            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.zero;

            canMove = false;

            Destroy(gameObject, 0.6f);
        }
    }
}