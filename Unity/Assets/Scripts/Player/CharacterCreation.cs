using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CharacterCreation : MonoBehaviour
{
    // Script references:
    public GameManager gm;

    // Constants:
    [SerializeField] private const int MAX_NAME_LETTERS = 20;
    [SerializeField] private const int MIN_NAME_LETTERS = 2;
    [SerializeField] private List<string> genresList;
    [SerializeField] private List<string> skillsList;

    // Personal Data:
    public Dictionary<string, string> personalDataList;

    // Sprites:
    public Dictionary<string, int> spritesIDList;
    public Dictionary<string, string> spritesColorList;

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
            ["hairID"] = 0,
            ["shirtID"] = 0,
            ["pantsID"] = 0,
            ["shoesID"] = 0
        };
        spritesColorList = new Dictionary<string, string>
        {
            ["hairColorHEX"] = "#000000",
            ["skinColorHEX"] = "#ffffff",
        };
    }

    public void NewCharacter()
    {
        bool able = false;

        // Validations:
        able = (name.Length <= MAX_NAME_LETTERS && name.Length >= MIN_NAME_LETTERS);

        if (!able)
        {
            Debug.Log("Name must be between 2 and 20 characters, try again"); // Make it an advice to player -!- 
            return;
        }

        // Action:
        gm.playerData.GenerateIdentity(personalDataList);
        gm.spriteData.ChangeAspect(spritesIDList, spritesColorList);

        Debug.Log("SpriteData: " + gm.playerData.PlayerName);
        Debug.Log("SpriteData: " + gm.spriteData.HairID);
        Debug.Log("Player indentity generated.");
    }
}
