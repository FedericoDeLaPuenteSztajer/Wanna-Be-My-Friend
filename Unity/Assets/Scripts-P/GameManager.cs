using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    
    //public bool isGameActive; -!-

    //public static double seconds;
    //public static int minutes;

    private void Awake()
    {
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
}
