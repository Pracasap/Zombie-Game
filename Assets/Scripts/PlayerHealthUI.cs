using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public Image healthFillImage;

    void Update()
    {
        if (playerHealth == null || healthFillImage == null)
        {
            return;
        }

        healthFillImage.fillAmount = playerHealth.GetHealthPercent();
    }
}