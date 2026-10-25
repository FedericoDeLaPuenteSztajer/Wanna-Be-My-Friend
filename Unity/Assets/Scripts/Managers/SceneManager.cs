using System.Collections;
using System.Collections.Generic;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;


public class SceneManager: MonoBehaviour
{
    // Script References:
    public GameManager gm;
    private float xPlayerPos;
    private float yPlayerPos;
    private string sceneName;
    private bool isUI;

    public void Start()
    {
        // Initializing:
        gm = FindObjectOfType<GameManager>();
    }

    public void ChangeScene()
    {
        Vector3 newPosition = new Vector3(xPlayerPos, yPlayerPos, -0.1f);
        gm.ChangeScene(newPosition, sceneName, isUI);
    }

    public void OnExitClick()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
        Application.Quit();
    }

}