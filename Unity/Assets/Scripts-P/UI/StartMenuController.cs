using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuController : MonoBehaviour
{
    //public GameManager gm;

    [SerializeField] private string GameplaySimulation = "GameplaySimulation";

    public void OnStartClick()
    {
        GameManager.instance.KillPlayer();

        SceneManager.LoadScene(GameplaySimulation);
        GameManager.instance.SetPlayer();
        //gm.SetPlayer();
    }

    public void OnExitClick()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
        Application.Quit();
    }
}   