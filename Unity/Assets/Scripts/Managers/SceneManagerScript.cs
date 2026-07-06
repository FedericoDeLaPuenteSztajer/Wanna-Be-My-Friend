using System.Collections;
using System.Collections.Generic;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;


public class SceneManagerScript : MonoBehaviour
{
    // Script References:
    public GameManager gm;
    public CharacterCreation Cc;

    public void Start()
    {
        // Initializing:
        gm = FindObjectOfType<GameManager>();
    }

    public void OnCommonScene(string sceneName)
    {
        gm.ChangeScene(0, 0, sceneName);
    }
    public void OnCreateCharacterScene(string sceneName)
    {
        //Read data
        
        Cc.NewCharacter(sceneName/*, data*/);
        gm.ChangeScene(0, 0, sceneName);
    }

    public void OnExitClick()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
        Application.Quit();
    }

}