using UnityEngine;
using System.Collections;

public class vedma : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 2.2f;
    public float stoppingDistance = 1.2f;

    [Header("Attack Settings")]
    public float attackRange = 1.8f;
    public int attackDamage = 12;
    public float attackCooldown = 2f;

    [Header("Health Settings")]
    public int maxHealth = 40;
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

        // Автоматически находим игрока по тегу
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
        // Останавливаемся, если игрок мертв
        if (global::player.IsPlayerDead) return;

        // Обновляем таймер неуязвимости
        if (isInvincible)
        {
            invincibilityTimer -= Time.deltaTime;
            if (invincibilityTimer <= 0)
            {
                isInvincible = false;
            }
        }

        // Определяем расстояние до игрока
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        // Всегда преследуем игрока с самого начала
        bool isPlayerDetected = true;

        // Автоматически восстанавливаем движение, если анимация атаки закончилась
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
            // Преследуем игрока
            ChasePlayer(distanceToPlayer);

            // Проверяем возможность атаки
            if (distanceToPlayer <= attackRange && Time.time >= lastAttackTime + attackCooldown)
            {
                Attack();
            }
        }
        else if (!canMove)
        {
            // Останавливаемся во время атаки
            StopMoving();
        }

        // Обновляем анимации
        UpdateAnimations(distanceToPlayer);
    }

    // Метод для получения урона
    public void TakeDamage(int damage)
    {
        if (isDead || isInvincible) return;

        // Применяем урон
        currentHealth -= damage;
        Debug.Log("Ведьма получила " + damage + " урона! Здоровье: " + currentHealth + "/" + maxHealth);

        // Включаем неуязвимость
        isInvincible = true;
        invincibilityTimer = invincibilityTime;

        // Визуальный эффект получения урона - мигание красным
        if (spriteRenderer != null)
        {
            StartCoroutine(FlashRed());
        }

        // Запускаем анимацию получения урона
        if (animator != null)
        {
            animator.SetTrigger("hurt");
        }

        // Проверяем смерть
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // Корутина для мигания красным цветом
    private IEnumerator FlashRed()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.5f);
        spriteRenderer.color = originalColor;
    }

    void ChasePlayer(float distance)
    {
        Vector2 direction = (player.position - transform.position).normalized;

        // Если не на дистанции атаки - двигаемся
        if (distance > stoppingDistance)
        {
            rb.linearVelocity = direction * moveSpeed;
        }
        else
        {
            // Останавливаемся на дистанции атаки
            rb.linearVelocity = Vector2.zero;
        }

        // Поворачиваем персонажа в сторону игрока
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

        // Запускаем анимацию атаки
        if (animator != null)
        {
            animator.SetTrigger("attack");
        }

        // Останавливаем движение во время атаки
        canMove = false;
        rb.linearVelocity = Vector2.zero;

        // Наносим урон игроку
        DealDamageToPlayer();

        Debug.Log("Ведьма атаковала!");
    }

    void DealDamageToPlayer()
    {
        // Проверяем расстояние для нанесения урона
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
            // Обновляем анимацию движения
            bool isMoving = distanceToPlayer > stoppingDistance && canMove;
            animator.SetBool("isMoving", isMoving);

            // Обновляем анимацию атаки
            animator.SetBool("isAttacking", !canMove);
        }
    }

    void Die()
    {
        isDead = true;
        Debug.Log("Ведьма умерла!");

        // Запускаем анимацию смерти
        if (animator != null)
        {
            animator.SetTrigger("dead");
            animator.SetBool("isDead", true);
        }

        // Останавливаем все движения
        rb.linearVelocity = Vector2.zero;
        canMove = false;

        Collider2D collider = GetComponent<Collider2D>();
        if (collider != null)
            collider.enabled = false;

        // Уничтожаем объект через 2 секунды (после проигрывания анимации)
        Destroy(gameObject, 2f);
    }

    // Метод для возврата к движению после атаки (Animation Event)
    public void OnAttackEnd()
    {
        canMove = true;
        if (animator != null)
        {
            animator.SetBool("isAttacking", false);
        }
    }

    // Метод для нанесения урона в момент атаки (Animation Event)
    public void OnAttackHit()
    {
        DealDamageToPlayer();
    }

    // Метод для остановки всех движений (вызывается при смерти игрока)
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

    // Публичный метод для проверки, мертв ли моб
    public bool GetIsDead()
    {
        return isDead;
    }
}
