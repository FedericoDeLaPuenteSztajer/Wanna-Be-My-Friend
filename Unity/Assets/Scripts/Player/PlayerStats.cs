using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{

    [SerializeField] public int maxEnergy = 100;
    [SerializeField] public int mentalHealth = 100;
    public int energy = 0;

    public List<string> FriendsList = new List<string>();
    //Cambiar a <Persona> -!-

    //Energy consumption:
    public int talkToFriend = 1;
    public int talkToOther = 5;

    void Start()
    {
        energy= maxEnergy;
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

        for (int i=0; i<FriendsList.Count; i++)
        {
            if (npcName == FriendsList[i])
            {
                isFriend = true;
            }
        }

        if (isFriend)
        {
            energy -= talkToFriend;
        }
        else { 
            energy -= talkToOther;
        }
    }
}
