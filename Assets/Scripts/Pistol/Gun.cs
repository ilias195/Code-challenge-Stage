using System.Collections.Generic;
using UnityEngine;

public class Gun : EquipmentItem
{
    [Header("Gun Settings")]
    [SerializeField] private bool automatic;
    [SerializeField] private float timeBetweenShots = 0.15f;

    [Header("Bullet Settings")]
    [SerializeField] private Transform muzzle;
    [SerializeField] private float bulletSpeed = 15f;

    private List<Rigidbody> bullets = new List<Rigidbody>();

    private bool isFiring;
    private float nextFireTime;

    public override void Use()
    {
        isFiring = automatic;
        Shoot();
    }

    public override void StopUse()
    {
        isFiring = false;
    }

    private void Update()
    {
        if (isFiring && IsEquipped)
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        if (bullets.Count == 0)
            return;

        if (Time.time < nextFireTime)
            return;

        Rigidbody bullet = Instantiate(
            bullets[0],
            muzzle.position,
            muzzle.rotation
        );

        bullet.linearVelocity = muzzle.forward * bulletSpeed;

        bullets.RemoveAt(0);

        nextFireTime = Time.time + timeBetweenShots;

        Destroy(bullet.gameObject, 5f);

        
    }

    public void ToggleFireMode()
    {
        automatic = !automatic;

        StopUse();
;
    }

    public bool Reload(List<Rigidbody> newBullets)
    {
        if (newBullets.Count == 0)
            return false;

        bullets = newBullets;


        return true;
    }
}
