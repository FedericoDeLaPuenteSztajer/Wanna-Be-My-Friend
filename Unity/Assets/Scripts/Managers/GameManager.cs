using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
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
    public bool isTalking = false;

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

        isLoading = false;
        Debug.Log("Activated " + Player);
    }

    public void DesactivatePlayer()
    {
        dm.timeManager.PauseTime();
        Player.GetComponent<SpriteRenderer>().enabled = false;

        for (int i = 0; i < playerManager.allChildren.Length; i++)
        {
            playerManager.allChildren[i].GetComponent<SpriteRenderer>().enabled = false;
        }

        isLoading = true;
        Debug.Log("Desactivated " + Player);
    }

    public void ChangeScene(Vector3 newPosition, string sceneName, bool isUI, bool startsGame)
    {
        isLoading = true;
        DesactivatePlayer();

        StartCoroutine(ChangeSceneCoroutine(newPosition, sceneName, isUI, startsGame));
    }

    private IEnumerator ChangeSceneCoroutine(Vector3 newPosition, string sceneName, bool isUI, bool startsGame)
    {
        // Makes the scene change asynchronous
        AsyncOperation operation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName);
        yield return operation;

        // Reactivates Player
        if (!isUI)
        {
            ActivatePlayer();
            isLoading = false;
            Player.transform.position = newPosition;

            if (startsGame)
            {
                StartGameplay();
            }
        }

        Debug.Log("Scene " + sceneName + " loaded");
    }

    /*public void ChangeScene(Vector3 newPosition, string sceneName, bool isUI)
    {
        isLoading = true;
        DesactivatePlayer();
        //
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
        Player.transform.position = newPosition;

        if (!isUI)
        {
            ActivatePlayer();
            isLoading = false;
        }

        Debug.Log("Scene " + sceneName + " loaded");
    }*/

    public void StartGameplay()
    {
        // The choosen save state is read -!-
        // DayManager starts registering schedule and time -!-
        dm.timeManager.StartDay();
        playerData.ResetConversationsList();
    }

}
