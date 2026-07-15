using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerModifier : MonoBehaviour
{
    // Script references:
    public GameManager gm;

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
        subjectsDictionary = new Dictionary<string, int>
        {
            { "grammarClass", 10 },
            { "grammarHomework", 5 },

            { "englishClass", 10 },
            { "englishHomework", 5 },

            { "historyClass", 10 },
            { "historyHomework", 5 },

            { "geographyClass", 10 },
            { "geographyHomework", 5 },

            { "mathClass", 25 },
            { "mathHomework", 35 },

            { "biologyClass", 25 },
            { "biologyHomework", 15 },

            { "chemestryClass", 25 },
            { "chemestryHomework", 25 },

            { "gymSmallEffort", 5 },
            { "gymBigEffort", 50 } // maxEnergy+1 -!-
        };
    }

    public void GoToSleep()
    {
        gm.pd.PlayerEnergy = gm.pd.PlayerMaxEnergy;
    }

    public void TalkWithNpc(string npcName)
    {
        bool isFriend = false;

        foreach (FriendData friendData in gm.pd.PlayerFriendsList)
        {
            if (npcName == friendData.friendName)
            {
                isFriend = true;
            }
        }

        if (isFriend)
        {
            gm.pd.PlayerEnergy -= TALK_TO_FRIEND;
        }
        else
        {
            gm.pd.PlayerEnergy -= TALK_TO_OTHER;
        }
    }

    public void StudyOrClass(string name)
    {
        gm.pd.PlayerEnergy -= subjectsDictionary[name];
        if (name == HEALTHY_SUBJECT)
        {
            gm.pd.PlayerMaxEnergy++;
        }

        if (gm.pd.PlayerMaxEnergy > TOTAL_MAX_ENERGY)
        {
            gm.pd.PlayerMaxEnergy = TOTAL_MAX_ENERGY;
        }
    }

    public void GainFriend(string characterName)
    {

        if (gm.pd.PlayerFriendsList.Count <= 0)
        {
            gm.pd.PlayerMaxEnergy += GAIN_FIRST_FRIEND;
        }
        else
        {
            gm.pd.PlayerMaxEnergy += GAIN_ONE_FRIEND;
        }

        if (gm.pd.PlayerMaxEnergy > TOTAL_MAX_ENERGY)
        {
            gm.pd.PlayerMaxEnergy = TOTAL_MAX_ENERGY;
        }

        gm.pd.PlayerFriendsList.Add(new FriendData(characterName, 0));
    }

    public void LoseFriend(string friendName)
    {
        if (gm.pd.PlayerFriendsList.Count == 1)
        {
            gm.pd.PlayerMaxEnergy += LOSE_LAST_FRIEND;
        }
        else
        {
            gm.pd.PlayerMaxEnergy += LOSE_ONE_FRIEND;
        }

        if (gm.pd.PlayerMaxEnergy < TOTAL_MIN_ENERGY)
        {
            gm.pd.PlayerMaxEnergy = TOTAL_MIN_ENERGY;
        }

        gm.pd.PlayerFriendsList.Remove(gm.pd.GetFriendData(friendName));
    }

    public void GainItem(string item)
    {
        gm.pd.PlayerBackpack.Add(item);
    }

    public void UseItem(string item)
    {
        gm.pd.PlayerBackpack.Remove(item);
    }
}