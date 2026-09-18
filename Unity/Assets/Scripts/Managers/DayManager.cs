using System;
using System.Collections.Generic;
using UnityEngine;

public class DayManager : MonoBehaviour
{
    // Script References
    [Header("Script")]
    [SerializeField]
    private GameManager gameManager;
    [SerializeField]
    private TimeManager timeManager;

    // ScriptableObject References
    [Header("ScriptableObjects")]
    [SerializeField]
    private DaySchedule daySchedule;

    [Header("Day State")]
    [SerializeField]
    public int CurrentDay => gameManager.playerData.PlayerCurrentDay;

    // Schedule State
    private int currentScheduleId = -1;
    public bool IsInScheduledEvent => CurrentScheduleEntry != null; // Possible glitch, CurrentScheduleEntry not declared yet -!-

    public DaySchedule.ScheduleEntry CurrentScheduleEntry()
    {
        DaySchedule.ScheduleEntry scheduleEntry = null;

        if (currentScheduleId > 0 && currentScheduleId <= daySchedule.Schedule.Count)
        {
            scheduleEntry = daySchedule.Schedule[currentScheduleId];
        }

        return scheduleEntry;
    }

    private void Update()
    {
        if (!timeManager.isDayFinished)
        {
            UpdateSchedule();
        }else{
            EndDay();
        }
    }

    public void StartDay()
    {
        currentScheduleId = 0; // When day starts
        timeManager.StartDay();

        CurrentDay++;
    }

    public void EndDay()
    {
        timeManager.EndDay();
        currentScheduleId = -1; // When day finishes
    }

    private void UpdateSchedule()
    {
        currentScheduleId = GetScheduleId(timeManager.totalCurrentTimeMinutes);

    }

    private int GetScheduleId(float currentTime)
    {
        int id= -1;

        for (int i = 0; i < daySchedule.Schedule.Count; i++)
        {
            if (currentTime >= daySchedule.Schedule[i].totalStartTimeMinutes && currentTime < daySchedule.Schedule[i].totalEndMinutes)
            {
                id= i;
            }
        }

        return id;
    }

    private int GetScheduleByID(int id)
    {
        DayManager.ScheduleEntry scheduleEntry= null;

        for (int i = 0; i < daySchedule.Schedule.Count; i++)
        {
            if (daySchedule.Schedule[i].id==id)
            {
                scheduleEntry= daySchedule.Schedule[i];
            }
        }

        return scheduleEntry;
    }


    public DayManager.ScheduleEntry GetNextEvent(){
        return GetScheduleByID(currentScheduleId)
    }

    // ============================================================
    // DAY CONTROL
    // ============================================================

    public void NextDay()
    {
        EndDay();

        CurrentDay++;

        StartDay();
    }

    // ============================================================
    // INFORMATION
    // ============================================================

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
}
