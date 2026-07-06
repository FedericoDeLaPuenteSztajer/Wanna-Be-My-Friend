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

    // Obejct references:
    //[SerializeField] public GameObject playerPrefab;
    [SerializeField] public GameObject Player;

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
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        // GameManager Instance:
        DontDestroyOnLoad(gameObject);

        // Player Instance:
        //Player = Instantiate(playerPrefab, new Vector3(1, 1, 0), Quaternion.identity);
        DesactivatePlayer();
        DontDestroyOnLoad(Player);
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

    public void ActivatePlayer()
    {
        Player.SetActive(true);
        Debug.Log("Activated " + Player);
    }

    public void DesactivatePlayer()
    {
        if (Player) {
            Player.SetActive(false);
            Debug.Log("Desactivated: " + Player);
        } else
        {
            Debug.Log("Desactivated " + Player);
        }
    }

    public void ChangeScene(double xPlayerPos, double yPlayerPos, string scene)
    {
        isLoading = true;
        DesactivatePlayer();
        //
        SceneManager.LoadScene(scene);
        //
        ActivatePlayer();
        isLoading = false;

        Debug.Log("Scene " + scene + " loaded");
    }
}
