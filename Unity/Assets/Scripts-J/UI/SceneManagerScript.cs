using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class SceneManagerScript : MonoBehaviour
{

     public string gameSceneName = "Level-1";

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }


      public void OnStartButton()
    {
       
        SceneManager.LoadScene(gameSceneName);
    }
}