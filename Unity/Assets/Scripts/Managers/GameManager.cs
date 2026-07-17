using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
//using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Script references:
    public static GameManager instance;
    [SerializeField] public PlayerData playerData;
    [SerializeField] public SpriteData spriteData;
    [SerializeField] public PlayerManager playerManager;
    [SerializeField] public RenderCharacter renderCharacter;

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

            Debug.Log("GameManager destroyed");
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        DesactivatePlayer();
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
        Player.GetComponent<SpriteRenderer>().enabled = true;

        for (int i = 0; i < playerManager.allChildren.Length; i++)
        {
            playerManager.allChildren[i].GetComponent<SpriteRenderer>().enabled = true;
        }

        renderCharacter.UpdateAppearance(/*Player, playerManager.allChildren, spriteData*/);

        isLoading = false;

        Debug.Log("Activated " + Player);
    }

    public void DesactivatePlayer()
    {
        Player.GetComponent<SpriteRenderer>().enabled = false;

        for (int i = 0; i < playerManager.allChildren.Length; i++)
        {
            playerManager.allChildren[i].GetComponent<SpriteRenderer>().enabled = false;
        }

        isLoading = true;

        Debug.Log("Desactivated " + Player.name);
    }

    public void ChangeScene(float xPlayerPos, float yPlayerPos, string scene)
    {
        isLoading = true;
        DesactivatePlayer();
        //
        SceneManager.LoadScene(scene);
        Player.transform.position = new Vector3(xPlayerPos, yPlayerPos, 0);
        //

        // UI scenes must end with "-UI"
        if (!scene.EndsWith("UI"))
        {
            ActivatePlayer();
            isLoading = false;
        }

        Debug.Log("Scene " + scene + " loaded");
    }
}

