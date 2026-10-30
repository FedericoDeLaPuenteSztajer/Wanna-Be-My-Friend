using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPCDialogue : MonoBehaviour
{
    // References ----------------------------------<
    public GameManager gm;
    [SerializeField] public GameObject DialogueBox;
    [SerializeField] public GameObject DialogueText;

    [SerializeField] public List<GameObject> OptionsText;

    // Particular Clases ----------------------------------<
    [System.Serializable]
    public class Dialogue
    {
        public int id;
        public List<DialogueLine> Lines = new List<DialogueLine>();
    }

    [System.Serializable]
    public class DialogueLine
    {
        public string line;
        public int id;
        public bool hasOptions;

        public string option1Text;
        public string option2Text;

        public int option1Link;
        public int option2Link;
    }

    // Common Variables ----------------------------------<
    [SerializeField] private List<Dialogue> ConversationsList;
    [SerializeField] private List<DialogueLine> actualConversation;
    public int actualIdLine = 0;

    public bool selecting = false;
    private int selectedIndex = 1;

    // Get Methods ----------------------------------<

    private Dialogue GetConversationById(int id)
    {
        Dialogue c = null;
        for (int i = 0; i < ConversationsList.Count; i++)
        {
            if (ConversationsList[i].id == id)
            {
                c = ConversationsList[i];
            }
        }
        return c;
    }

    private DialogueLine GetDialogueLineById(int id)
    {
        DialogueLine dL = null;
        for (int i = 0; i < actualConversation.Count; i++)
        {
            if (actualConversation[i].id == id)
            {
                dL = actualConversation[i];
            }
        }
        return dL;
    }

    // Main Methods ----------------------------------<

    public void Start()
    {
        gm = FindObjectOfType<GameManager>();

        ConversationsList = new List<Dialogue>();
        actualConversation = GetConversationById(0).Lines;
    }

    public void Update()
    {
        if (selecting)
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                SelectingOption(0);
            }
            else if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                SelectingOption(1);
            }
            else if (Input.GetKeyDown(KeyCode.Z))
            {
                ConfirmSelection();
            }
        }
    }

    public void Interact()
    {
        gm.isTalking = true;
        selecting = false;
        actualIdLine = 0;

        //
        DialogueBox.GetComponent<Image>().enabled = true;
        //

        NextLine();
    }

    public void NextLine()
    {
        if (!(actualIdLine >= actualConversation.Count))
        {

            DialogueLine currentLine = GetDialogueLineById(actualIdLine);

            DialogueText.GetComponent<TextMeshProUGUI>().text = currentLine.line;

            if (currentLine.hasOptions)
            {
                selecting = true;

                OptionsText[0].GetComponent<TextMeshProUGUI>().text = currentLine.option1Text;
                OptionsText[1].GetComponent<TextMeshProUGUI>().text = currentLine.option2Text;

                SelectingOption(0);
            }

            actualIdLine++;
        }
        else
        {
            //
            DialogueBox.GetComponent<Image>().enabled = false;
            DialogueText.GetComponent<TextMeshProUGUI>().text = "";
            //
            actualIdLine = 0;
            gm.isTalking = false;
        }
    }

    // Options Methods ----------------------------------<

    private void SelectingOption(int i)
    {
        if (selectedIndex != i)
        {
            for (int u = 0; u < OptionsText.Count; u++)
            {
                string text = OptionsText[u].GetComponent<TextMeshProUGUI>().text;

                if (u == i)
                {
                    text = "> " + text;
                }
                else if (text.StartsWith("> "))
                {
                    text = text.Substring(2);
                }

                OptionsText[u].GetComponent<TextMeshProUGUI>().text = text;
            }

            selectedIndex = i;
        }
    }

    private void ConfirmSelection()
    {

        DialogueLine currentLine = GetDialogueLineById(actualIdLine);

        actualConversation = GetConversationById(selectedIndex == 0 ? currentLine.option1Link : currentLine.option2Link).Lines;

        OptionsText[0].GetComponent<TextMeshProUGUI>().text = "";
        OptionsText[1].GetComponent<TextMeshProUGUI>().text = "";

        Interact();
    }
}