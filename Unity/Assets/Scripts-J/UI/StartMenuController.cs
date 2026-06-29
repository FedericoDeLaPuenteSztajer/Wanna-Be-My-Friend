using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuController : MonoBehaviour
{
    [SerializeField] private string GameplaySimulation = "GameplaySimulation";
    [SerializeField] private string CharacterDesignScene = "CharacterDesignScene";

    public void OnStartClick()
    {
        SceneManager.LoadScene(GameplaySimulation);
    }
    public void OnSettingsClick()
    {
        SceneManager.LoadScene(CharacterDesignScene);
    }
    public void OnExitClick()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
        Application.Quit();
    }
}   