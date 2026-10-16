using System.Collections.Generic;
using UnityEngine;

public class NCPPatrol : MonoBehaviour {

    [SerializeField] public float speed;
    [SerializeField] public Transform[] moveSpots;
    private int randomSpot;

    [SerializeField] public const float WAIT_TIME;
    private float waitingTime= 0;
    
    void Start(){
        randomSpot = Random.Range(0, moveSpots.Length);
    }

    void Update(){
        if()

        transform.position = Vector2.MoveTowards(transform.position, moveSpots[randomSpot].position, speed * Time.deltaTime);
    }
}
