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

    void Start()
    {
        // Initializing:
        genresList = new List<string>();
        hairsList = new List<string>();
        skillsList = new List<string>();

        // Skills:
        skillsList.Add("Amable y Simpatico");
        skillsList.Add("Sinceridad Bruta");
        skillsList.Add("Mediador Neutro");
        skillsList.Add("Amigo Empatico");
        skillsList.Add("Cuerpo Atletico");
        skillsList.Add("Cerebro Matematico");
        skillsList.Add("Fanatico Total");
        skillsList.Add("Joven Energico");
        skillsList.Add("Mente Optimista");
        skillsList.Add("Corazon Aventurero");
        skillsList.Add("Favorito del Profesor");
        skillsList.Add("Aspecto Llamativo");
        skillsList.Add("Mano Amiga");

        // Genres:
        genresList.Add("Masculino");
        genresList.Add("Femenino");
        genresList.Add("Other");

        // Hairs:
        hairsList.Add("-1");
        hairsList.Add("-1");
        hairsList.Add("-3");
        hairsList.Add("-4");
        hairsList.Add("-5");

    }

    /*
    void Update()
    {
        
    }
    */

    public void OnFinish(string GameplaySimulation)  
    {
        bool able = false;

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
            gm.DesactivatePlayer();
            gm.pd.GenerateIdentity(name, genreSelection, hairSelection, hairColorPick, skinColorPick, skillSelection);
            gm.ActivatePlayer();
            gm.ChangeScene(-5.85, -0.1, GameplaySimulation); // Harcoded position
        }

    }
}
