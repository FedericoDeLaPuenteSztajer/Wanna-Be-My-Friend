using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterCreation : MonoBehaviour
{
    private int MAX_NAME_LETTERS = 20;
    private List<string> genresList;
    private List<string> hairsList;
    private List<string> skillList; //Doesn't works by now, only visual -!- 

    void Start()
    {
        //Initializing:
        skillsList = new List<string>();
        skillsList = new List<string>();
        skillsList = new List<string>();

        //Skills:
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
    }

    void Update()
    {
        
    }

    public void OnFinish()
    {
        //Harcoded
        string name = "aaa";
        string genreSelection = "aaa";
        string hairSelection = "aaa";
        string skillSelection = "aaa";



    }
}
