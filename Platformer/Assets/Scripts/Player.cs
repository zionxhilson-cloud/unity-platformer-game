using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Player : MonoBehaviour
{
    [Header("Movement")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    public int extraJumps = 1;
    public Image healthImage;

    [Header("UI")]
    public TMP_Text coinsText;
    public TMP_Text speedButtonText;
    public TMP_Text healthButtonText;

    [Header("Jump & Gravity")]
    public float jumpForce = 5f;
    public float gravity = 20f;
    public float jumpHoldTime = 0.2f;

    [Header("Damage Bounce")]
    public float bounceForce = 8f; // higher than jumpForce

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private Animator animator;
    private int jumpsLeft;
    private float moveInput;
    private bool isJumping = false;
    private float jumpHoldCounter;

    private AudioSource audioSource;
    public AudioClip jumpClip;
    public AudioClip hurtClip;
    private bool facingRight = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
        jumpsLeft = extraJumps;

        rb.freezeRotation = true;
        rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
        rb.gravityScale = 0;

        UpdateUI();
    }

    void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        if (moveInput > 0) { spriteRenderer.flipX = false; facingRight = true; }
        else if (moveInput < 0) { spriteRenderer.flipX = true; facingRight = false; }

        // Jump input
        if (Input.GetKeyDown(KeyCode.Space) && jumpsLeft > 0)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            isJumping = true;
            jumpHoldCounter = 0f;
            jumpsLeft--;

            PlaySFX(jumpClip, 0.5f);
        }

        // Variable jump height
        if (isJumping)
        {
            if (Input.GetKey(KeyCode.Space) && jumpHoldCounter < jumpHoldTime)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                jumpHoldCounter += Time.deltaTime;
            }
            else isJumping = false;
        }

        SetAnimation(moveInput);

        // Clamp health
        PlayerStats.health = Mathf.Clamp(PlayerStats.health, 0, PlayerStats.maxHealth);
        healthImage.fillAmount = (float)PlayerStats.health / PlayerStats.maxHealth;

        UpdateUI();

        // Reset the game if health reaches 0
        if (PlayerStats.health <= 0)
        {
            PlayerStats.coins = 0;
            PlayerStats.health = PlayerStats.maxHealth;
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
            );
        }
    }

    private void FixedUpdate()
    {
        rb.velocity = new Vector2(moveInput * PlayerStats.moveSpeed, rb.velocity.y);

        if (IsGrounded()) jumpsLeft = extraJumps;

        if (!IsGrounded() && !isJumping)
            rb.velocity += Vector2.down * gravity * Time.fixedDeltaTime;
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private void SetAnimation(float moveInput)
    {
        if (IsGrounded())
            animator.Play(Mathf.Abs(moveInput) < 0.1f ? "Player_Idle" : "Player_run");
        else
            animator.Play(rb.velocity.y > 0 ? "Player_Jump" : "Player_Fall");
    }

    // ================= DAMAGE =================
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Damage"))
        {
            TakeDamage(25); // damage amount
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Damage"))
        {
            TakeDamage(25);
        }
    }

    private void TakeDamage(int amount)
    {
        PlayerStats.health -= amount;
        rb.velocity = new Vector2(rb.velocity.x, jumpForce); // bounce off
        PlaySFX(hurtClip, 0.7f);
        StartCoroutine(BlinkRed());
        rb.velocity = new Vector2(rb.velocity.x, bounceForce);
    }

    private IEnumerator BlinkRed()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = Color.white;
    }

    // ================= SHOP UPGRADES =================
    public void UpgradeSpeed()
    {
        if (PlayerStats.coins >= PlayerStats.speedUpgradeCost)
        {
            PlayerStats.coins -= PlayerStats.speedUpgradeCost;
            PlayerStats.moveSpeed += 0.1f;

            PlayerStats.maxHealth = Mathf.Min(PlayerStats.maxHealth + 10, 150);
            PlayerStats.health += 10;
            PlayerStats.health = Mathf.Min(PlayerStats.health, PlayerStats.maxHealth);

            PlayerStats.speedUpgradeCost = Mathf.RoundToInt(PlayerStats.speedUpgradeCost * 1.5f);
            PlayerStats.healthUpgradeCost = Mathf.RoundToInt(PlayerStats.healthUpgradeCost * 1.5f);

            UpdateUI();
        }
    }

    public void UpgradeHealth()
    {
        if (PlayerStats.coins >= PlayerStats.healthUpgradeCost)
        {
            PlayerStats.coins -= PlayerStats.healthUpgradeCost;

            PlayerStats.maxHealth = Mathf.Min(PlayerStats.maxHealth + 10, 150);
            PlayerStats.health += 10;
            PlayerStats.health = Mathf.Min(PlayerStats.health, PlayerStats.maxHealth);

            PlayerStats.healthUpgradeCost = Mathf.RoundToInt(PlayerStats.healthUpgradeCost * 1.5f);

            UpdateUI();
        }
    }

    // ================= UI =================
    public void UpdateUI()
    {
        if (coinsText != null)
            coinsText.text = $"Coins: {PlayerStats.coins}";
        if (speedButtonText != null)
            speedButtonText.text = $"Speed +0.1 → {PlayerStats.speedUpgradeCost}";
        if (healthButtonText != null)
            healthButtonText.text = $"Health +10 → {PlayerStats.healthUpgradeCost}";
    }

    // ================= SFX =================
    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.clip = clip;
            audioSource.volume = volume;
            audioSource.Play();
        }
    }
}