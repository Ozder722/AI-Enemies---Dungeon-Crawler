    using UnityEngine;

    public abstract class aWeapon : MonoBehaviour
    {

        [SerializeField] protected KeyCode attackInputKey = KeyCode.Mouse0;
        // Update is called once per frame
        void Update()
        {
        
            if (Input.GetKeyDown(attackInputKey))
            {
                 
                Attack();
            }

        }

        protected abstract void Attack();

    }
