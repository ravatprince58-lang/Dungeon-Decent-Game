using TMPro;
using UnityEngine;

public class AmmoUI : MonoBehaviour
{
    public int maxAmmo = 30;
    public int currentAmmo = 30;
    public int reserveAmmo = 0;

    public float reloadTime = 2f;
    private bool isReloading = false;

    public TextMeshProUGUI ammoText;

    void Start()
    {
        currentAmmo = 30;
        reserveAmmo = 0;
        UpdateAmmoUI();
    }

    public bool CanShoot()
    {
        return currentAmmo > 0 && !isReloading;
    }

    public void UseBullet()
    {
        Debug.Log("Before Shoot = " + currentAmmo + "/" + reserveAmmo);

        currentAmmo--;

        Debug.Log("After Shoot = " + currentAmmo + "/" + reserveAmmo);

        UpdateAmmoUI();
    }

    public void AddAmmo(int amount)
    {
        Debug.Log("Before AddAmmo = " + currentAmmo + "/" + reserveAmmo);

        reserveAmmo += amount;

        Debug.Log("After AddAmmo = " + currentAmmo + "/" + reserveAmmo);

        UpdateAmmoUI();
    }

    public void StartReload()
    {
        if (isReloading)
            return;

        if (reserveAmmo <= 0)
            return;

        if (currentAmmo == maxAmmo)
            return;

        StartCoroutine(Reload());
    }

    System.Collections.IEnumerator Reload()
    {
        isReloading = true;

        Debug.Log("Before Reload = " + currentAmmo + "/" + reserveAmmo);

        yield return new WaitForSeconds(reloadTime);

        int ammoNeeded = maxAmmo - currentAmmo;
        int ammoToReload = Mathf.Min(ammoNeeded, reserveAmmo);

        currentAmmo += ammoToReload;
        reserveAmmo -= ammoToReload;

        Debug.Log("After Reload = " + currentAmmo + "/" + reserveAmmo);

        isReloading = false;

        UpdateAmmoUI();
    }

    void UpdateAmmoUI()
    {
        ammoText.text = "Ammo: " + currentAmmo + "/" + reserveAmmo;
    }
}