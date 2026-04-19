using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 5;
    public float invincibleTime = 0.8f;
    public float deathDelay = 1.3f;

    public float hitFlashTime = 0.15f;
    public float hitPushDistance = 0.25f;

    private int currentHealth;
    private bool isDead = false;
    private bool canTakeDamage = true;

    private Animator anim;
    private PlayerController playerController;
    private WeaponManager weaponManager;
    private Rigidbody2D rb;
    private Collider2D playerCollider;

    private SpriteRenderer[] spriteRenderers;
    private Color[] originalColors;

    void Start()
    {
        currentHealth = maxHealth;

        anim = GetComponent<Animator>();
        playerController = GetComponent<PlayerController>();
        weaponManager = GetComponent<WeaponManager>();
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();

        spriteRenderers = GetComponentsInChildren<SpriteRenderer>();
        originalColors = new Color[spriteRenderers.Length];

        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            originalColors[i] = spriteRenderers[i].color;
        }
    }

    public void TakeDamage(int damageAmount)
    {
        if (isDead)
        {
            return;
        }

        if (!canTakeDamage)
        {
            return;
        }

        currentHealth -= damageAmount;

        if (currentHealth < 0)
        {
            currentHealth = 0;
        }

        StartCoroutine(HitFeedback());

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        StartCoroutine(DamageCooldown());
    }

    IEnumerator HitFeedback()
    {
        canTakeDamage = false;

        PushPlayerBack();
        SetAllSpritesColor(Color.red);

        yield return new WaitForSeconds(hitFlashTime);

        RestoreSpriteColors();
    }

    IEnumerator DamageCooldown()
    {
        yield return new WaitForSeconds(invincibleTime);
        canTakeDamage = true;
    }

    void PushPlayerBack()
    {
        EnemyController enemy = FindClosestEnemy();

        if (enemy == null)
        {
            return;
        }

        Vector2 pushDirection = ((Vector2)transform.position - (Vector2)enemy.transform.position).normalized;

        if (pushDirection.magnitude < 0.1f)
        {
            pushDirection = -transform.up;
        }

        transform.position = (Vector2)transform.position + pushDirection * hitPushDistance;
    }

    EnemyController FindClosestEnemy()
    {
        EnemyController[] enemies = FindObjectsByType<EnemyController>(FindObjectsSortMode.None);

        EnemyController closestEnemy = null;
        float closestDistance = Mathf.Infinity;

        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] == null)
            {
                continue;
            }

            float distance = Vector2.Distance(transform.position, enemies[i].transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestEnemy = enemies[i];
            }
        }

        return closestEnemy;
    }

    void SetAllSpritesColor(Color newColor)
    {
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
        canTakeDamage = false;

        StopAllCoroutines();

        if (playerController != null)
        {
            playerController.enabled = false;
        }

        if (weaponManager != null)
        {
            weaponManager.enabled = false;
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.simulated = false;
        }

        if (playerCollider != null)
        {
            playerCollider.enabled = false;
        }

        RestoreSpriteColors();

        if (anim != null)
        {
            anim.SetBool("isWalking", false);
            anim.ResetTrigger("Attack");
            anim.SetTrigger("Die");
        }

        StartCoroutine(DeathRoutine());
    }

    IEnumerator DeathRoutine()
    {
        yield return new WaitForSeconds(deathDelay);
        gameObject.SetActive(false);
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public float GetHealthPercent()
    {
        return (float)currentHealth / maxHealth;
    }

    public bool IsDead()
    {
        return isDead;
    }
}