using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    private bool TEMPORAL_STOP= false;

    //Energy:
    [SerializeField] private const int TOTAL_MAX_ENERGY = 250;
    [SerializeField] private const int TOTAL_MIN_ENERGY = 100;
    [SerializeField] private int maxEnergy = 100;
    public int energy = 0; //When turn 0 or less goes home

    //Mental Health:
    [SerializeField] public int mentalHealth = 100;

    //Friends:
    public Dictionary<string, int> friendsList; // Name/Friendship level (0-5) 

    //Energy consumption:
    private const int TALK_TO_FRIEND = 1;
    private const int TALK_TO_OTHER = 5;

    private Dictionary<string, int> subjectsDictionary;
    private const string HEALTHY_SUBJECT = "gymBigEffort";  

    private const int GAIN_FIRST_FRIEND = 50;
    private const int GAIN_ONE_FRIEND = 10;
    private const int LOSE_ONE_FRIEND = -20;
    private const int LOSE_LAST_FRIEND = -65;

    //Backpack:
    public List<string> backpack;

    //Player skills:
    private List<string> skillsList; //Doesn't works by now, only visual -!-
    public string skill;

    void Start()
    {
        //Initializing:
        energy = maxEnergy;
        friendsList = new Dictionary<string, int>();
        subjectsDictionary = new Dictionary<string, int>();
        skillsList = new List<string>();

        //Subjects:
        subjectsDictionary.Add("grammarClass", 10);
        subjectsDictionary.Add("grammarHomework", 5);

        subjectsDictionary.Add("englishClass", 10);
        subjectsDictionary.Add("englishHomework", 5);

        subjectsDictionary.Add("historyClass", 10);
        subjectsDictionary.Add("historyHomework", 5);

        subjectsDictionary.Add("geographyClass", 10);
        subjectsDictionary.Add("geographyHomework", 5);

        subjectsDictionary.Add("mathClass", 25);
        subjectsDictionary.Add("mathHomework", 35);

        subjectsDictionary.Add("biologyClass", 25);
        subjectsDictionary.Add("biologyHomework", 15);

        subjectsDictionary.Add("chemestryClass", 25);
        subjectsDictionary.Add("chemestryHomework", 25);

        subjectsDictionary.Add("gymSmallEffort", 5);
        subjectsDictionary.Add("gymBigEffort", 50); // maxEnergy+1 -!-

        //Skills:
        skillsList.Add("Amable y Simp�tico");
        skillsList.Add("Sinceridad Bruta");
        skillsList.Add("Mediador Neutro");
        skillsList.Add("Amigo Emp�tico");
        skillsList.Add("Cuerpo Atl�tico");
        skillsList.Add("Cerebro Matem�tico");
        skillsList.Add("Fan�tico Total");
        skillsList.Add("J�ven En�rgico");
        skillsList.Add("Mente Optimista");
        skillsList.Add("Coraz�n Aventurero");
        skillsList.Add("Favorito del Profesor");
        skillsList.Add("Aspecto Llamativo");
        skillsList.Add("Mano Amiga");

    }

    void Update()
    {
        //-!-
        /*
        if (!TEMPORAL_STOP) 
        {energy -= 1;}
        */
    }

    public void GoToSleep()
    {
        energy = maxEnergy;
        //-!-
        /*
        TEMPORAL_STOP = true;
        */
    }

    public void TalkWithNpc(string npcName)
    {
        bool isFriend = false;

        foreach (var (name, friendshipLevel) in friendsList)
        {
            if (npcName == name)
            {
                isFriend = true;
            }
        }

        if (isFriend)
        {
            energy -= TALK_TO_FRIEND;
        }
        else
        {
            energy -= TALK_TO_OTHER;
        }

        if (energy < 0)
        {
            energy = 0;
        }
    }

    public void StudyOrClass(string name)
    {
        energy -= subjectsDictionary[name];
        if (name == HEALTHY_SUBJECT)
        {
            maxEnergy++;
        }

        if (energy < 0)
        {
            energy = 0;
        }
    }

    public void GainFriend(string name)
    {

        if (friendsList.Count <= 0)
        {
            maxEnergy += GAIN_FIRST_FRIEND;
        }
        else
        {
            maxEnergy += GAIN_ONE_FRIEND;
        }

        if (maxEnergy > TOTAL_MAX_ENERGY)
        {
            maxEnergy = TOTAL_MAX_ENERGY;
        }

        friendsList.Add(name, 0);
    }

    public void LoseFriend(string name)
    {
        if (friendsList.Count == 1)
        {
            maxEnergy += LOSE_LAST_FRIEND;
        }
        else
        {
            maxEnergy += LOSE_ONE_FRIEND;
        }

        if (maxEnergy < TOTAL_MIN_ENERGY)
        {
            maxEnergy = TOTAL_MIN_ENERGY;
        }

        friendsList.Remove(name);
    }

    public void GainItem(string item)
    {
        backpack.Add(item);
    }

    public void UseItem(string item)
    {


        backpack.Remove(item);
    }
}