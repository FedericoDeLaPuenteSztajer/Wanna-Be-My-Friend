using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TpDoor : MonoBehaviour
{
    void Start()
    {

    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        try
        {
            if (collision.gameObject.name == "Player")
            {
                //ChangeScene
                //
            }
        }
        catch (System.Exception ex)
        {
            Debug.Log("Error: " + ex.Message);
        }
    }
}
