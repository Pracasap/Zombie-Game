using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class EnemyHealthUI : MonoBehaviour
{
    public EnemyController enemy;
    public Image healthFillImage;
    public GameObject healthBarRoot;
    public float visibleTime = 1.5f;

    private Coroutine hideRoutine;

    void Start()
    {
        // 🔥 hide by default
        if (healthBarRoot != null)
        {
            healthBarRoot.SetActive(false);
        }

        // start full
        if (healthFillImage != null)
        {
            healthFillImage.fillAmount = 1f;
        }
    }

    void LateUpdate()
    {
        if (enemy == null || healthFillImage == null)
        {
            return;
        }

        // update health value
        healthFillImage.fillAmount = enemy.GetHealthPercent();

        // keep bar upright
        transform.rotation = Quaternion.identity;
    }

    public void ShowHealthBar()
    {
        if (healthBarRoot == null)
        {
            return;
        }

        // show instantly
        healthBarRoot.SetActive(true);

        // reset timer if hit again
        if (hideRoutine != null)
        {
            StopCoroutine(hideRoutine);
        }

        hideRoutine = StartCoroutine(HideLater());
    }

    IEnumerator HideLater()
    {
        yield return new WaitForSeconds(visibleTime);

        if (healthBarRoot != null && enemy != null && enemy.health > 0)
        {
            healthBarRoot.SetActive(false);
        }
    }
}