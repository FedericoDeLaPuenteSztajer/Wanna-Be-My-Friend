using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName= "New PlayerData", menuName="PlayerData")]
public class PlayerData : ScriptableObject  
{
    // Personal Data: 
    [SerializeField] private string playerName;
    [SerializeField] private string playerGenre;
    [SerializeField] private string playerHair;
    [SerializeField] private string playerHairColor;
    [SerializeField] string playerSkinColor; 
    [SerializeField] private string playerSkill; //Doesn't works by now, only visual -!-

    // Energy:
    [SerializeField] private int playerEnergy = 0; //When turn 0 or less goes home
    [SerializeField] private int playerMaxEnergy = 100;

    // Mental Health:
    [SerializeField] private int playerMentalHealth = 100;

    // Friends:
    [SerializeField]
    private List<FriendData> playerFriendsList = new List<FriendData>(); // Name/Friendship level (0-5)

    // Backpack:
    [SerializeField]
    private List<string> playerBackpack = new List<string>();

    // Personal Data
    /*public string PlayerName
    {
        get => playerName;
        set => playerName = value;
    }

    public string PlayerGenre
    {
        get => playerGenre;
        set => playerGenre = value;
    }

    public string PlayerHair
    {
        get => playerHair;
        set => playerHair = value;
    }

    public string PlayerHairColor
    {
        get => playerHairColor;
        set => playerHairColor = value;
    }

    public string PlayerSkinColor
    {
        get => playerSkinColor;
        set => playerSkinColor = value;
    }

    public string PlayerSkill
    {
        get => playerSkill;
        set => playerSkill = value;
    }
    */

    // Energy
    public int PlayerMaxEnergy
    {
        get => playerMaxEnergy;
        set => playerMaxEnergy = Mathf.Max(0, value);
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
        set => playerMentalHealth = Mathf.Clamp(value, 0, 100);
    }

    // Friends
    public List<FriendData> PlayerFriendsList
    {
        get => playerFriendsList;
        set => playerFriendsList = value;
    }

    // Backpack
    public List<string> PlayerBackpack
    {
        get => playerBackpack;
        set => playerBackpack = value;
    }

    public void GenerateIdentity(string playerName, string playerGenre, string playerHair, string playerHairColor, string playerSkinColor, string playerSkill)
    {
        this.playerName = playerName;
        this.playerGenre = playerGenre;
        this.playerHair = playerHair;
        this.playerHairColor = playerHairColor;
        this.playerSkinColor = playerSkinColor;
        this.playerSkill = playerSkill;
    }

    public FriendData GetFriendData(string friendName)
    {
        FriendData friendData = null;

        for (int i=0; i< playerFriendsList.Count; i++)
        {
            friendData = (playerFriendsList[i].friendName == friendName ? playerFriendsList[i] : null); 
        }

        return friendData;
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
