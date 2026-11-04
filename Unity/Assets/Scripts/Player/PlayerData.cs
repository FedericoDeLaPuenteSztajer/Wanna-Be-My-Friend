using System.Collections.Generic;
using UnityEngine;

// Contains all the relevant data of Player (But not his design).

[CreateAssetMenu(fileName = "New PlayerData", menuName = "PlayerData")]
public class PlayerData : ScriptableObject
{
    // Constraints:
    [SerializeField]
    private const int TOTAL_MAX_ENERGY = 250;

    [SerializeField]
    private const int TOTAL_MIN_ENERGY = 100;

    // Personal Data:
    [SerializeField]
    private string playerName = "none";

    [SerializeField]
    private string playerGenre = "none";

    [SerializeField]
    private string playerSkill = "none"; //Doesn't works by now, only visual -!- 

    // Energy:
    [SerializeField]
    private int playerEnergy = 0; //When turn 0 or less goes home

    [SerializeField]
    private int playerMaxEnergy = 100;

    // Mental Health:
    [SerializeField]
    private int playerMentalHealth = 100;

    // Time:
    [SerializeField]
    private int playerCurrentDay = 1;

    // Friends:
    [SerializeField]
    private List<FriendData> playerFriendsList = new List<FriendData>(); // Name/Friendship level (0-5)
    
    [SerializeField]
    private List<NPCConversation> conversationsList = new List<NPCConversation>(); // Name/Actual conversation id 

    // Backpack:
    [SerializeField]
    private List<string> playerBackpack = new List<string>();

    // Personal Data
    public string PlayerName
    {
        get => playerName;
        //set => playerName = value;
    }

    public string PlayerGenre
    {
        get => playerGenre;
        //set => playerGenre = value;
    }

    public string PlayerSkill
    {
        get => playerSkill;
        //set => playerSkill = value;
    }

    // Energy
    public int PlayerMaxEnergy
    {
        get => playerMaxEnergy;
        set => playerMaxEnergy = Mathf.Max(TOTAL_MIN_ENERGY, TOTAL_MAX_ENERGY); // Makes sure never turns more or less than the range
    }
    public int PlayerEnergy
    {
        get => playerEnergy;
        set => playerEnergy = Mathf.Clamp(value, 0, PlayerMaxEnergy); // Makes sure energy not subpasses maxEnergy
    }

    // Mental Health
    public int PlayerMentalHealth
    {
        get => playerMentalHealth;
        set => playerMentalHealth = Mathf.Clamp(value, 0, 100); // Makes sure energy not subpasses the maximun
    }

    // Time
    public int PlayerCurrentDay
    {
        get => playerCurrentDay;
    }

    // Friends
    public List<FriendData> PlayerFriendsList
    {
        get => playerFriendsList;
        set => playerFriendsList = value;
    }

    public List<NPCConversation> ConversationsList
    {
        get => conversationsList;
        set => conversationsList = value;
    }

    // Backpack
    public List<string> PlayerBackpack
    {
        get => playerBackpack;
        set => playerBackpack = value;
    }

    // Methods

    public void GenerateIdentity(Dictionary<string, string> personalDataList)
    {
        playerName = personalDataList["playerName"];
        playerGenre = personalDataList["playerGenre"];
        playerSkill = personalDataList["playerSkill"];
    }

    public void AdvanceDay(int i)
    {
        playerCurrentDay+= i;
    }

    public void ResetDay()
    {
        playerCurrentDay = 1;
    }

    public FriendData GetFriendData(string friendName)
    {
        FriendData friendData = null;

        for (int i = 0; i < playerFriendsList.Count; i++)
        {
            if(playerFriendsList[i].friendName == friendName){
                friendData= playerFriendsList[i];
            }
        }

        return friendData;
    }

    public int GetNPCConversationIndexByName(string name)
    {
        for (int i = 0; i < ConversationsList.Count; i++)
        {
            if (ConversationsList[i].name == name)
            {
                return i;
            }
        }

        return -1;
    }

    public void ResetConversationsList()
    {
        for (int i = 0; i < ConversationsList.Count; i++)
        {
            ConversationsList[i].conversationId = 0;
        }
    }
}

[System.Serializable]
public class FriendData
{
    [SerializeField]
    public string friendName;

    [SerializeField]
    public int friendshipLevel;

    public FriendData(string friendName, int friendshipLevel)
    {
        this.friendName = friendName;
        this.friendshipLevel = friendshipLevel;
    }
}

[System.Serializable]
public class NPCConversation
{
    [SerializeField]
    public string name;

    [SerializeField]
    public int conversationId;

    public NPCConversation(string name, int conversationId)
    {
        this.name = name;
        this.conversationId = conversationId;
    }
}
