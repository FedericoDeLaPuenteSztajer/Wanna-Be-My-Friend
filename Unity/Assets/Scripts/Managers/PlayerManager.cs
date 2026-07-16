using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager instance;

    public Transform PlayerObject; // Parent
    public Transform[] allChildren; // Children from Player

    public void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        allChildren = new Transform[PlayerObject.transform.childCount];

        for (int i = 0; i < allChildren.Length; i++)
        {
            allChildren[i] = PlayerObject.GetChild(i);
        }
    }
}
