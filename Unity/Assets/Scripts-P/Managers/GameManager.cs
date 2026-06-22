using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public PlayerData playerDataReference;
    public static GameManager instance;
    public bool isLoading;

    // Time Functionality:
    //public static double seconds;
    //public static int minutes;

    private void Awake()
    {
        // Initializing:
        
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

    /*public void GeneratePlayer(double xPos, double yPos)
    {
        
    }*/
}
