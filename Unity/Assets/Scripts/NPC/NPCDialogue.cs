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
        
        // Se ABRE la caja de dialogo
        
        NextLine();
    }

    public void NextLine(){
        if(!(actualIdLine>=dialogueLines.Count)){
            Debug.Log((GetDialogueLineById(actualIdLine)).line);
            actualIdLine++;
        }else{
            // Se CIERRA la caja de dialogo
            actualIdLine= -1;
            gm.isTalking= false;
        }
    }

    public DialogueLine GetDialogueLineById(int id){
        DialogueLine dL= null;
        for(int i=0; i<dialogueLines.Count; i++){
            if(dialogueLines[i].id==id){
                dL= dialogueLines[i];
            }
        }
        return dL;
    }
}
