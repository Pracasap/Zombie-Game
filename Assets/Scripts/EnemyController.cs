using UnityEngine;
using System.Collections;

public class EnemyController : MonoBehaviour
{
    public float speed = 1.5f;
    public int health = 5;
    public int maxHealth = 5;

    public int touchDamage = 1;
    public float damageRate = 1.5f;
    public float attackDistance = 0.85f;

    public float attackHitDelay = 0.18f;
    public float attackAnimationLength = 0.45f;

    public float hitStunTime = 0.12f;
    public float knockbackDistance = 0.2f;
    public float deathDelay = 1.3f;

    private Transform player;
    private float nextDamageTime;

    private SpriteRenderer[] spriteRenderers;
    private Color[] originalColors;

    private Animator anim;
    private bool isDead = false;
    private bool isStunned = false;
    private bool isAttacking = false;

    private Rigidbody2D rb;
    private Collider2D enemyCollider;
    private EnemyHealthUI healthUI;
    private Coroutine attackRoutine;

    void Start()
    {
        maxHealth = health;

        PlayerController playerController = FindFirstObjectByType<PlayerController>();

        if (playerController != null)
        {
            player = playerController.transform;
        }

        spriteRenderers = GetComponentsInChildren<SpriteRenderer>();

        if (spriteRenderers != null && spriteRenderers.Length > 0)
        {
            originalColors = new Color[spriteRenderers.Length];

            for (int i = 0; i < spriteRenderers.Length; i++)
            {
                originalColors[i] = spriteRenderers[i].color;
            }
        }

        anim = GetComponent<Animator>();

        if (anim == null)
        {
            anim = GetComponentInChildren<Animator>();
        }

        rb = GetComponent<Rigidbody2D>();
        enemyCollider = GetComponent<Collider2D>();
        healthUI = GetComponentInChildren<EnemyHealthUI>();

        if (enemyCollider != null)
        {
            enemyCollider.isTrigger = false;
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }

    void Update()
    {
        if (isDead)
        {
            return;
        }

        if (player == null || !player.gameObject.activeInHierarchy)
        {
            return;
        }

        if (isStunned)
        {
            if (anim != null)
            {
                anim.SetBool("isWalking", false);
            }

            return;
        }

        if (isAttacking)
        {
            if (anim != null)
            {
                anim.SetBool("isWalking", false);
            }

            FacePlayer();
            return;
        }

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance > attackDistance)
        {
            Vector2 nextPos = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
            transform.position = nextPos;

            if (anim != null)
            {
                anim.SetBool("isWalking", true);
            }
        }
        else
        {
            if (anim != null)
            {
                anim.SetBool("isWalking", false);
            }

            TryAttackPlayer();
        }

        FacePlayer();
    }

    void FacePlayer()
    {
        if (player == null || !player.gameObject.activeInHierarchy)
        {
            return;
        }

        float dirX = player.position.x - transform.position.x;
        float dirY = player.position.y - transform.position.y;

        float angle = Mathf.Atan2(dirY, dirX) * Mathf.Rad2Deg + 90f;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    void TryAttackPlayer()
    {
        if (Time.time < nextDamageTime)
        {
            return;
        }

        if (isAttacking)
        {
            return;
        }

        attackRoutine = StartCoroutine(AttackRoutine());
    }

    IEnumerator AttackRoutine()
    {
        isAttacking = true;
        nextDamageTime = Time.time + damageRate;

        if (anim != null)
        {
            anim.ResetTrigger("Attack");
            anim.SetTrigger("Attack");
        }

        yield return new WaitForSeconds(attackHitDelay);

        if (!isDead && !isStunned && player != null && player.gameObject.activeInHierarchy)
        {
            float distance = Vector2.Distance(transform.position, player.position);

            if (distance <= attackDistance + 0.2f)
            {
                PlayerHealth playerHealth = FindFirstObjectByType<PlayerHealth>();

                if (playerHealth != null && !playerHealth.IsDead())
                {
                    playerHealth.TakeDamage(touchDamage);
                }
            }
        }

        yield return new WaitForSeconds(attackAnimationLength - attackHitDelay);

        isAttacking = false;
        attackRoutine = null;
    }

    public void TakeDamage(int damageAmount)
    {
        if (isDead)
        {
            return;
        }

        health = health - damageAmount;

        if (healthUI != null)
        {
            healthUI.ShowHealthBar();
        }

        StartCoroutine(HitReaction());

        if (health <= 0)
        {
            Die();
        }
    }

    IEnumerator HitReaction()
    {
        isStunned = true;
        isAttacking = false;

        if (attackRoutine != null)
        {
            StopCoroutine(attackRoutine);
            attackRoutine = null;
        }

        PushBack();
        SetAllSpritesColor(Color.red);

        yield return new WaitForSeconds(hitStunTime);

        RestoreSpriteColors();

        if (!isDead)
        {
            isStunned = false;
        }
    }

    void PushBack()
    {
        if (player == null)
        {
            return;
        }

        Vector2 pushDirection = ((Vector2)transform.position - (Vector2)player.position).normalized;
        transform.position = (Vector2)transform.position + pushDirection * knockbackDistance;
    }

    void SetAllSpritesColor(Color newColor)
    {
        if (spriteRenderers == null)
        {
            return;
        }

        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            if (spriteRenderers[i] != null)
            {
                spriteRenderers[i].color = newColor;
            }
        }
    }

    void RestoreSpriteColors()
    {
        if (spriteRenderers == null || originalColors == null)
        {
            return;
        }

        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            if (spriteRenderers[i] != null)
            {
                spriteRenderers[i].color = originalColors[i];
            }
        }
    }

    void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;
        isAttacking = false;
        isStunned = false;

        if (attackRoutine != null)
        {
            StopCoroutine(attackRoutine);
            attackRoutine = null;
        }

        StopCoroutine("HitReaction");
        RestoreSpriteColors();

        if (anim != null)
        {
            anim.SetBool("isWalking", false);
            anim.ResetTrigger("Attack");
            anim.SetTrigger("Die");
        }

        if (enemyCollider != null)
        {
            enemyCollider.enabled = false;
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.simulated = false;
        }

        StartCoroutine(DieAfterAnimation());
    }

    IEnumerator DieAfterAnimation()
    {
        yield return new WaitForSeconds(deathDelay);
        Destroy(gameObject);
    }

    public float GetHealthPercent()
    {
        return (float)health / maxHealth;
    }

    public bool IsDead()
    {
        return isDead;
    }
}