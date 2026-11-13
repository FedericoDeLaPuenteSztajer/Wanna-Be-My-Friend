using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClassTrigger : MonoBehaviour
{
    [SerializeField]
    public DayManager dm;
    [SerializeField]
    public SceneManager sm;

    public void Start()
    {
        // Initializing:
        dm = FindObjectOfType<DayManager>();
    }

    public void Interact()
    {
        if (dm == null)
        {
            Debug.LogError("DayManager is not assigned to ClassTrigger.");
            return;
        }

        if (sm == null)
        {
            Debug.LogError("SceneManager is not assigned to ClassTrigger.");
            return;
        }

        var schedule = dm.GetScheduleByID(dm.currentScheduleId+1);
        if (schedule == null)
        {
            Debug.LogError($"No schedule found for currentScheduleId: {dm.currentScheduleId+1}");
            return;
        }

        if (dm.timeManager != null)
        {
            Debug.Log($"AÑA Advancing time by {schedule.durationMinutes} minutes for schedule: {schedule.eventName}");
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
