using System.Collections;
using System.Collections.Generic;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;


public class SceneManager : MonoBehaviour
{
    // Script References:
    [SerializeField] public GameManager gm;
    [SerializeField] private float xPlayerPos;
    [SerializeField] private float yPlayerPos;
    [SerializeField] private string sceneName;
    [SerializeField] private bool isUI;
    [SerializeField] private bool startsGame;

    public void Start()
    {
        // Initializing:
        gm = FindObjectOfType<GameManager>();
    }

    public void ChangeScene()
    {
        if (sceneName != "none")
        {
            Vector3 newPosition = new Vector3(xPlayerPos, yPlayerPos, -0.1f);
            gm.ChangeScene(newPosition, sceneName, isUI, startsGame);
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