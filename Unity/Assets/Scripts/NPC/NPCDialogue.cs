using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPCDialogue : MonoBehaviour
{
    // Script References
    public GameManager gm;
    [SerializeField] public GameObject DialogueBox;
    [SerializeField] public GameObject DialogueText;
    //DialogueText.GetComponent<TextMeshProUGUI>();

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
        
        //
        DialogueBox.GetComponent<Image>().enabled = true;
        //
        
        NextLine();
    }

    public void NextLine(){
        Debug.Log("Next line...");

        if(!(actualIdLine>=dialogueLines.Count)){
            DialogueText.GetComponent<TextMeshProUGUI>().text = GetDialogueLineById(actualIdLine).line;
            actualIdLine++;
        }else{
            //
            DialogueBox.GetComponent<Image>().enabled = false;
            DialogueText.GetComponent<TextMeshProUGUI>().text = "";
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