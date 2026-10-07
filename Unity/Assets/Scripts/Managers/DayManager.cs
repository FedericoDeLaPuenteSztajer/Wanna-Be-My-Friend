using System;
using System.Collections.Generic;
using UnityEngine;

public class DayManager : MonoBehaviour
{
    public static DayManager instance;

    // Script References
    [Header("Script")]
    [SerializeField]
    public GameManager gm;
    [SerializeField]
    public TimeManager timeManager;

    // ScriptableObject References
    [Header("ScriptableObjects")]
    [SerializeField]
    private DaySchedule daySchedule;

    //[Header("Day State")]
    [SerializeField]
    public int CurrentDay => gm.playerData.PlayerCurrentDay;

    // Schedule State
    private int currentScheduleId = -1;

    public DaySchedule.ScheduleEntry CurrentScheduleEntry()
    {
        DaySchedule.ScheduleEntry scheduleEntry = null;

        if (currentScheduleId > 0 && currentScheduleId <= daySchedule.Schedule.Count)
        {
            scheduleEntry = daySchedule.Schedule[currentScheduleId];
        }

        return scheduleEntry;
    }

    // Methods

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);

            Debug.Log("DayManager destroyed");
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        if (!timeManager.isDayFinished)
        {
            UpdateSchedule();
        }
        else
        {
            EndDay();
        }
    }

    public void StartDay()
    {
        currentScheduleId = 0; // When day starts
        timeManager.StartDay();
    }

    public void EndDay()
    {
        timeManager.EndDay();
        currentScheduleId = -1; // When day finishes
    }

    private void UpdateSchedule()
    {
        currentScheduleId = GetScheduleId(timeManager.TotalCurrentTimeMinutes);

    }

    private int GetScheduleId(float currentTime)
    {
        int id = -1;

        for (int i = 0; i < daySchedule.Schedule.Count; i++)
        {
            if (currentTime >= daySchedule.Schedule[i].totalStartTimeMinutes && currentTime < daySchedule.Schedule[i].totalEndMinutes)
            {
                id = i;
            }
        }

        return id;
    }

    private DaySchedule.ScheduleEntry GetScheduleByID(int id)
    {
        DaySchedule.ScheduleEntry scheduleEntry = null;

        for (int i = 0; i < daySchedule.Schedule.Count; i++)
        {
            if (daySchedule.Schedule[i].id == id)
            {
                scheduleEntry = daySchedule.Schedule[i];
            }
        }

        return scheduleEntry;
    }


    public DaySchedule.ScheduleEntry GetNextEvent()
    {
        return GetScheduleByID(currentScheduleId + 1);
    }

    // Day Control

    public void NextDay()
    {
        Debug.Log("dm.timeManager.isTimePaused: "+timeManager.isTimePaused);
        EndDay();
        Debug.Log("dm.timeManager.isTimePaused: "+timeManager.isTimePaused);
        gm.playerData.AdvanceDay(1);
        Debug.Log("dm.timeManager.isTimePaused: "+timeManager.isTimePaused);
        StartDay();
        Debug.Log("dm.timeManager.isTimePaused: "+timeManager.isTimePaused);
    }

    // Get Information (Mostly dead code) -!-

    /*
    public bool IsClass()
    {
        return CurrentScheduleEntry != null
            && CurrentScheduleEntry.type == DaySchedule.ScheduleEntry.ScheduleType.Class;
    }

    public bool IsBreak()
    {
        return CurrentScheduleEntry != null
            && CurrentScheduleEntry.type == DaySchedule.ScheduleEntry.ScheduleType.Break;
    }

    public bool IsLunch()
    {
        return CurrentScheduleEntry != null
            && CurrentScheduleEntry.type == DaySchedule.ScheduleEntry.ScheduleType.Lunch;
    }
    */
}
