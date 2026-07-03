using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuController : MonoBehaviour
{
    public GameManager gm;
    public CharacterCreation CC;

    [SerializeField] private string GameplaySimulation = "GameplaySimulation"; //First gamplay scene

    private void Awake()
    {
        CC = GetComponent<CharacterCreation>();
    }

    public void OnStartClick()
    {
        //SceneManager.LoadScene(GameplaySimulation);

        CC.OnFinish(GameplaySimulation);
    }

    public void OnExitClick()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
        Application.Quit();
    }
}   