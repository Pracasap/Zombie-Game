using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class WeaponManager : MonoBehaviour
{
    public GameObject batHitbox;

    public float attackTime = 0.4f;
    public float hitDelay = 0.2f;
    public float attackDistance = 1.35f;
    public float attackRadius = 1.0f;

    public int batDamage = 1;
    public bool showDebugLogs = false;

    private bool attackingNow = false;
    private Animator anim;
    private PlayerHealth playerHealth;

    private Vector2 lastAttackDirection = Vector2.up;

    void Start()
    {
        anim = GetComponent<Animator>();
        playerHealth = GetComponent<PlayerHealth>();

        if (batHitbox != null)
        {
            batHitbox.SetActive(false);
        }
    }

    void Update()
    {
        UpdateAttackDirection();

        if (playerHealth != null && playerHealth.IsDead())
        {
            return;
        }

        if (Input.GetMouseButtonDown(0) && attackingNow == false)
        {
            StartCoroutine(SwingBat());
        }
    }

    void UpdateAttackDirection()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Vector2 direction = new Vector2(
            mousePos.x - transform.position.x,
            mousePos.y - transform.position.y
        );

        if (direction.magnitude > 0.1f)
        {
            lastAttackDirection = direction.normalized;
        }
    }

    IEnumerator SwingBat()
    {
        attackingNow = true;

        if (anim != null)
        {
            anim.ResetTrigger("Attack");
            anim.SetTrigger("Attack");
        }

        if (batHitbox != null)
        {
            batHitbox.SetActive(true);
        }

        yield return new WaitForSeconds(hitDelay);

        if (playerHealth == null || !playerHealth.IsDead())
        {
            HitEnemiesInRange();
        }

        yield return new WaitForSeconds(attackTime - hitDelay);

        if (batHitbox != null)
        {
            batHitbox.SetActive(false);
        }

        attackingNow = false;
    }

    void HitEnemiesInRange()
    {
        if (playerHealth != null && playerHealth.IsDead())
        {
            return;
        }

        Vector2 attackCenter = (Vector2)transform.position + lastAttackDirection * attackDistance;

        Collider2D[] hits = Physics2D.OverlapCircleAll(attackCenter, attackRadius);
        List<GameObject> hitEnemies = new List<GameObject>();

        for (int i = 0; i < hits.Length; i++)
        {
            if (!hits[i].CompareTag("Enemy"))
            {
                continue;
            }

            EnemyController enemy = hits[i].GetComponent<EnemyController>();

            if (enemy == null)
            {
                enemy = hits[i].GetComponentInParent<EnemyController>();
            }

            if (enemy == null)
            {
                continue;
            }

            if (enemy.IsDead())
            {
                continue;
            }

            if (hitEnemies.Contains(enemy.gameObject))
            {
                continue;
            }

            hitEnemies.Add(enemy.gameObject);
            enemy.TakeDamage(batDamage);

            if (showDebugLogs)
            {
                Debug.Log("bat hit zombie");
            }
        }
    }

    void LateUpdate()
    {
        if (batHitbox != null)
        {
            batHitbox.transform.localPosition = new Vector3(
                lastAttackDirection.x * attackDistance,
                lastAttackDirection.y * attackDistance,
                0f
            );
        }
    }

    void OnDisable()
    {
        attackingNow = false;

        if (batHitbox != null)
        {
            batHitbox.SetActive(false);
        }
    }

    void OnDrawGizmosSelected()
    {
        Vector2 dir = Application.isPlaying ? lastAttackDirection : Vector2.up;
        Vector2 attackCenter = (Vector2)transform.position + dir * attackDistance;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackCenter, attackRadius);
    }
}