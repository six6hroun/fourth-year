using UnityEngine;
using System.Collections;

public class koldun : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 2.5f;
    public float stoppingDistance = 1.5f;

    [Header("Attack Settings")]
    public float attackRange = 2f;
    public int attackDamage = 15;
    public float attackCooldown = 2.5f;

    [Header("Health Settings")]
    public int maxHealth = 50;
    public float invincibilityTime = 0.5f;

    [Header("References")]
    public Transform player;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private float lastAttackTime;
    private bool canMove = true;
    private int currentHealth;
    private bool isInvincible = false;
    private float invincibilityTimer;
    private Color originalColor;
    private bool isDead = false;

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

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }
    }

    void Update()
    {
        if (isDead) return;
        if (player == null) return;
        if (global::player.IsPlayerDead) return;

        if (isInvincible)
        {
            invincibilityTimer -= Time.deltaTime;
            if (invincibilityTimer <= 0)
            {
                isInvincible = false;
            }
        }

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        bool isPlayerDetected = true;

        if (!canMove && animator != null)
        {
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            if (!stateInfo.IsName("attack") && !stateInfo.IsTag("Attack"))
            {
                canMove = true;
                if (animator != null)
                {
                    animator.SetBool("isAttacking", false);
                }
            }
        }

        if (isPlayerDetected && canMove)
        {
            ChasePlayer(distanceToPlayer);

            if (distanceToPlayer <= attackRange && Time.time >= lastAttackTime + attackCooldown)
            {
                Attack();
            }
        }
        else if (!canMove)
        {
            StopMoving();
        }

        UpdateAnimations(distanceToPlayer);
    }

    public void TakeDamage(int damage)
    {
        if (isDead || isInvincible) return;

        currentHealth -= damage;
        Debug.Log("Колдун получил " + damage + " урона! Здоровье: " + currentHealth + "/" + maxHealth);

        isInvincible = true;
        invincibilityTimer = invincibilityTime;

        if (spriteRenderer != null)
        {
            StartCoroutine(FlashRed());
        }

        if (animator != null)
        {
            animator.SetTrigger("hurt");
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

    void ChasePlayer(float distance)
    {
        Vector2 direction = (player.position - transform.position).normalized;

        if (distance > stoppingDistance)
        {
            rb.linearVelocity = direction * moveSpeed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }

        if (direction.x > 0)
        {
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else if (direction.x < 0)
        {
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
    }

    void StopMoving()
    {
        rb.linearVelocity = Vector2.zero;
    }

    void Attack()
    {
        lastAttackTime = Time.time;

        if (animator != null)
        {
            animator.SetTrigger("attack");
        }

        canMove = false;
        rb.linearVelocity = Vector2.zero;

        DealDamageToPlayer();

        Debug.Log("Колдун атаковал!");
    }

    void DealDamageToPlayer()
    {
        float distance = Vector2.Distance(transform.position, player.position);
        if (distance <= attackRange)
        {
            player playerScript = player.GetComponent<player>();
            if (playerScript != null)
            {
                playerScript.TakeDamage(attackDamage);
            }
        }
    }

    void UpdateAnimations(float distanceToPlayer)
    {
        if (animator != null)
        {
            bool isMoving = distanceToPlayer > stoppingDistance && canMove;
            animator.SetBool("isMoving", isMoving);

            animator.SetBool("isAttacking", !canMove);
        }
    }

    void Die()
    {
        isDead = true;
        Debug.Log("Колдун умер!");

        if (animator != null)
        {
            animator.SetTrigger("dead");
            animator.SetBool("isDead", true);
        }

        rb.linearVelocity = Vector2.zero;
        canMove = false;

        Collider2D collider = GetComponent<Collider2D>();
        if (collider != null)
            collider.enabled = false;

        Destroy(gameObject, 2f);
    }

    public void OnAttackEnd()
    {
        canMove = true;
        if (animator != null)
        {
            animator.SetBool("isAttacking", false);
        }
    }

    public void OnAttackHit()
    {
        DealDamageToPlayer();
    }

    public void StopAllMovement()
    {
        canMove = false;
        rb.linearVelocity = Vector2.zero;
        if (animator != null)
        {
            animator.SetBool("isMoving", false);
            animator.SetBool("isAttacking", false);
        }
    }

    public bool GetIsDead()
    {
        return isDead;
    }
}
