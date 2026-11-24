
using System.Collections.Generic;
using UnityEngine;

// Contains all the relevant data of Player (But not his design).

[CreateAssetMenu(fileName = "New PlayerData", menuName = "PlayerData")]
public class PlayerData : ScriptableObject
{
    private const int TOTAL_MAX_ENERGY = 250;
    private const int TOTAL_MIN_ENERGY = 100;

    [Header("Personal Data")]
    [SerializeField] private string playerName = "none";
    [SerializeField] private string playerGenre = "none";

    [Header("Energy")]
    [SerializeField] private int playerEnergy = 0;
    [SerializeField] private int playerMaxEnergy = 100;

    [Header("Mental Health")]
    [SerializeField] private int playerMentalHealth = 100;

    [Header("Time")]
    [SerializeField] private int playerCurrentDay = 1;

    [Header("Friends")]
    [SerializeField] private List<FriendData> playerFriendsList = new List<FriendData>();

    [SerializeField] private List<NPCConversation> conversationsList = new List<NPCConversation>();

    [Header("Backpack")]
    [SerializeField] private List<string> playerBackpack = new List<string>();

    public string PlayerName => playerName;
    public string PlayerGenre => playerGenre;

    public int PlayerMaxEnergy
    {
        get => playerMaxEnergy;
        set => playerMaxEnergy = Mathf.Clamp(
            value,
            TOTAL_MIN_ENERGY,
            TOTAL_MAX_ENERGY
        );
    }

    public int PlayerEnergy
    {
        get => playerEnergy;
        set => playerEnergy = Mathf.Clamp(value, 0, PlayerMaxEnergy);
    }

    public int PlayerMentalHealth
    {
        get => playerMentalHealth;
        set => playerMentalHealth = Mathf.Clamp(value, 0, 100);
    }

    public int PlayerCurrentDay => playerCurrentDay;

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

    public List<string> PlayerBackpack
    {
        get => playerBackpack;
        set => playerBackpack = value;
    }

    public void GenerateIdentity(Dictionary<string, string> personalDataList)
    {
        playerName = personalDataList["playerName"];
        playerGenre = personalDataList["playerGenre"];
    }

    public void AdvanceDay(int i)
    {
        playerCurrentDay += i;
    }

    public void ResetDay()
    {
        playerCurrentDay = 1;
    }

    public FriendData GetFriendData(string friendName)
    {
        for (int i = 0; i < playerFriendsList.Count; i++)
        {
            if (playerFriendsList[i].friendName == friendName)
                return playerFriendsList[i];
        }

        return null;
    }

    public int GetNPCConversationIndexByName(string name)
    {
        for (int i = 0; i < ConversationsList.Count; i++)
        {
            if (ConversationsList[i].name == name)
                return i;
        }

        return -1;
    }

    public void ResetConversationsList()
    {
        for (int i = 0; i < ConversationsList.Count; i++)
            ConversationsList[i].conversationId = 0;
    }
}

[System.Serializable]
public class FriendData
{
    public string friendName;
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
    public string name;
    public int conversationId;

    public NPCConversation(string name, int conversationId)
    {
        this.name = name;
        this.conversationId = conversationId;
    }
}
