using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

// Contains the data for creating a new main character and then creates it

public class CharacterCreation : MonoBehaviour
{
    // Script references:
    public GameManager gm;
    [SerializeField] private TMP_InputField nameInput;

    // Constants:
    [SerializeField] private const int MAX_NAME_LETTERS = 20;
    [SerializeField] private const int MIN_NAME_LETTERS = 2;
    [SerializeField] private List<string> genresList;
    [SerializeField] private List<string> skillsList;

    // Personal Data:
    public Dictionary<string, string> personalDataList;

    // Sprites:
    public Dictionary<string, int> spritesIDList;
    public Dictionary<string, Color> spritesColorList;

    public void Start()
    {
        // Initializing:
        gm = FindObjectOfType<GameManager>();

        genresList = new List<string>
        {
            "Masculino",
            "Femenino",
            "Other"
        };
        skillsList = new List<string>
        {
            "Amable y Simpatico",
            "Sinceridad Bruta",
            "Mediador Neutro",
            "Amigo Empatico",
            "Cuerpo Atletico",
            "Cerebro Matematico",
            "Fanatico Total",
            "Joven Energico",
            "Mente Optimista",
            "Corazon Aventurero",
            "Favorito del Profesor",
            "Aspecto Llamativo",
            "Mano Amiga"
        };
        personalDataList = new Dictionary<string, string>
        {
            ["playerName"] = "none",
            ["playerGenre"] = "none",
            ["playerSkill"] = "none"
        };
        spritesIDList = new Dictionary<string, int>
        {
            ["hairID"] = 1,
            ["shirtID"] = 0,
            ["pantsID"] = 0,
            ["shoesID"] = 0
        };
        spritesColorList = new Dictionary<string, Color>
        {
            ["hairColorRGBA"] = new Color(0.0f, 0.0f, 0.0f),
            ["skinColorRGBA"] = new Color(1.0f, 1.0f, 1.0f)
        };
    }

    public void NewCharacter()
    {
        string playerName = nameInput.text;

        bool able = playerName.Length >= MIN_NAME_LETTERS &&
                    playerName.Length <= MAX_NAME_LETTERS;

        if (!able)
        {
            Debug.Log("Name must be between 2 and 20 characters, try again");
            return;
        }

        personalDataList["playerName"] = playerName;

        gm.playerData.GenerateIdentity(personalDataList);
        gm.spriteData.ChangeAspect(spritesIDList, spritesColorList);

        Debug.Log("Player identity generated.");
    }
}
