using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerModifier : MonoBehaviour
{
    // Script references:
    public GameManager gm;
    public ScreenFade screenFade;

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
            { "gymBigEffort", 50 }
        };
    }

    public void GoToSleep()
    {
        ScreenFade screenFade = FindObjectOfType<ScreenFade>();

        if (screenFade != null)
        {
            screenFade.StartFade(1f, 2f, () =>
            {
                gm.playerData.PlayerEnergy = gm.playerData.PlayerMaxEnergy;
                gm.playerData.AdvanceDay();
            });
        }
        else
        {
            Debug.LogError("No se encontró una referencia a ScreenFade.");
        }
    }

    public void TalkWithNpc(string npcName)
    {
        bool isFriend = false;

        foreach (FriendData friendData in gm.playerData.PlayerFriendsList)
        {
            if (npcName == friendData.friendName)
            {
                isFriend = true;
            }
        }

        if (isFriend)
        {
            gm.playerData.PlayerEnergy -= TALK_TO_FRIEND;
        }
        else
        {
            gm.playerData.PlayerEnergy -= TALK_TO_OTHER;
        }
    }

    public void StudyOrClass(string name)
    {
        gm.playerData.PlayerEnergy -= subjectsDictionary[name];

        if (name == HEALTHY_SUBJECT)
        {
            gm.playerData.PlayerMaxEnergy++;
        }
    }

    public void GainFriend(string characterName)
    {
        if (gm.playerData.PlayerFriendsList.Count <= 0)
        {
            gm.playerData.PlayerMaxEnergy += GAIN_FIRST_FRIEND;
        }
        else
        {
            gm.playerData.PlayerMaxEnergy += GAIN_ONE_FRIEND;
        }

        gm.playerData.PlayerFriendsList.Add(new FriendData(characterName, 0));
    }

    public void LoseFriend(string friendName)
    {
        if (gm.playerData.PlayerFriendsList.Count == 1)
        {
            gm.playerData.PlayerMaxEnergy += LOSE_LAST_FRIEND;
        }
        else
        {
            gm.playerData.PlayerMaxEnergy += LOSE_ONE_FRIEND;
        }

        gm.playerData.PlayerFriendsList.Remove(
            gm.playerData.GetFriendData(friendName)
        );
    }

    public void GainItem(string item)
    {
        gm.playerData.PlayerBackpack.Add(item);
    }

    public void UseItem(string item)
    {
        gm.playerData.PlayerBackpack.Remove(item);
    }
}