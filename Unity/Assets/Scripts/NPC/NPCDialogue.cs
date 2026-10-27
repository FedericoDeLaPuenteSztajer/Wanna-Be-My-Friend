using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPCDialogue : MonoBehaviour
{
    // References
    public GameManager gm;
    [SerializeField] public GameObject DialogueBox;
    [SerializeField] public GameObject DialogueText;

    [SerializeField] public List<GameObject> OptionsText;

    // Common Variables
    [System.Serializable]
    private class Conversation
    {
        public int id;
        public List<DialogueLine> dialogueLines;
    }

    [System.Serializable]
    private class DialogueLine
    {
        public int id;
        public string line;
    }

    [SerializeField] private List<Conversation> ConversationsList;

    [SerializeField] private List<DialogueLine> actualDialogueLines;
    public int actualIdLine= -1;

    private bool selecting= false;
    private int selectedIndex= 1;

    // Methods

    public void Start(){
        gm = FindObjectOfType<GameManager>();

        actualDialogueLines= GetConversationById(0).dialogueLines;
    }

    public void Update(){
        if(selecting){
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                SelectingOption(0);
            } else if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                SelectingOption(1);
            } else if (Input.GetKeyDown(KeyCode.Z))
            {
                ConfirmSelection();
            }
        }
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
        if(!(actualIdLine>=actualDialogueLines.Count)){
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

    private Conversation GetConversationById(int id){
        Conversation c= null;
        for(int i=0; i<ConversationsList.Count; i++){
            if(ConversationsList[i].id==id){
                c= ConversationsList[i];
            }
        }
        return c;
    }

    private DialogueLine GetDialogueLineById(int id){
        DialogueLine dL= null;
        for(int i=0; i<actualDialogueLines.Count; i++){
            if(actualDialogueLines[i].id==id){
                dL= actualDialogueLines[i];
            }
        }
        return dL;
    }

    private void SelectingOption(int i){
        if(selectedIndex!=i){
            for (int u=0; u<OptionsText.Count; u++){
                if(u==i){
                    OptionsText[u].GetComponent<TextMeshProUGUI>().text = "> " + OptionsText[u].GetComponent<TextMeshProUGUI>().text;
                }else{
                    OptionsText[u].GetComponent<TextMeshProUGUI>().text = (OptionsText[u].GetComponent<TextMeshProUGUI>().text).Substring(2, (OptionsText[u].GetComponent<TextMeshProUGUI>().text).Length-1);
                }
            }
            selectedIndex = i;
        }
    }

    private void ConfirmSelection(){
        Debug.Log("Lol");
    }
}