using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCDialogue : MonoBehaviour
{
    // Script References
    public GameManager gm;
    [SerializeField] public GameObject TextBox;
    [SerializeField] public TextMeshProUGUI DialogueText;
    private TextMeshProUGUI dialogueText;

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
        dialogueText = DialogueText.GetComponent<TextMeshProUGUI>();
    }

    public void Interact()
    {
        gm.isTalking= true;
        actualIdLine= 0;
        
        //
        DialogueTextBox.GetComponent<SpriteRenderer>().enabled = true;
        //
        
        NextLine();
    }

    public void NextLine(){
        if(!(actualIdLine>=dialogueLines.Count)){
            dialogueText.text = (GetDialogueLineById(actualIdLine)).line;
            actualIdLine++;
        }else{
            //
            TextBox.GetComponent<SpriteRenderer>().enabled = false;
            dialogueText.text = "";
            //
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
