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
    private int currentScheduleIndex = -1;
    public bool IsInScheduledEvent => CurrentScheduleEntry != null; // Possible glitch, CurrentScheduleEntry not declared -!-

    public DaySchedule.ScheduleEntry CurrentScheduleEntry()
    {
        DaySchedule.ScheduleEntry scheduleEntry = null;

        if (currentScheduleIndex > 0 && currentScheduleIndex <= daySchedule.Schedule.Count)
        {
            scheduleEntry = daySchedule.Schedule[currentScheduleIndex];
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
        currentScheduleIndex = 0; // When day starts
        timeManager.StartDay();

        CurrentDay++;

        UpdateSchedule();
    }

    public void EndDay()
    {
        timeManager.EndDay();
        currentScheduleIndex = -1; // When day finishes
    }

    private void UpdateSchedule()
    {
        if (daySchedule.Schedule.Count == 0)
            return;

        float currentTime = timeManager.totalCurrentTimeMinutes;

        int newScheduleIndex = GetScheduleIndex(currentTime);

        if (newScheduleIndex == currentScheduleIndex)
            return;

        if (currentScheduleIndex >= 0)
        {
            OnScheduleEntryEnded?.Invoke(daySchedule.Schedule[currentScheduleIndex]);
        }

        currentScheduleIndex = newScheduleIndex;

        if (currentScheduleIndex >= 0)
        {
            OnScheduleEntryStarted?.Invoke(daySchedule.Schedule[currentScheduleIndex]);
        }
    }

    private int GetScheduleIndex(float currentTime)
    {
        for (int i = 0; i < daySchedule.Schedule.Count; i++)
        {
            DaySchedule.ScheduleEntry entry = daySchedule.Schedule[i];

            if (currentTime >= entry.totalStartTimeMinutes && currentTime < entry.totalEndMinutes)
            {
                return i;
            }
        }

        return -1;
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
