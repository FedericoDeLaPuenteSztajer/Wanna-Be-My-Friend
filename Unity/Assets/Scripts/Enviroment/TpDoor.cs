using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TpDoor : MonoBehaviour
{
    [SerializeField] public SceneManager sm;
    //[SerializeField] public string tpScene="";
    //[SerializeField] public float posX=0f;
    //[SerializeField] public float posY=0f;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Player")
            {
                Debug.Log("Teleporting...");
                sm.ChangeScene();
            }
        /*
        try
        {
            if (collision.gameObject.name == "Player")
            {
                Debug.Log("Teleporting...");
                sm.ChangeScene();
            }
        }
        catch (System.Exception ex)
        {
            Debug.Log("Error: " + ex.Message);
        }*/
    }
}
