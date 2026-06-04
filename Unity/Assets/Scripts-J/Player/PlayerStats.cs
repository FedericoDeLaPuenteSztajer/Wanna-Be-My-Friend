using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    //Energy:
    [SerializeField] public const int TOTAL_MAX_ENERGY = 250;
    [SerializeField] public const int TOTAL_MIN_ENERGY = 100;
    [SerializeField] public int maxEnergy = 100;
    public int energy = 0;

    //Mental Health
    [SerializeField] public int mentalHealth = 100;

    //Friends:
    public List<string> FriendsList; //Cambiar a <Persona> -!-

    //Energy consumption:
    public const int TALK_TO_FRIEND = 1;
    public const int TALK_TO_OTHER = 5;

    public Dictionary<string, int> SubjectsDictionary;
    public const string HEALTHY_SUBJECT = "gymBigEffort";

    public const int GAIN_FIRST_FRIEND= 50;
    public const int GAIN_ONE_FRIEND= 10;
    public const int LOSE_ONE_FRIEND= -20;
    public const int LOSE_LAST_FRIEND= -65;

    void Start()
    {
        energy = TOTAL_MAX_ENERGY; 
        maxEnergy = TOTAL_MAX_ENERGY;
        FriendsList = new List<string>();
        SubjectsDictionary = new Dictionary<string, int>();

        //Subjects
        SubjectsDictionary.Add("grammarClass", 10);
        SubjectsDictionary.Add("grammarHomework", 5);

        SubjectsDictionary.Add("englishClass", 10);
        SubjectsDictionary.Add("englishHomework", 5);

        SubjectsDictionary.Add("historyClass", 10);
        SubjectsDictionary.Add("historyHomework", 5);

        SubjectsDictionary.Add("geographyClass", 10);
        SubjectsDictionary.Add("geographyHomework", 5);

        SubjectsDictionary.Add("mathClass", 25);
        SubjectsDictionary.Add("mathHomework", 35);

        SubjectsDictionary.Add("biologyClass", 25);
        SubjectsDictionary.Add("biologyHomework", 15);

        SubjectsDictionary.Add("chemestryClass", 25);
        SubjectsDictionary.Add("chemestryHomework", 25);

        SubjectsDictionary.Add("gymSmallEffort", 5);
        SubjectsDictionary.Add("gymBigEffort", 50); // maxEnergy+1 -!-
    }

    void Update()
    {
            
    }

    public void GoToSleep()
    {
        energy = maxEnergy;
    }

    public void TalkWithNpc(string npcName)
    {
        bool isFriend = false;

        for (int i = 0; i < FriendsList.Count; i++)
        {
            if (npcName == FriendsList[i])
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
    }

    public void StudyOrClass(string name)
    {
        energy -= SubjectsDictionary[name];
        if(name== HEALTHY_SUBJECT)
        {
            maxEnergy++;
        }
    }

    public void GainFriend(string name)
    {        
        FriendsList.Add(name);
        if (FriendsList.Count == 1)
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
    }

    public void LoseFriend(string name)
    {
        FriendsList.Remove(name);
        if (FriendsList.Count == 0)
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
    }
}
