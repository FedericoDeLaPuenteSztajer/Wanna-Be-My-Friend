using System.Collections;
using System.Collections.Generic;
//using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Script references:
    public static GameManager instance;
    public PlayerData pd;

    //Obejct references:
    [SerializeField] public GameObject playerPrefab;
    public GameObject Player = null;

    // Game State:
    public bool isLoading = true;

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
        Player = Instantiate(playerPrefab, new Vector3(0, 0, 0), Quaternion.identity);
        DontDestroyOnLoad(Player);

        // Add visuals and data -!-

        Debug.Log("New " + Player + " from " + playerPrefab);
    }

    public void KillPlayer()
    {
        Debug.Log("Killed: " + Player);
    }

    public void ChangeScene(double xPlayerPos, double yPlayerPos, string scene)
    {
        isLoading = true;

        SceneManager.LoadScene(scene);

        isLoading = false;

        Debug.Log("Scene " + scene + " loaded");
    }
}
