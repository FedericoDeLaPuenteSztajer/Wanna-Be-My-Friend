using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
//using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    
    // Script References:
    [SerializeField] public PlayerManager playerManager;
    [SerializeField] public RenderCharacter renderCharacter;
    [SerializeField] public DayManager dm;

    // ScriptableObject References:
    [SerializeField] public PlayerData playerData;
    [SerializeField] public SpriteData spriteData;

    // Obejct References:
    [SerializeField]
    public GameObject Player;

    // Game State:
    public bool isLoading = false;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);

            Debug.Log("GameManager destroyed");
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        playerData.ResetDay();

        DesactivatePlayer();
    }

    public void ActivatePlayer()
    {
        Player.GetComponent<SpriteRenderer>().enabled = true;

        for (int i = 0; i < playerManager.allChildren.Length; i++)
        {
            playerManager.allChildren[i].GetComponent<SpriteRenderer>().enabled = true;
        }

        renderCharacter.UpdateAppearance();
        dm.timeManager.ResumeTime();
        Debug.Log(dm.timeManager.isTimePaused);

        isLoading = false;
        Debug.Log("Activated " + Player);
    }

    public void DesactivatePlayer()
    {
        dm.timeManager.PauseTime();
        Debug.Log(dm.timeManager.isTimePaused);

        Player.GetComponent<SpriteRenderer>().enabled = false;

        for (int i = 0; i < playerManager.allChildren.Length; i++)
        {
            playerManager.allChildren[i].GetComponent<SpriteRenderer>().enabled = false;
        }

        isLoading = true;
        Debug.Log("Desactivated " + Player);
    }


    public void ChangeScene(float xPlayerPos, float yPlayerPos, string scene)
    {
        isLoading = true;
        DesactivatePlayer();

        SceneManager.LoadScene(scene);

        Player.transform.position = new Vector3(xPlayerPos, yPlayerPos, 0);

        // In scenes that end with '-UI' the player can't interact or move. 
        if (!scene.EndsWith("UI"))
        {
            ActivatePlayer();
            isLoading = false;

        }

        Debug.Log("Scene " + scene + " loaded");
    }

    public void StartGameplay(){
        // The choosen save state is read -!-
        // DayManager starts registering schedule and time -!-
        dm.timeManager.StartDay();
    }

}
