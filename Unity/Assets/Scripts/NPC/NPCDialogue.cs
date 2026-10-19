using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCDialogue : MonoBehaviour
{
    // Script References
    public GameManager gm;

    // Common Variables
    [SerializeField] public List<string> dialogueLines {get; private set;}
    public string actualLine= -1;

    public void Start(){
        gm = FindObjectOfType<GameManager>();
    }

    public void Interact()
    {
        gm.talking= true;
        actualLine= 0;
        NextLine();
    }

    public void NextLine(){
        Debug.Log(dialogueLines[0]);
        actualLine++;
    }
}
