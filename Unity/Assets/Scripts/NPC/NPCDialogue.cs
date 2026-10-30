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
    public int actualIdLine = -1;

    private bool selecting = false;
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

        ConversationsList= new List<Dialogue>();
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
            DialogueText.GetComponent<TextMeshProUGUI>().text = GetDialogueLineById(actualIdLine).line;
            actualIdLine++;
        }
        else
        {
            //
            DialogueBox.GetComponent<Image>().enabled = false;
            DialogueText.GetComponent<TextMeshProUGUI>().text = "";
            //
            actualIdLine = -1;
            gm.isTalking = false;
        }
    }

    private void SelectingOption(int i)
    {
        if (selectedIndex != i)
        {
            for (int u = 0; u < OptionsText.Count; u++)
            {
                if (u == i)
                {
                    OptionsText[u].GetComponent<TextMeshProUGUI>().text = "> " + OptionsText[u].GetComponent<TextMeshProUGUI>().text;
                }
                else
                {
                    OptionsText[u].GetComponent<TextMeshProUGUI>().text = (OptionsText[u].GetComponent<TextMeshProUGUI>().text).Substring(2, (OptionsText[u].GetComponent<TextMeshProUGUI>().text).Length - 1);
                }
            }
            selectedIndex = i;
        }
    }

    private void ConfirmSelection()
    {
        Debug.Log("Lol");
    }
}