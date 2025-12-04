using System.Collections;
using UnityEngine;

public class SwordSwingScript : MonoBehaviour
{
    public GameObject sword;
    private Animator swordAnim;
    private void Start()
    {
        swordAnim = sword.GetComponent<Animator>();
    }
    void Update()
    {
        if(Input.GetMouseButtonDown(0)) 
        {
            Debug.Log("sving! Mus trykket på");
            SwordSwing();
                
        }
    }

    void SwordSwing()
    {
        Debug.Log("inde i funktion SwordSwing");
        swordAnim.SetTrigger("Swing");
        Debug.Log("play swordSwing");
    }
    
}
