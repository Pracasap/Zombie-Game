using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LightningFlash : MonoBehaviour
{
    [SerializeField] private Image flashImage;
    [SerializeField] private float minWait = 7f;
    [SerializeField] private float maxWait = 15f;

    [SerializeField] private AudioSource thunderAudioSource;
    [SerializeField] private CameraShake cameraShake;
    [SerializeField] private float thunderDelay = 0.45f;

    [Header("Title Brighten")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private Color normalTitleColor = new Color32(255, 244, 244, 255);
    [SerializeField] private Color flashTitleColor = new Color32(255, 255, 255, 255);

    [Header("Zombie Reveal")]
    [SerializeField] private MenuZombieEvent menuZombieEvent;

    private void Start()
    {
        if (flashImage != null)
        {
            Color c = flashImage.color;
            c.a = 0f;
            flashImage.color = c;
        }

        if (titleText != null)
        {
            titleText.color = normalTitleColor;
        }

        StartCoroutine(LightningRoutine());
    }

    private IEnumerator LightningRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(minWait, maxWait);
            yield return new WaitForSeconds(waitTime);

            if (menuZombieEvent != null)
            {
                menuZombieEvent.LightningReveal();
            }

            if (flashImage != null)
            {
                yield return StartCoroutine(DoLightningFlash());
            }

            yield return new WaitForSeconds(thunderDelay);

            if (cameraShake != null)
            {
                cameraShake.Shake(0.15f, 0.05f);
            }

            if (thunderAudioSource != null)
            {
                thunderAudioSource.pitch = Random.Range(0.94f, 1.03f);
                thunderAudioSource.Play();
            }
        }
    }

    private IEnumerator DoLightningFlash()
    {
        yield return StartCoroutine(SetFlashState(0.16f, 0.04f, true));
        yield return StartCoroutine(SetFlashState(0.04f, 0.06f, false));
        yield return new WaitForSeconds(0.03f);
        yield return StartCoroutine(SetFlashState(0.22f, 0.03f, true));
        yield return StartCoroutine(SetFlashState(0f, 0.18f, false));
    }

    private IEnumerator SetFlashState(float targetAlpha, float duration, bool brightenTitle)
    {
        if (flashImage == null)
        {
            yield break;
        }

        float startAlpha = flashImage.color.a;
        float time = 0f;

        Color titleStartColor = normalTitleColor;
        Color titleTargetColor = brightenTitle ? flashTitleColor : normalTitleColor;

        if (titleText != null)
        {
            titleStartColor = titleText.color;
        }

        while (time < duration)
        {
            time += Time.deltaTime;
            float t = time / duration;

            Color flashColor = flashImage.color;
            flashColor.a = Mathf.Lerp(startAlpha, targetAlpha, t);
            flashImage.color = flashColor;

            if (titleText != null)
            {
                titleText.color = Color.Lerp(titleStartColor, titleTargetColor, t);
            }

            yield return null;
        }

        Color finalFlashColor = flashImage.color;
        finalFlashColor.a = targetAlpha;
        flashImage.color = finalFlashColor;

        if (titleText != null)
        {
            titleText.color = titleTargetColor;
        }
    }
}