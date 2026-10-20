using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCDialogue : MonoBehaviour
{
    // Script References
    public GameManager gm;

    // Common Variables
    [System.Serializable]
    public class DialogueLine
    {
        public int id;
        public string line;
    }

    [SerializeField] private List<DialogueLine> dialogueLines;
    public int actualIdLine= -1;

    public void Start(){
        gm = FindObjectOfType<GameManager>();
    }

    public void Interact()
    {
        gm.isTalking= true;
        actualIdLine= 0;
        NextLine();
    }

    public void NextLine(){

        //Debug.Log(dialogueLines.[0]);
        actualIdLine++;
    }

    public string GetLineById(int id){


        //for(i=0; i<)
        return "";
    }
}
