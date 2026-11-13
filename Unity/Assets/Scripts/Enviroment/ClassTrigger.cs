using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClassTrigger : MonoBehaviour
{
    [SerializeField]
    public DayManager dm;

    // Start is called before the first frame update
    void Start()
    {
        dm = FindObjectOfType<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Interact(){
        // ChangeScene to late version
        dm.timeManager.AdvanceCertainTime(dm.GetScheduleByID(dm.currentScheduleId).durationMinutes);
    }
}
