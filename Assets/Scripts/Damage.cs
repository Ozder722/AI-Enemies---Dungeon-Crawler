using UnityEngine;

public class Damage : MonoBehaviour
{
    public int damage = 1;
    public int nonDamageableLayer;

    private void OnCollisionEnter(Collision collision)
    {

        if (collision.gameObject.layer == nonDamageableLayer)
        {
            return;
        }
        collision.gameObject.GetComponent<IDamageAble>()?.TakeDamage(damage);
        Debug.Log("av");
        Destroy(this.gameObject);


    }
    private void OnTriggerEnter(Collider other)
    {

        if (other.gameObject.layer == nonDamageableLayer)
        {
            return;
        }
        other.gameObject.GetComponent<IDamageAble>()?.TakeDamage(damage);
        Debug.Log("av");
        //Destroy(this.gameObject);


    }
}

