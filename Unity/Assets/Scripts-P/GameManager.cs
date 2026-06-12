using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    
    public bool isGameActive;

    public static double seconds;
    public static int minutes;

    void Start()
    {
        seconds = 0;
        minutes = 0;
    }
    
    /*
    void Update()
    {
        
        seconds+ = Time.deltaTime;

        if (seconds => 60)
        {
            minutes++;
            seconds = 0;
        }
        
    }
    */

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Evita que se destruya al cambiar de escena
        }
    }
}
