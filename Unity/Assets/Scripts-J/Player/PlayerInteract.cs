using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInteract : MonoBehaviour
{

    private List<GameObject> nearInteractiveObjects = new List<GameObject>();
    [SerializeField] private const string interactiveTag = "Interactive";

    void Start()
    {

    }

    void Update()
    {
        
    }

    public void OnInteract()
    {
        Debug.Log("Interacted");
        //GoToSleep

        if (nearInteractiveObjects.Count > 0)
        {
            GameObject interactiveObject = nearInteractiveObjects[nearInteractiveObjects.Count - 1];
            /*
            if (interactiveObject)
            {
                case :
                    break;

            } */  
        }

    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("OnTriggerEnter2D: " + collision.gameObject.name);
        try 
        {
            if (collision.gameObject.CompareTag(interactiveTag) && !nearInteractiveObjects.Contains(collision.gameObject))
            {
                nearInteractiveObjects.Add(collision.gameObject);
                Debug.Log("Added " + collision.gameObject.name + " to nearInteractiveObjects");
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Error adding gameObject to nearInteractiveObjects: " + ex.Message);
        }
    }

    public void OnTriggerExit2D(Collider2D collision)
    {
        try
        {
            if (collision.gameObject.CompareTag(interactiveTag))
            {
                nearInteractiveObjects.Remove(collision.gameObject);
                Debug.Log("Revomed " + collision.gameObject.name + " from nearInteractiveObjects");
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Error removing gameObject to nearInteractiveObjects: " + ex.Message);
        }
    }

}
