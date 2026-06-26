using System.Collections;
using System.Collections.Generic;
//using System.Diagnostics;
using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    // Scripts
    public PlayerModifier playerModifierReference;
    public GameManager gameManagerReference;

    private List<GameObject> nearInteractiveObjects = new List<GameObject>();
    [SerializeField] private const string interactiveTag = "Interactive";
    [SerializeField] private const double timeToInteract = 1;
    private double timer;

    // Interactable Object Strings
    private const string BED = "Bed";

    void Start()
    {
        timer = 0;
    }

    void Update()
    {
        if (!gameManagerReference.isLoading)
        {
            timer += 0.005;
        }
    }

    public void OnInteract()
    {
        if (!gameManagerReference.isLoading && nearInteractiveObjects.Count > 0 && timer >= timeToInteract)
        {
            timer = 0;

            GameObject interactiveObject = nearInteractiveObjects[nearInteractiveObjects.Count - 1];
            Debug.Log("Interacting with " + interactiveObject);

            switch (interactiveObject.name)
            {
                case BED:
                    {
                        playerModifierReference.GoToSleep();
                        break;
                    }
            }
        }
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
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
            Debug.Log("Error adding gameObject to nearInteractiveObjects: " + ex.Message);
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
            Debug.Log("Error removing gameObject to nearInteractiveObjects: " + ex.Message);
        }
    }
}