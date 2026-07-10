using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CharacterCreation : MonoBehaviour
{
    // Script references:
    public GameManager gm;

    // Object references:
    // First game scene -!-

    // Personal data constants:
    [SerializeField] private const int MAX_NAME_LETTERS = 20;
    private List<string> genresList;
    private List<string> hairsList; //Could also be a Dictionary<name, asset>
    private List<string> skillsList; //Only visual by now -!- 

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

    /*
    void Update()
    {
        
    }
    */

    public void NewCharacter(string scene/*, Dictionary<string, string> data*/) 
    {
        bool able = false;

        Debug.Log($"gm: {gm}");
        Debug.Log($"pd: {gm?.pd}");

        // Harcoded
        string name = "anne";
        string genreSelection = "Femenino"; //Female 
        string hairSelection = "Comun";
        string hairColorPick = "#FFFFFF";
        string skinColorPick = "#FFFFFF";
        string skillSelection = "Amable y Simpatico";

        if(name.Length <= MAX_NAME_LETTERS)
        { 
            able = true; 
        }

        if (able)
        {
            gm.pd.GenerateIdentity(name, genreSelection, hairSelection, hairColorPick, skinColorPick, skillSelection);
            // 
        }
        else
        {
            Debug.Log("Name too long, try again");
        }

    }
}
