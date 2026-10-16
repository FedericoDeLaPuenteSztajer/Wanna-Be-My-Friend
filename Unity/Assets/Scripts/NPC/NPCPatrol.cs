using System.Collections.Generic;
using UnityEngine;

public class NCPPatrol : MonoBehaviour {

    [SerializeField] public float speed;
    [SerializeField] public Transform[] moveSpots;
    private int randomSpot;

    [SerializeField] public const float WAIT_TIME= 5f;
    private float waitingTime= 0f;

    public bool IsWaiting => waitingTime < WAIT_TIME;
    private bool talking= false;
    
    void Start(){
        randomSpot = Random.Range(0, moveSpots.Length);
    }

    void Update(){
        if(!talking){
            if (IsWaiting)
            {
                waitingTime += Time.deltaTime;
            }else{
                transform.position = Vector2.MoveTowards(transform.position, moveSpots[randomSpot].position, speed * Time.deltaTime);
                waitingTime=0;
            }
        }
    }
}
