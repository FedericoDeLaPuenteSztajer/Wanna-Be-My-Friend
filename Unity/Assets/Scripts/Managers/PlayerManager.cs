using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager instance;

    public void Awake()
    {
        Debug.Log("1. "+gameObject);

        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Debug.Log("2. " + gameObject);

        instance = this;
        DontDestroyOnLoad(gameObject);
        
        Debug.Log("3. "+gameObject);

    }
}
