using System.Collections;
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
    [SerializeField] private List<string> hairsList;
    [SerializeField] private List<string> skillsList;

    // Personal Data:
    public string playerName = "none";
    public string playerGenre = "none";
    public string playerSkill = "none";

    // Sprites:
    public int hairID = 1;
    public string hairColorHEX = "#000000";
    public string skinColorHEX = "#ffffff";
    public int shirtID = 0;
    public int pantsID = 0;
    public int shoesID = 0;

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
        hairsList = new List<string>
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
        skillsList = new List<string> {
            "Comun",
            "2.",
            "3.",
            "4.",
            "5."
        };

    }

    public void NewCharacter()
    {
        bool able = false;

        // Data Read (Hardcoded): -!-s

        // Personal data
        string playerName = "Anne";
        string playerGenre = "Femenino";
        string playerSkill = "Amable y Simpatico";

        // Sprites
        int hairID = 1;
        string hairColorHEX = "#806ee9";
        string skinColorHEX = "#ffd8b4";
        int shirtID = 0;
        int pantsID = 0;
        int shoesID = 0;

        // Validations:
        able = (name.Length <= MAX_NAME_LETTERS && name.Length >= MIN_NAME_LETTERS);

        if (!able)
        {
            Debug.Log("Name must be between 2 and 20 characters, try again"); // Make it an advice to player -!- 
            return;
        }

        // Action:
        gm.playerData.GenerateIdentity(playerName, playerGenre, playerSkill, hairID, hairColorHEX, skinColorHEX, shirtID, pantsID, shoesID);
        gm.spriteData.ChangeAspect(hairID, hairColorHEX, skinColorHEX, shirtID, pantsID, shoesID);

        Debug.Log("SpriteData: " + gm.playerData.PlayerName);
        Debug.Log("SpriteData: " + gm.spriteData.HairID);
        Debug.Log("Player indentity generated.");
    }
}
