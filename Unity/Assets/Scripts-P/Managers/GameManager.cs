using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Script references:
    public static GameManager instance;
    public PlayerData pd;

    // Game state:
    public bool isLoading = true;

    //Obejct references:
    private GameObject playerReference;

    // Time Functionality:
    //public static double seconds;
    //public static int minutes;

    private void Awake()
    {
        // Initializing:
        pd = new PlayerData();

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
     
        if(!isLoading){
            seconds+ = Time.deltaTime;

            if (seconds => 60)
            {
                minutes++;
                seconds = 0;
            }
        }
        
    }
    */

    public void SetPlayer()
    {

        //

    }

    public void KillPlayer()
    {
        //
    }

    public void ChangeScene(double xPlayerPos, double yPlayerPos)
    {
        playerReference
    }
}
