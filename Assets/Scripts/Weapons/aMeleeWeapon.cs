using UnityEngine;

public abstract class aMeleeWeapon : aWeapon
{

    [SerializeField] protected float firerate = 1;
    protected float nextFireTime = 0;

    protected abstract void Fire();

    protected override void Attack()
    {
        if (Time.time >= nextFireTime)
        {


            nextFireTime = Time.time + firerate;
            Fire();
        }
    }
}
