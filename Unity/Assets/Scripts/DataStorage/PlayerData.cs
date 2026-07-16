using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New PlayerData", menuName = "PlayerData")]
public class PlayerData : ScriptableObject
{
    // Constraints:
    [SerializeField] private const int TOTAL_MAX_ENERGY = 250;
    [SerializeField] private const int TOTAL_MIN_ENERGY = 100;

    // Sprites:
    [SerializeField] public SpriteData spriteData;

    // Personal Data: 
    [SerializeField] private string playerName = "none";
    [SerializeField] private string playerGenre = "none";
    [SerializeField] private string playerSkill = "none"; //Doesn't works by now, only visual -!-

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

    public void GenerateIdentity(string playerName, string playerGenre, string playerSkill, int hairID, string hairColorHEX, string skinColorHEX, int shirtID, int pantsID, int shoesID)
    {
        this.playerName = playerName;
        this.playerGenre = playerGenre;
        this.playerSkill = playerSkill;

        /*
                spriteData.HairID = hairID;
                spriteData.HairColorHEX = hairColorHEX;
                spriteData.SkinColorHEX = skinColorHEX;
                spriteData.ShirtID = shirtID;
                spriteData.PantsID = pantsID;
                spriteData.ShoesID = shoesID;
                */
    }

    public FriendData GetFriendData(string friendName)
    {
        FriendData friendData = null;

        for (int i = 0; i < playerFriendsList.Count; i++)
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
