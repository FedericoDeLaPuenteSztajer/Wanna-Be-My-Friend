using System.Collections;
using System.Collections.Generic;
//using System.Diagnostics;
using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    // Scripts
    public PlayerModifier playerModifierReference;
    public GameManager gm;

    private List<GameObject> nearInteractiveObjects = new List<GameObject>();
    [SerializeField] private const string INTERACTIVE_TAG = "Interactive";
    [SerializeField] private const double TIME_TO_INTERACT = 1;
    private double timer;

    // Interactable Object Strings
    private const string BED = "Bed";

    void Start()
    {
        timer = 0;
    }

    void Update()
    {
        if (!gm.isLoading && timer <= TIME_TO_INTERACT)
        {
            timer += 0.005;
        }
    }

public void OnInteract()
    {
        Debug.Log("ON INTERACT SE EJECUTÓ");

        Debug.Log("gm.isLoading = " + gm.isLoading);
        Debug.Log("Objetos cercanos = " + nearInteractiveObjects.Count);
        Debug.Log("Timer = " + timer);

        if (!gm.isLoading && nearInteractiveObjects.Count > 0 && timer >= TIME_TO_INTERACT)
        {
            timer = 0;

            GameObject interactiveObject = nearInteractiveObjects[nearInteractiveObjects.Count - 1];

            Debug.Log("Interacting with " + interactiveObject.name);

            switch (interactiveObject.name)
            {
                case BED:
                    {
                        Debug.Log("SE DETECTÓ LA CAMA");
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
            if (collision.gameObject.CompareTag(INTERACTIVE_TAG) && !nearInteractiveObjects.Contains(collision.gameObject))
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
            if (collision.gameObject.CompareTag(INTERACTIVE_TAG))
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