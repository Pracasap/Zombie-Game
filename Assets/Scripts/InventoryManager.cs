using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public bool hasShotgun;
    public bool hasHandgun;
    public GameObject handgun;
    public GameObject shotgun;

    public int currentShotgunAmmo = 0;
    public int maxShotgunAmmo = 150;
    public int shotgunAmmoPerShot = 3;
    public int currentHandgunAmmo = 0;
    public int maxHandgunAmmo = 50;
    public int handgunAmmoPerShot = 1;

    //Add weapon sprites to weapon bar
    public void GiveHandgun()
    {
        hasHandgun = true;
        handgun.SetActive(true);
    }

    public void GiveShotgun()
    {
        hasShotgun = true;
        shotgun.SetActive(true);
    }

    public void AddAmmo(int ammoCount)
    {
        currentHandgunAmmo += ammoCount;
        currentShotgunAmmo += ammoCount * 3;

        if(currentHandgunAmmo > maxHandgunAmmo)
        {
            currentHandgunAmmo = maxHandgunAmmo;
        }
        if(currentShotgunAmmo > maxShotgunAmmo)
        {
            currentShotgunAmmo = maxShotgunAmmo;
        }
    }

    public void FireHandgun()
    {
        currentHandgunAmmo -= handgunAmmoPerShot;
    }

    public void FireShotgun()
    {
        currentShotgunAmmo -= shotgunAmmoPerShot;
    }
}
