using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponControl : MonoBehaviour
{
    public int dmg;
    public float firerate, range, reloadTime, timeBetweenShots;
    public int magSize;
    public bool allowHold;
    private int bulletsLeft, bulletsShot;

    private bool shooting, ready, reloading;

    public Camera cam;
    public RaycastHit rayHit;
    public LayerMask whatIsEmemy;

    void Start()
    {
        bulletsLeft = magSize;
        ready = true;
    }

    private void myInput()
    {
        if (allowHold)
        {
            shooting = Input.GetKey(KeyCode.Mouse0);
        }
        else
        {
            shooting = Input.GetKeyDown(KeyCode.Mouse0);
        }
        if (Input.GetKeyDown(KeyCode.R) && bulletsLeft < magSize && !reloading)
        {
            reload();
        }

        if (ready && shooting && !reloading && bulletsLeft > 0)
        {
            shoot();
        }
    }

    private void reload()
    {
        reloading = true;
        Debug.Log("Im reloading");
        Invoke("reloadFinish", reloadTime);
    }

    private void reloadFinish()
    {
        bulletsLeft = magSize;
        reloading = false;
    }

    private void shoot()
    {
        Debug.Log("shoot");
        ready = false;
        bulletsLeft--;

        Debug.DrawRay(cam.transform.position, cam.transform.forward * range, Color.red, 1f);

        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out rayHit, range, whatIsEmemy))
        {
            Debug.Log($"Raycast hit: {rayHit.collider.name} | Layer: {rayHit.collider.gameObject.layer}");

            var ai = rayHit.collider.GetComponentInParent<ShootAi>();
            if (ai != null)
            {
                ai.TakeDamage(dmg);
            }
            else
            {
                Debug.Log("Hit object has no ShootAi component.");
            }
        }
        else
        {
            Debug.Log("Ray missed");
        }
        Invoke("ResetShot", timeBetweenShots);
    }

    private void ResetShot()
    {
        ready = true;
    }

    private void FixedUpdate()
    {
        myInput();
    }
}
