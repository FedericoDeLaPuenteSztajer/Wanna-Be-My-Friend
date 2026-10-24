using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TpDoor : MonoBehaviour
{
    [SerializeField] public SceneManagerScript sm;
    [SerializeField] public string tpScene="";
    [SerializeField] public float posX=0f;
    [SerializeField] public float posY=0f;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        try
        {
            if (collision.gameObject.name == "Player")
            {
                Debug.Log("Teleporting...");
                sm.OnCommonScene(posX, posY, tpScene);
            }
        }
        catch (System.Exception ex)
        {
            Debug.Log("Error: " + ex.Message);
        }
    }
}
