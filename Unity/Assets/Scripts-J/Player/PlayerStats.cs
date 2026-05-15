using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{

    [SerializeField] public int TOTAL_MAX_ENERGY = 250;
    [SerializeField] public int maxEnergy = 100;
    [SerializeField] public int mentalHealth = 100;
    public int energy = 0;

    public List<string> FriendsList;
    //Cambiar a <Persona> -!-

    //Energy consumption:
    public int talkToFriend = 1;
    public int talkToOther = 5;

    public Dictionary<string, int> SubjectsDictionary;

    void Start()
    {
        energy = maxEnergy;
        FriendsList = new List<string>();
        SubjectsDictionary = new Dictionary<string, int>();

        //Subjects
        SubjectsDictionary.Add("grammarClass", 10);
        SubjectsDictionary.Add("grammarHomework", 5);

        SubjectsDictionary.Add("englishClass", 10);
        SubjectsDictionary.Add("englishHomework", 5);

        SubjectsDictionary.Add("historyClass", 10);
        SubjectsDictionary.Add("historyHomework", 5);

        SubjectsDictionary.Add("geographyClass", 10);
        SubjectsDictionary.Add("geographyHomework", 5);

        SubjectsDictionary.Add("mathClass", 25);
        SubjectsDictionary.Add("mathHomework", 35);

        SubjectsDictionary.Add("biologyClass", 25);
        SubjectsDictionary.Add("biologyHomework", 15);

        SubjectsDictionary.Add("chemestryClass", 25);
        SubjectsDictionary.Add("chemestryHomework", 25);

        SubjectsDictionary.Add("gymSmallEffort", 5);
        SubjectsDictionary.Add("gymBigEffort", 50); // maxEnergy+1 -!-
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

        for (int i = 0; i < FriendsList.Count; i++)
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
        else
        {
            energy -= talkToOther;
        }
    }

    public void StudyOrClass(string name)
    {
        energy -= SubjectsDictionary[name];
    }
}
