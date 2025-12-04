using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class WeaponSwap : MonoBehaviour
{
    [SerializeField] private GameObject RangedWeapon;
    [SerializeField] private GameObject MeleeWeapon;

    [SerializeField] private int heal = 5;

    private bool canHeal = true;
    [SerializeField] float healDelay = 3;
    [SerializeField] Image loadImg;
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            RangedWeapon.SetActive(true);
            MeleeWeapon.SetActive(false);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            RangedWeapon.SetActive(false);
            MeleeWeapon.SetActive(true);
        }
        if(loadImg != null && !canHeal)
        {
            loadImg.fillAmount -= Time.deltaTime/healDelay;
        }

        if (loadImg != null && Input.GetKeyDown(KeyCode.Q) && canHeal)
        {
            GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerHealth>().UpdateHealth(-heal);
            canHeal = false;
            loadImg.fillAmount = 1;
            Invoke("HealReset", healDelay);
        }

       
    }

    private void HealReset()
    {
        canHeal = true;
        loadImg.fillAmount = 0;
    }

}
