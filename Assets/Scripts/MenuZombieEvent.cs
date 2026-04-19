using System.Collections;
using UnityEngine;

public class MenuZombieEvent : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;

    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform midPoint;
    [SerializeField] private Transform endPoint;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 0.9f;

    [Header("Fade")]
    [SerializeField] private float fadeInTime = 0.8f;
    [SerializeField] private float fadeOutTime = 1.0f;

    [Header("Colors")]
    [SerializeField] private Color hiddenColor = new Color32(70, 82, 70, 0);
    [SerializeField] private Color visibleColor = new Color32(78, 92, 78, 150);

    [Header("Lightning Reveal")]
    [SerializeField] private float lightningRevealHold = 0.08f;
    [SerializeField] private float lightningRevealFadeBackTime = 0.25f;
    [SerializeField] private bool brightenDuringLightning = true;

    private Coroutine lightningRoutine;

    private void Reset()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    private void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        if (startPoint != null)
        {
            transform.position = startPoint.position;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.color = hiddenColor;
        }
    }

    private void Start()
    {
        if (animator != null)
        {
            animator.speed = 0.85f;
        }

        StartCoroutine(PlayZombiePass());
    }

    private IEnumerator PlayZombiePass()
    {
        if (startPoint == null || midPoint == null || endPoint == null || spriteRenderer == null)
        {
            yield break;
        }

        transform.position = startPoint.position;
        SetFacingRight(true);
        spriteRenderer.color = hiddenColor;

        yield return StartCoroutine(FadeTo(visibleColor, fadeInTime));
        yield return StartCoroutine(MoveToPoint(midPoint.position));
        yield return StartCoroutine(MoveToPoint(endPoint.position));
        yield return StartCoroutine(FadeTo(hiddenColor, fadeOutTime));

        gameObject.SetActive(false);
    }

    private IEnumerator MoveToPoint(Vector3 target)
    {
        while (Vector3.Distance(transform.position, target) > 0.02f)
        {
            if (target.x > transform.position.x)
            {
                SetFacingRight(true);
            }
            else
            {
                SetFacingRight(false);
            }

            transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
            yield return null;
        }
    }

    private IEnumerator FadeTo(Color targetColor, float duration)
    {
        Color startColor = spriteRenderer.color;
        float time = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;
            spriteRenderer.color = Color.Lerp(startColor, targetColor, t);
            yield return null;
        }

        spriteRenderer.color = targetColor;
    }

    private void SetFacingRight(bool facingRight)
    {
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * (facingRight ? 1f : -1f);
        transform.localScale = scale;
    }

    public void LightningReveal()
    {
        if (spriteRenderer == null || !gameObject.activeInHierarchy)
        {
            return;
        }

        if (lightningRoutine != null)
        {
            StopCoroutine(lightningRoutine);
        }

        lightningRoutine = StartCoroutine(LightningFlashRoutine());
    }

    private IEnumerator LightningFlashRoutine()
    {
        Color current = spriteRenderer.color;

        Color flashColor = current;

        if (brightenDuringLightning)
        {
            flashColor = new Color(
                Mathf.Min(current.r * 1.3f, 1f),
                Mathf.Min(current.g * 1.3f, 1f),
                Mathf.Min(current.b * 1.3f, 1f),
                1f
            );
        }
        else
        {
            flashColor = new Color(current.r, current.g, current.b, 1f);
        }

        spriteRenderer.color = flashColor;

        yield return new WaitForSeconds(lightningRevealHold);

        float t = 0f;

        while (t < lightningRevealFadeBackTime)
        {
            t += Time.deltaTime;
            float lerp = t / lightningRevealFadeBackTime;
            spriteRenderer.color = Color.Lerp(flashColor, current, lerp);
            yield return null;
        }

        spriteRenderer.color = current;
        lightningRoutine = null;
    }
}