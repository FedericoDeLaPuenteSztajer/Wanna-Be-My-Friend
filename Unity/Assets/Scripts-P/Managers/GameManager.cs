using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    //public bool isGameActive; -!-

    // Time Functionality:
    //public static double seconds;
    //public static int minutes;

    // Player personal data: 
    public string name { get; private set; }
    public string genre { get; private set; }
    public string hair { get; private set; }
    public string skill { get; private set; } //Doesn't works by now, only visual -!-

    // Energy:
    public int energy = 0; //When turn 0 or less goes home
    [SerializeField] public int maxEnergy = 100;


    // Mental Health:
    [SerializeField] public int mentalHealth = 100;

    // Friends:
    public Dictionary<string, int> friendsList; // Name/Friendship level (0-5)

    // Backpack:
    public List<string> backpack;

    private void Awake()
    {
        // Initializing:
        energy = maxEnergy;
        friendsList = new Dictionary<string, int>();
        //seconds = 0;
        //minutes = 0;

        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    /*
    void Update()
    {
        
        seconds+ = Time.deltaTime;

        if (seconds => 60)
        {
            minutes++;
            seconds = 0;
        }
        
    }
    */

    public void GeneratePlayer(double xPos, double yPos)
    {
        
    }
}
