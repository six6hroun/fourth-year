using UnityEngine;
using System.Collections;

public class player : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    [Header("Health Settings")]
    public int maxHealth = 100;
    public float invincibilityTime = 1f;

    [Header("Attack Settings")]
    public float attackRange = 1.5f;
    public int attackDamage = 10;
    public LayerMask enemyLayer;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private bool facingRight = true;
    private int currentHealth;
    private bool isInvincible = false;
    private float invincibilityTimer;
    private Color originalColor;
    private bool isDead = false;
    
    public static bool IsPlayerDead = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        currentHealth = maxHealth;

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    void Update()
    {
        if (isDead) return;

        if (Input.GetMouseButtonDown(0))
        {
            animator.SetTrigger("attack");
            AttackEnemies();
        }

        HandleMovement();

        if (isInvincible)
        {
            invincibilityTimer -= Time.deltaTime;
            if (invincibilityTimer <= 0)
            {
                isInvincible = false;
            }
        }
    }

    void HandleMovement()
    {
        Vector2 movement = Vector2.zero;
        if (Input.GetKey(KeyCode.W)) movement.y = 1f;
        if (Input.GetKey(KeyCode.S)) movement.y = -1f;
        if (Input.GetKey(KeyCode.A)) movement.x = -1f;
        if (Input.GetKey(KeyCode.D)) movement.x = 1f;

        if (movement.magnitude > 1f)
            movement.Normalize();

        if (movement.x > 0 && !facingRight)
        {
            Flip();
        }
        else if (movement.x < 0 && facingRight)
        {
            Flip();
        }

        if (animator != null)
        {
            bool isRun = movement.magnitude > 0.1f;
            animator.SetBool("isRun", isRun);
        }

        rb.linearVelocity = movement * moveSpeed;
    }

    void AttackEnemies()
    {
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, attackRange, enemyLayer);
        
        foreach (Collider2D hitCollider in hitColliders)
        {
            slime slimeEnemy = hitCollider.GetComponent<slime>();
            if (slimeEnemy != null)
            {
                slimeEnemy.TakeDamage(attackDamage);
                continue;
            }

            koldun koldunEnemy = hitCollider.GetComponent<koldun>();
            if (koldunEnemy != null)
            {
                koldunEnemy.TakeDamage(attackDamage);
                continue;
            }

            vedma vedmaEnemy = hitCollider.GetComponent<vedma>();
            if (vedmaEnemy != null)
            {
                vedmaEnemy.TakeDamage(attackDamage);
                continue;
            }
        }
    }

    public void TakeDamage(int damage)
    {
        if (isInvincible) return;

        currentHealth -= damage;
        Debug.Log("Игрок получил " + damage + " урона! Здоровье: " + currentHealth + "/" + maxHealth);

        isInvincible = true;
        invincibilityTimer = invincibilityTime;

        if (animator != null)
        {
            animator.SetTrigger("hurt");
        }

        if (spriteRenderer != null)
        {
            StartCoroutine(FlashRed());
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private IEnumerator FlashRed()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.5f);
        spriteRenderer.color = originalColor;
    }

    public void Heal(int healAmount)
    {
        currentHealth = Mathf.Min(currentHealth + healAmount, maxHealth);
        Debug.Log("Игрок вылечен на " + healAmount + "! Здоровье: " + currentHealth + "/" + maxHealth);
    }

    public void FullHeal()
    {
        currentHealth = maxHealth;
        Debug.Log("Здоровье игрока полностью восстановлено! Здоровье: " + currentHealth + "/" + maxHealth);
    }

    void Die()
    {
        if (isDead) return;
        
        isDead = true;
        IsPlayerDead = true;
        Debug.Log("Игрок умер!");

        if (animator != null)
        {
            animator.SetTrigger("dead");
            animator.SetBool("isDead", true);
        }

        enabled = false;
        rb.linearVelocity = Vector2.zero;

        Collider2D collider = GetComponent<Collider2D>();
        if (collider != null)
            collider.enabled = false;

        StopAllEnemies();

    }

    void StopAllEnemies()
    {
        slime[] slimes = FindObjectsOfType<slime>();
        foreach (slime s in slimes)
        {
            s.StopAllMovement();
        }

        koldun[] kolduns = FindObjectsOfType<koldun>();
        foreach (koldun k in kolduns)
        {
            k.StopAllMovement();
        }

        vedma[] vedmas = FindObjectsOfType<vedma>();
        foreach (vedma v in vedmas)
        {
            v.StopAllMovement();
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public int GetMaxHealth()
    {
        return maxHealth;
    }

    public float GetHealthPercentage()
    {
        return (float)currentHealth / maxHealth;
    }
}