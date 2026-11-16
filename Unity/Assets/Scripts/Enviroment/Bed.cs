using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bed : MonoBehaviour
{

    [SerializeField]
    public SceneManager sm;

    public void Interact(){
        Debug.Log("BED 1");
        sm.ChangeScene();
    }
}
