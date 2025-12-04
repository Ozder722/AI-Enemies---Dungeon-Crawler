using UnityEngine;

public class SingleShot : aRangedWeapon
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Fire()
    {
        Debug.Log("Singleshot - fire");
        Rigidbody rb = Instantiate(bulletprefab, firepoint.transform.position, firepoint.transform.rotation).GetComponent<Rigidbody>();

        //rb.AddForce(transform.forward * forwardPower, ForceMode.Impulse); //acceleration
        //rb.AddForce(transform.up * upPower, ForceMode.Impulse);
        rb.AddForce(firepoint.transform.forward * forwardPower, ForceMode.Impulse);
        rb.AddForce(firepoint.transform.up * upPower, ForceMode.Impulse);


    }



}
