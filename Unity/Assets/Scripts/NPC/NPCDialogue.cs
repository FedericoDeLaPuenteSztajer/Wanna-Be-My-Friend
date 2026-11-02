using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPCDialogue : MonoBehaviour
{
    // References
    public GameManager gm;
    [SerializeField] private GameObject DialogueBox;
    [SerializeField] private GameObject DialogueText;
    [SerializeField] private List<GameObject> OptionsText;

    // Particular classes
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
        public List<int> optionsLink = new List<int>(); // id of future conversation
    }

    // Data
    [SerializeField] private List<Dialogue> ConversationsList;
    private List<DialogueLine> actualConversation;
    private DialogueLine currentLine;
    private int lineIndex = 0; // next line to show in actualConversation
    private string NPCName= "object";

    // Selection
    public bool selecting = false;
    private int selectedIndex = 0; // index of the option currently selected
    private const float InputDelay = 0.5f;
    private float inputTimer = 0f;

    // Cached components
    private Image boxImage;
    private TextMeshProUGUI dialogueTMP;
    private readonly List<TextMeshProUGUI> optionsTMP = new List<TextMeshProUGUI>(); // search for "readonly" -!-

    private Dialogue GetConversationById(int id)
    {
        return ConversationsList.Find(c => c.id == id);
    }

    private void ResetToDefaultConversation()
    {
        Dialogue d = GetConversationById(0);
        if (d == null)
        {
            Debug.LogError("NPCDialogue: no existe la conversación con id 0.");
            actualConversation = new List<DialogueLine>();
            return;
        }
        actualConversation = d.Lines;
    }

    public void Start()
    {
        gm = FindFirstObjectByType<GameManager>();

        boxImage = DialogueBox.GetComponent<Image>();
        dialogueTMP = DialogueText.GetComponent<TextMeshProUGUI>();
        foreach (var o in OptionsText)
            optionsTMP.Add(o.GetComponent<TextMeshProUGUI>());

        ResetToDefaultConversation();
    }

    public void Update()
    {
        inputTimer += Time.deltaTime;

        if (!selecting) return;

        if (inputTimer < InputDelay) return;

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            SelectOption(0);
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            SelectOption(1);
        }
        else if (Input.GetKeyDown(KeyCode.Z))
        {
            ConfirmSelection();
        }
    }

    public void Interact()
    {
        if (selecting || inputTimer < InputDelay) return;

        gm.isTalking = true;
        lineIndex = 0;
        boxImage.enabled = true;

        ShowNextLine();
    }

    public void NextLine()
    {
        if (selecting || inputTimer < InputDelay) return;
        ShowNextLine();
    }

    private void ShowNextLine()
    {
        inputTimer = 0f; // cooldown for next input

        if (lineIndex >= actualConversation.Count)
        {
            EndDialogue();
            return;
        }

        currentLine = actualConversation[lineIndex];
        dialogueTMP.text = currentLine.line;
        lineIndex++;

        if (currentLine.hasOptions)
        {
            selecting = true;
            selectedIndex = 0;
            RefreshOptions();
        }
    }

    private void EndDialogue()
    {
        boxImage.enabled = false;
        dialogueTMP.text = "";
        ClearOptions();

        selecting = false;
        lineIndex = 0;
        currentLine = null;
        gm.isTalking = false;

        if(NPCName==object){
            gm.playerManager.ConversationsList.ConversationData(NPCName)
        }
    }

    // Options
    private void SelectOption(int i)
    {
        if (i >= currentLine.optionsText.Count) return;
        selectedIndex = i;
        RefreshOptions();
    }

    private void RefreshOptions()
    {
        for (int u = 0; u < optionsTMP.Count; u++)
        {
            if (u < currentLine.optionsText.Count)
            {
                string prefix = (u == selectedIndex) ? "> " : "";
                optionsTMP[u].text = prefix + currentLine.optionsText[u];
            }
            else
            {
                optionsTMP[u].text = "";
            }
        }
    }

    private void ClearOptions()
    {
        foreach (var t in optionsTMP) t.text = "";
    }

    private void ConfirmSelection()
    {
        int targetId = currentLine.optionsLink[selectedIndex];
        var next = GetConversationById(targetId);

        if (next == null)
        {
            Debug.LogError($"NPCDialogue: la conversación {targetId} no existe.");
            return;
        }

        actualConversation = next.Lines;
        ClearOptions();
        selecting = false;
        lineIndex = 0;

        ShowNextLine();
    }
}

/*using System.Collections.Generic;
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
        actualConversation = GetConversationById(GetDialogueLineById(actualIdLine - 1).optionsLink[selectedIndex]).Lines;

        OptionsText[0].GetComponent<TextMeshProUGUI>().text = "";
        OptionsText[1].GetComponent<TextMeshProUGUI>().text = "";

        Interact();
    }
}
*/