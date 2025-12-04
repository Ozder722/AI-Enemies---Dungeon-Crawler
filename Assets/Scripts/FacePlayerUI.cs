using UnityEngine;


public class FacePlayer : MonoBehaviour
    {
        [SerializeField] private Transform player;   // reference til spillerens transform

        void Update()
        {
            transform.LookAt(player);
        }
    }

