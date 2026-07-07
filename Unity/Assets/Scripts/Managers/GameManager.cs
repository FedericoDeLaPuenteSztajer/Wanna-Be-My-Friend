using System.Collections;
using System.Collections.Generic;
//using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Script references:
    public static GameManager instance;
    [SerializeField] public PlayerData pd;
    [SerializeField] public PlayerManager pm;

    // Obejct references:
    [SerializeField] public GameObject Player;

    // Game State:
    public bool isLoading = true;

    // Time Functionality:
    //public static double seconds;
    //public static int minutes;

    private void Awake()
    {
        // Initializing:

        //seconds = 0;
        //minutes = 0;

        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        Debug.Log("3. " + Player);
        //DesactivatePlayer();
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
        //Player.SetActive(true);
        Player.GetComponent<SpriteRenderer>().enabled = true;
        isLoading = false;

        Debug.Log("Activated " + Player);
    }

    public void DesactivatePlayer()
    {
        if (Player) {
            //Player.SetActive(false);
            Player.GetComponent<SpriteRenderer>().enabled = false;
            isLoading = true;

            Debug.Log("Desactivated: " + Player.name);
        } else
        {
            Debug.Log("Desactivated " + Player.name);
        }
    }

    public void ChangeScene(float xPlayerPos, float yPlayerPos, string scene)
    {
        isLoading = true;
        DesactivatePlayer();
        //
        SceneManager.LoadScene(scene);
        Player.transform.position = new Vector3(xPlayerPos, yPlayerPos, 0);
        //
        ActivatePlayer();
        isLoading = false;

        Debug.Log("Scene " + scene + " loaded");
    }
}
