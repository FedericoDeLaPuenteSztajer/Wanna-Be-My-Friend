using System.Collections;
using System.Collections.Generic;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;


public class SceneManagerScript : MonoBehaviour
{
    // Script References:
    public GameManager gm;
    public CharacterCreation cc;

    public void Start()
    {
        // Initializing:
        gm = FindObjectOfType<GameManager>();
    }

    public void ChangeScene(float xPlayerPos, float yPlayerPos, string sceneName, bool isUI)
    {
        Vector3 newPosition = new Vector3(xPlayerPos, yPlayerPos, -0.1f);

        gm.ChangeScene(newPosition, sceneName, isUI);
    }
    public void OnCreateCharacterScene(float xPlayerPos, float yPlayerPos, string sceneName)
    {
        Vector3 newPosition = new Vector3(xPlayerPos, yPlayerPos, -0.1f);
        //Vector3 newPosition = new Vector3(-4.81f, -0.2f, -0.1f);

        if(cc){
            cc.NewCharacter();
            gm.ChangeScene(newPosition, sceneName);
        }
    }

    public void OnExitClick()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
        Application.Quit();
    }

}