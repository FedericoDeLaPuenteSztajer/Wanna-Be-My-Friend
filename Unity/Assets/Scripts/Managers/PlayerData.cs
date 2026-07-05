using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerData
{
    // Player personal data: 
    public string name;
    public string genre;
    public string hair;
    public string hairColor;
    public string skinColor;
    public string skill; //Doesn't works by now, only visual -!-

    // Energy:
    public int energy = 0; //When turn 0 or less goes home
    [SerializeField] public int maxEnergy = 100;

    // Mental Health:
    [SerializeField] public int mentalHealth = 100;

    // Friends:
    public Dictionary<string, int> friendsList; // Name/Friendship level (0-5)

    // Backpack:
    public List<string> backpack;

    public PlayerData()
    {
        friendsList = new Dictionary<string, int>();
        backpack = new List<string>();
    }

    public void GenerateIdentity(string name, string genre, string hair, string hairColor, string skinColor, string skill)
    {
        this.name = name;
        this.genre = genre;
        this.hair = hair;
        this.hairColor = hairColor;
        this.skinColor = skinColor;
        this.skill = skill;
    }
}
