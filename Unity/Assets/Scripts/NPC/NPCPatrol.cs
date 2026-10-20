using UnityEngine;

public class NCPPatrol : MonoBehaviour
{
    [SerializeField] public GameManager gm;

    [SerializeField] public float speed;
    [SerializeField] public Transform[] moveSpots;
    [SerializeField] private int randomSpot;

    [SerializeField] private float WAIT_TIME = 5f;
    private float waitingTime = 0f;
    private bool isWaiting = true;

    void Start()
    {
        gm = FindObjectOfType<GameManager>();

        //

        if (moveSpots == null || moveSpots.Length == 0)
        {
            Debug.LogError("No hay puntos de patrulla asignados.", this);
            enabled = false;
            return;
        }

        randomSpot = Random.Range(0, moveSpots.Length);
    }

    void Update()
    {
        // Verify -!-

        if (gm.isTalking)
            return;

        if (isWaiting)
        {
            waitingTime += Time.deltaTime;

            if (waitingTime >= WAIT_TIME)
            {
                isWaiting = false;
                waitingTime = 0f;
            }

            return;
        }

        transform.position = Vector2.MoveTowards(
            transform.position,
            moveSpots[randomSpot].position,
            speed * Time.deltaTime
        );

        // Comprobar si llegó al punto de destino.
        if (Vector2.Distance(transform.position, moveSpots[randomSpot].position) < 0.01f)
        {
            transform.position = moveSpots[randomSpot].position;

            // Elegir otro punto de patrulla.
            randomSpot = Random.Range(0, moveSpots.Length);

            isWaiting = true;
        }
    }
}


/*using System.Collections.Generic;
using UnityEngine;

public class NCPPatrol : MonoBehaviour {

    [SerializeField] public float speed;
    [SerializeField] public Transform[] moveSpots;
    [SerializeField] private int randomSpot;

    [SerializeField] public const float WAIT_TIME= 5f;
    [SerializeField]private float waitingTime= 0f;

    public bool IsWaiting => waitingTime < WAIT_TIME;

    void Start(){
        randomSpot = Random.Range(0, moveSpots.Length);
    }

    void Update(){
        if(!gm.isTalking){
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
*/