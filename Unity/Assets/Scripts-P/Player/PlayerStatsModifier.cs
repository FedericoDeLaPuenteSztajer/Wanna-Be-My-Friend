using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStatsModifier : MonoBehaviour
{
    //private bool TEMPORAL_STOP= false; //-!-
    public GameManager gameManagerReference;

    // Energy:
    [SerializeField] private const int TOTAL_MAX_ENERGY = 250;
    [SerializeField] private const int TOTAL_MIN_ENERGY = 100;

    // Energy consumption:
    private const int TALK_TO_FRIEND = 1;
    private const int TALK_TO_OTHER = 5;

    private Dictionary<string, int> subjectsDictionary;
    private const string HEALTHY_SUBJECT = "gymBigEffort";  

    private const int GAIN_FIRST_FRIEND = 50;
    private const int GAIN_ONE_FRIEND = 10;
    private const int LOSE_ONE_FRIEND = -20;
    private const int LOSE_LAST_FRIEND = -65;

    void Start()
    {
        // Initializing:
        subjectsDictionary = new Dictionary<string, int>();

        // Subjects:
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

    }

    
    void Update()
    {
        //-!-
        
        if (/*!TEMPORAL_STOP &&*/ gameManagerReference.energy>0) 
        {gameManagerReference.energy -= 1; } //-!-

    }
    

    public void GoToSleep()
    {
        gameManagerReference.energy = gameManagerReference.maxEnergy;

        
        //TEMPORAL_STOP = true; //-!-

    }

    public void TalkWithNpc(string npcName)
    {
        bool isFriend = false;

        foreach (var (name, friendshipLevel) in gameManagerReference.friendsList)
        {
            if (npcName == name)
            {
                isFriend = true;
            }
        }

        if (isFriend)
        {
            gameManagerReference.energy -= TALK_TO_FRIEND;
        }
        else
        {
            gameManagerReference.energy -= TALK_TO_OTHER;
        }

        if (gameManagerReference.energy < 0)
        {
            gameManagerReference.energy = 0;
        }
    }

    public void StudyOrClass(string name)
    {
        gameManagerReference.energy -= subjectsDictionary[name];
        if (name == HEALTHY_SUBJECT)
        {
            gameManagerReference.maxEnergy++;
        }

        if (gameManagerReference.energy < 0)
        {
            gameManagerReference.energy = 0;
        }
    }

    public void GainFriend(string name)
    {

        if (gameManagerReference.friendsList.Count <= 0)
        {
            gameManagerReference.maxEnergy += GAIN_FIRST_FRIEND;
        }
        else
        {
            gameManagerReference.maxEnergy += GAIN_ONE_FRIEND;
        }

        if (gameManagerReference.maxEnergy > TOTAL_MAX_ENERGY)
        {
            gameManagerReference.maxEnergy = TOTAL_MAX_ENERGY;
        }

        gameManagerReference.friendsList.Add(name, 0);
    }

    public void LoseFriend(string name)
    {
        if (gameManagerReference.friendsList.Count == 1)
        {
            gameManagerReference.maxEnergy += LOSE_LAST_FRIEND;
        }
        else
        {
            gameManagerReference.maxEnergy += LOSE_ONE_FRIEND;
        }

        if (gameManagerReference.maxEnergy < TOTAL_MIN_ENERGY)
        {
            gameManagerReference.maxEnergy = TOTAL_MIN_ENERGY;
        }

        gameManagerReference.friendsList.Remove(name);
    }

    public void GainItem(string item)
    {
        gameManagerReference.backpack.Add(item);
    }

    public void UseItem(string item)
    {
        gameManagerReference.backpack.Remove(item);
    }
}