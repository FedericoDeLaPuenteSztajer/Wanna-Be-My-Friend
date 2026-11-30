using System.Collections;
using System.Collections.Generic;
//using System.Diagnostics;
using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    // Scripts References
    [SerializeField]
    public PlayerModifier playerModifierReference;
    [SerializeField]
    public GameManager gm;
    [SerializeField] public DayManager dm;

    // Other References
    [SerializeField] public ScreenFade screenFade;
    public NPCDialogue npcDialogue;

    // Common Variables
    private List<GameObject> nearInteractiveObjects = new List<GameObject>();
    [SerializeField] private const string INTERACTIVE_TAG = "Interactive";
    [SerializeField] private const double TIME_TO_INTERACT = 1.5;
    private double timer = TIME_TO_INTERACT;

    void Update()
    {
        if (!gm.isLoading && timer <= TIME_TO_INTERACT)
        {
            timer += 0.005;
        }
    }

    public void OnInteract()
    {
        if (gm.isLoading || nearInteractiveObjects.Count == 0 || timer < TIME_TO_INTERACT)
            return;

        // Durante una charla, el control lo tiene NPCDialogue
        if (gm.isTalking)
        {
            if (!npcDialogue.selecting)
            {
                timer = 0;
                npcDialogue.NextLine();
            }
            // if is selecting, the input is handled by NPCDialogue
            return;
        }

        timer = 0;

        GameObject interactiveObject = nearInteractiveObjects[nearInteractiveObjects.Count - 1];
        Debug.Log("Interacting with " + interactiveObject.name);

        // not polimorfic -!-
        switch (interactiveObject.name)
        {
            case "Bed":
                Sleep(interactiveObject);
                break;
            case "Class Trigger":
                interactiveObject.GetComponent<ClassTrigger>().Interact();
                break;
            case "Wardrobe":
                interactiveObject.GetComponent<SceneManager>().ChangeScene();
                break;
            default:
                npcDialogue = interactiveObject.GetComponent<NPCDialogue>();
                npcDialogue.Interact();
                break;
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

    // Must be moved to Bed -!-
    private void Sleep(GameObject interactiveObject)
    {
        gm.isLoading = true;
        dm.timeManager.PauseTime();

        playerModifierReference.GoToSleep();
        interactiveObject.GetComponent<Bed>().Interact();

        dm.timeManager.ResumeTime();
        gm.isLoading = false;
    
    /*
    ScreenFade fade = ScreenFade.Instance;

    if (fade != null)
    {
        // Pausar el tiempo del juego.
        dm.timeManager.PauseTime();

        // Activar el fundido con el mensaje correspondiente.
        fade.StartFadeWithMessage(
            "Durmiendo durante la noche...",
            1f,
            2f,
            () =>
            {
                Debug.Log("dm.timeManager.isTimePaused: " + dm.timeManager.isTimePaused);

                playerModifierReference.GoToSleep();

                Debug.Log("dm.timeManager.isTimePaused: " + dm.timeManager.isTimePaused);

                // Reanudar el tiempo después de dormir.
                dm.timeManager.ResumeTime();
            }
        );
    }
    else
    {
        Debug.LogError("PlayerInteract: no se encontró ScreenFade.");
    }
    */
    }
}
