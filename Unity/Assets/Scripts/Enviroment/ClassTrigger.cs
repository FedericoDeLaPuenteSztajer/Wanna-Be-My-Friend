using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClassTrigger : MonoBehaviour
{
    [SerializeField]
    private DayManager dm;
    [SerializeField]
    public SceneManager sm;

    private void Start()// Initializing:()
    {
        dm = FindObjectOfType<DayManager>();
    }

    public void Interact()
    {
        var schedule = dm.GetScheduleByID(dm.currentScheduleId+1);
        if (schedule == null)
        {
            Debug.LogError($"No schedule found for currentScheduleId: {dm.currentScheduleId+1}");
            return;
        }

        if (dm.timeManager != null)
        {
            Debug.Log($"Advancing time by {schedule.durationMinutes} minutes for schedule: {schedule.eventName}");
            dm.timeManager.AdvanceCertainTime(schedule.totalStartTimeMinutes);
        }
        else
        {
            Debug.LogError("DayManager.timeManager is not assigned.");
            return;
        }

        sm.ChangeScene();
    }
}
