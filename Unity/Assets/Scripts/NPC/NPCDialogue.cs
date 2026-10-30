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

        public List<string> optionsText = new List<string>();
        public List<int> optionsLink = new List<int>();
    }

    // Common Variables ----------------------------------<
    [SerializeField] private List<Dialogue> ConversationsList;
    [SerializeField] private List<DialogueLine> actualConversation;
    public int actualIdLine = 0;

    [SerializeField]
    public bool selecting = false;
    [SerializeField]
    private int selectedIndex = 0;
    private double smallTimer = 0.0f;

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
        actualConversation = GetConversationById(0).Lines;
    }

    public void Update()
    {
        if (selecting && smallTimer < 1.0f)
        {
            smallTimer += 0.005f;
        }

        if (selecting && smallTimer >= 1.0f)
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                SelectingOption(0);
                smallTimer = 0;
            }
            else if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                SelectingOption(1);
                smallTimer = 0;
            }
            else if (Input.GetKeyDown(KeyCode.Z))
            {
                ConfirmSelection();
                smallTimer = 0;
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

                OptionsText[0].GetComponent<TextMeshProUGUI>().text = currentLine.optionsText[0];
                OptionsText[1].GetComponent<TextMeshProUGUI>().text = currentLine.optionsText[1];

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

            Debug.Log("selectedIndex: " + selectedIndex);
            selectedIndex = GetDialogueLineById(actualIdLine - 1).optionsLink[i];
            Debug.Log("selectedIndex: " + selectedIndex);

        }
    }

    private void ConfirmSelection()
    {
        /*

        DialogueLine currentLine = GetDialogueLineById(actualIdLine - 1);

        Debug.Log("selectedIndex: " + selectedIndex);
        Debug.Log("ID opción 0: " + currentLine.optionsLink[0]);
        Debug.Log("ID opción 1: " + currentLine.optionsLink[1]);

        int conversationId = currentLine.optionsLink[selectedIndex];

        Debug.Log("Conversación seleccionada: " + conversationId);

        Dialogue conversation = GetConversationById(conversationId);

        actualConversation = conversation.Lines;

        OptionsText[0].GetComponent<TextMeshProUGUI>().text = "";
        OptionsText[1].GetComponent<TextMeshProUGUI>().text = "";

        Interact();
        */

        actualConversation = GetConversationById(GetDialogueLineById(actualIdLine - 1).optionsLink[selectedIndex]).Lines;

        OptionsText[0].GetComponent<TextMeshProUGUI>().text = "";
        OptionsText[1].GetComponent<TextMeshProUGUI>().text = "";

        Interact();
    }
}