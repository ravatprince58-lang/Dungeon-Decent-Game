using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerShoot : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;

    public float bulletSpeed = 8f;

    public AmmoUI ammoUI;

    void Update()
    {
        RotateFirePoint();

        if (Input.GetMouseButtonDown(0) &&
            !EventSystem.current.IsPointerOverGameObject())
        {
            if(ammoUI.CanShoot())
            {
                Shoot();
                ammoUI.UseBullet();
            }
            else
            {
                Debug.Log("Out of ammo! Press R to reload.");
            }
        }

        if(Input.GetKeyDown(KeyCode.R))
        {
            ammoUI.StartReload();
        }
    }

    void RotateFirePoint()
    {
        Vector3 mousePos =
            Camera.main.ScreenToWorldPoint(Input.mousePosition);

        mousePos.z = 0f;

        Vector2 direction =
            mousePos - firePoint.position;

        float angle =
            Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        firePoint.rotation =
            Quaternion.Euler(0f, 0f, angle);
    }

    void Shoot()
    {
        Debug.Log("Shooting!");

        Instantiate(
            bulletPrefab,
            firePoint.position,
            firePoint.rotation);
    }
}