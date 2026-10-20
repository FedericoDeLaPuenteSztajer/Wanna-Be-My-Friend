using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TpDoor : MonoBehaviour
{
    [SerializeField] public SceneManagerScript sm;
    [SerializeField] public string tpScene="";

    public void OnTriggerEnter2D(Collider2D collision)
    {
        try
        {
            if (collision.gameObject.name == "Player")
            {
                Debug.Log("Teleporting...");
                sm.OnCommonScene(tpScene);
            }
        }
        catch (System.Exception ex)
        {
            Debug.Log("Error: " + ex.Message);
        }
    }
}
