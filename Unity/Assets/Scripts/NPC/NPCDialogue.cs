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
    public class DialogueLine
    {
        public int id;
        public string line;
    }

    [SerializeField] private List<DialogueLine> dialogueLines;
    public int actualIdLine= -1;

    private bool selecting= false;
    private int selectedIndex= 1;

    // Methods

    public void Start(){
        gm = FindObjectOfType<GameManager>();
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