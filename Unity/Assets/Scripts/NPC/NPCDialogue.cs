using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPCDialogue : MonoBehaviour
{
    // References
    public GameManager gm;
    [SerializeField] public PlayerData pd; 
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
    [SerializeField] private string NPCName= "object";
    private List<DialogueLine> actualConversation;
    private int actualConversationId= -1;
    private DialogueLine currentLine;
    private int lineIndex = 0; // next line to show in actualConversation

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
            actualConversationId= -1;
            return;
        }
        actualConversation = d.Lines;
        actualConversationId= 0;
    }

    public void Start()
    {
        gm = FindFirstObjectByType<GameManager>();

        boxImage = DialogueBox.GetComponent<Image>();
        dialogueTMP = DialogueText.GetComponent<TextMeshProUGUI>();
        foreach (var o in OptionsText)
            optionsTMP.Add(o.GetComponent<TextMeshProUGUI>());

        int npcIndex = NPCName != "object" ? pd.GetNPCConversationIndexByName(NPCName) : -1;
        if (npcIndex != -1)
        {
            actualConversationId = pd.ConversationsList[npcIndex].conversationId;
            Dialogue savedConversation = GetConversationById(actualConversationId);
            if (savedConversation != null)
            {
                actualConversation = savedConversation.Lines;
                return;
            }
        }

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

        if (NPCName != "object")
        {
            int npcIndex = pd.GetNPCConversationIndexByName(NPCName);
            if (npcIndex != -1)
            {
                pd.ConversationsList[npcIndex].conversationId = actualConversationId;
            }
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
        actualConversationId = targetId;
        ClearOptions();
        selecting = false;
        lineIndex = 0;

        ShowNextLine();
    }
}
