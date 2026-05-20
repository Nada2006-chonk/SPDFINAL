using UnityEngine;
using UnityEngine.UI;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 200f;
    [SerializeField] private float jumpForce = 400f;

    [Header("Health")]
    [SerializeField] private int startingHealth = 5;
    [SerializeField] private Transform checkpoint;

    private int currentHealth;

    [Header("Ground Check")]
    [SerializeField] private Transform leftFoot;
    [SerializeField] private Transform rightFoot;
    [SerializeField] private LayerMask whatIsGround;

    [Header("Audio")]
    [SerializeField] private AudioClip[] jumpSounds;

    [Header("Particles")]
    [SerializeField] private GameObject dustParticles;

    [Header("UI")]
    [SerializeField] private Slider healthSlider;

    private float horizontalValue;
    private float rayDistance = 0.25f;
    private bool canMove = true;

    
    private int jumpsRemaining;
    private const int maxJumps = 2;
    private bool wasGrounded;

    private Rigidbody2D rb;
    private SpriteRenderer rend;
    private Animator anim;
    private AudioSource audioSource;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rend = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        currentHealth = startingHealth;

        if (healthSlider != null)
        {
            healthSlider.maxValue = startingHealth;
            healthSlider.value = currentHealth;
        }
    }

    private void Update()
    {
        horizontalValue = Input.GetAxisRaw("Horizontal");

        if (horizontalValue < 0)
            FlipSprite(true);

        if (horizontalValue > 0)
            FlipSprite(false);

        bool grounded = CheckIfGrounded();

        
        if (grounded && !wasGrounded)
        {
            jumpsRemaining = maxJumps;
        }

        wasGrounded = grounded;

        
        if (Input.GetButtonDown("Jump") &&
            jumpsRemaining > 0)
        {
            Jump();
        }

        anim.SetFloat(
            "MoveSpeed",
            Mathf.Abs(horizontalValue)
        );

        anim.SetFloat(
            "VerticalSpeed",
            rb.linearVelocity.y
        );

        anim.SetBool(
            "IsGrounded",
            grounded
        );
    }

    private void FixedUpdate()
    {
        if (!canMove)
            return;

        rb.linearVelocity =
            new Vector2(
                horizontalValue * moveSpeed * Time.deltaTime,
                rb.linearVelocity.y
            );
    }

    private void Jump()
    {
        rb.linearVelocity =
            new Vector2(
                rb.linearVelocity.x,
                0f
            );

        rb.AddForce(
            new Vector2(0, jumpForce)
        );

        jumpsRemaining--;

        if (jumpSounds.Length > 0)
        {
            int randomValue =
                Random.Range(0, jumpSounds.Length);

            audioSource.PlayOneShot(
                jumpSounds[randomValue],
                0.3f
            );
        }

        if (dustParticles != null)
        {
            Instantiate(
                dustParticles,
                transform.position,
                dustParticles.transform.localRotation
            );
        }
    }

    private void FlipSprite(bool direction)
    {
        rend.flipX = direction;
    }

    private bool CheckIfGrounded()
    {
        RaycastHit2D leftHit =
            Physics2D.Raycast(
                leftFoot.position,
                Vector2.down,
                rayDistance,
                whatIsGround
            );

        RaycastHit2D rightHit =
            Physics2D.Raycast(
                rightFoot.position,
                Vector2.down,
                rayDistance,
                whatIsGround
            );

        return leftHit.collider != null ||
               rightHit.collider != null;
    }

    public void DisableMovement(float duration)
    {
        canMove = false;

        Invoke(
            nameof(EnableMovement),
            duration
        );
    }

    private void EnableMovement()
    {
        canMove = true;
    }

    

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        currentHealth = Mathf.Clamp(
            currentHealth,
            0,
            startingHealth
        );

        if (healthSlider != null)
            healthSlider.value = currentHealth;

        Debug.Log("Player Health: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        currentHealth += amount;

        currentHealth = Mathf.Clamp(
            currentHealth,
            0,
            startingHealth
        );

        if (healthSlider != null)
            healthSlider.value = currentHealth;

        Debug.Log("Player healed: " + currentHealth);
    }

    private void Die()
    {
        Debug.Log("Player Died!");

        currentHealth = startingHealth;

        if (healthSlider != null)
            healthSlider.value = currentHealth;

        rb.linearVelocity = Vector2.zero;

        transform.position = checkpoint.position;
    }

    public void TakeKnockback(float horizontal, float vertical)
    {
        rb.linearVelocity = Vector2.zero;

        rb.AddForce(
            new Vector2(horizontal, vertical),
            ForceMode2D.Impulse
        );

        DisableMovement(0.2f);
    }
}