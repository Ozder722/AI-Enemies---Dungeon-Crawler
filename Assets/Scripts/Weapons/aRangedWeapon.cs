using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public abstract class aRangedWeapon : aWeapon
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] protected float firerate = 1;
    [SerializeField] protected float bulletspeed = 1;
    [SerializeField] protected float bulletrange = 1;
    [SerializeField] protected GameObject bulletprefab;
    [SerializeField] protected Transform firepoint;

    [SerializeField] protected float upPower = 10;
    [SerializeField] protected float forwardPower = 10;

    protected float lifespan;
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

