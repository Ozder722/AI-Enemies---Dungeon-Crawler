using System.Collections.Generic;
using UnityEngine;



public class InteractionUI : MonoBehaviour
{
    public GameObject pressX_UI;   // UI elementet der vises
    private bool playerInside = false;

    //Gameobejtct enable/disable
    [SerializeField] private List<GameObject> objectsToDisable = new List<GameObject>();
    [SerializeField] private List<GameObject> objectsToEnable = new List<GameObject>();

    [Header("Liste til eventuelle fjender")]
    [SerializeField] public List<GameObject> thisroomsEnemy;
    [SerializeField] KeyCode key = KeyCode.E;
    void Start()
    {
        if (pressX_UI != null) { 
            pressX_UI.SetActive(false); // skjul ved start
        }

    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
            if (pressX_UI != null)
            {
                pressX_UI.SetActive(true);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
            if (pressX_UI != null)
            {
                pressX_UI.SetActive(false);
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (Input.GetKeyDown(key))
        {
            Debug.Log("Spilleren trykkede "+ key.ToString() +"!");
            DoInteraction();
        
        }
    }
    

    public void DoInteraction()
    {
        Debug.Log(gameObject.name);
        ObjectState();

    }
    public void ObjectState()
    {
        foreach (GameObject obj in objectsToDisable)
        {
            if (obj != null)
                obj.SetActive(false);
        }

        foreach (GameObject obj in objectsToEnable)
        {
            if (obj != null)
                obj.SetActive(true);
        }
    }

    public void RemoveFromEnemyList(GameObject g)
    {
        thisroomsEnemy.Remove(g);
        //effect that happens when an enemy is removed from the list
        if (thisroomsEnemy.Count == 0)  //aktiver/deaktiver objetker hvis rummets liste er 0
        {
            Debug.Log(gameObject.name);
            DoInteraction();
        }
    }
}

