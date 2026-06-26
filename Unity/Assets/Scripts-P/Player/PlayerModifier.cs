using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerModifier : MonoBehaviour
{
    // Script references:
    public GameManager gameManagerReference;

    // Energy:
    [SerializeField] private const int TOTAL_MAX_ENERGY = 250;
    [SerializeField] private const int TOTAL_MIN_ENERGY = 100;

    // Energy consumption:
    [SerializeField] private const int TALK_TO_FRIEND = 1;
    [SerializeField] private const int TALK_TO_OTHER = 5;

    private Dictionary<string, int> subjectsDictionary;
    [SerializeField] private const string HEALTHY_SUBJECT = "gymBigEffort";

    [SerializeField] private const int GAIN_FIRST_FRIEND = 50;
    [SerializeField] private const int GAIN_ONE_FRIEND = 10;
    [SerializeField] private const int LOSE_ONE_FRIEND = -20;
    [SerializeField] private const int LOSE_LAST_FRIEND = -65;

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

    
    void Update() // -!-
    {
        
        
        if (gameManagerReference.playerDataReference.energy>0) 
        {gameManagerReference.playerDataReference.energy -= 1; } // -!-

    }
    

    public void GoToSleep()
    {
        gameManagerReference.playerDataReference.energy = gameManagerReference.playerDataReference.maxEnergy;
    }

    public void TalkWithNpc(string npcName)
    {
        bool isFriend = false;

        foreach (var (name, friendshipLevel) in gameManagerReference.playerDataReference.friendsList)
        {
            if (npcName == name)
            {
                isFriend = true;
            }
        }

        if (isFriend)
        {
            gameManagerReference.playerDataReference.energy -= TALK_TO_FRIEND;
        }
        else
        {
            gameManagerReference.playerDataReference.energy -= TALK_TO_OTHER;
        }

        if (gameManagerReference.playerDataReference.energy < 0)
        {
            gameManagerReference.playerDataReference.energy = 0;
        }
    }

    public void StudyOrClass(string name)
    {
        gameManagerReference.playerDataReference.energy -= subjectsDictionary[name];
        if (name == HEALTHY_SUBJECT)
        {
            gameManagerReference.playerDataReference.maxEnergy++;
        }

        if (gameManagerReference.playerDataReference.energy < 0)
        {
            gameManagerReference.playerDataReference.energy = 0;
        }
    }

    public void GainFriend(string name)
    {

        if (gameManagerReference.playerDataReference.friendsList.Count <= 0)
        {
            gameManagerReference.playerDataReference.maxEnergy += GAIN_FIRST_FRIEND;
        }
        else
        {
            gameManagerReference.playerDataReference.maxEnergy += GAIN_ONE_FRIEND;
        }

        if (gameManagerReference.playerDataReference.maxEnergy > TOTAL_MAX_ENERGY)
        {
            gameManagerReference.playerDataReference.maxEnergy = TOTAL_MAX_ENERGY;
        }

        gameManagerReference.playerDataReference.friendsList.Add(name, 0);
    }

    public void LoseFriend(string name)
    {
        if (gameManagerReference.playerDataReference.friendsList.Count == 1)
        {
            gameManagerReference.playerDataReference.maxEnergy += LOSE_LAST_FRIEND;
        }
        else
        {
            gameManagerReference.playerDataReference.maxEnergy += LOSE_ONE_FRIEND;
        }

        if (gameManagerReference.playerDataReference.maxEnergy < TOTAL_MIN_ENERGY)
        {
            gameManagerReference.playerDataReference.maxEnergy = TOTAL_MIN_ENERGY;
        }

        gameManagerReference.playerDataReference.friendsList.Remove(name);
    }

    public void GainItem(string item)
    {
        gameManagerReference.playerDataReference.backpack.Add(item);
    }

    public void UseItem(string item)
    {
        gameManagerReference.playerDataReference.backpack.Remove(item);
    }
}