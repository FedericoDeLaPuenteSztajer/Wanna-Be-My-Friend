using System;
using System.Collections.Generic;
using UnityEngine;

public class DayManager : MonoBehaviour
{
    /*
    [Header("References")]
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private DaySchedule daySchedule;

    // ============================================================
    // DAY STATE
    // ============================================================

    [Header("Day State")]
    [SerializeField] private int currentDay = 1;

    public int CurrentDay => currentDay;

    // ============================================================
    // SCHEDULE STATE
    // ============================================================

    private int currentScheduleIndex = -1;

    public DaySchedule.ScheduleEntry CurrentScheduleEntry
    {
        get
        {
            if (currentScheduleIndex < 0 ||
                currentScheduleIndex >= daySchedule.Schedule.Count)
            {
                return null;
            }

            return daySchedule.Schedule[currentScheduleIndex];
        }
    }

    public bool IsInScheduledEvent => CurrentScheduleEntry != null;

    // ============================================================
    // EVENTS
    // ============================================================

    public event Action<DaySchedule.ScheduleEntry> OnScheduleEntryStarted;
    public event Action<DaySchedule.ScheduleEntry> OnScheduleEntryEnded;

    public event Action<int> OnDayStarted;
    public event Action<int> OnDayEnded;

    // ============================================================
    // UNITY
    // ============================================================

    private void Start()
    {
        StartDay();
    }

    private void Update()
    {
        if (timeManager == null || daySchedule == null)
            return;

        if (timeManager.isDayFinished)
        {
            EndDay();
            return;
        }

        UpdateSchedule();
    }

    // ============================================================
    // DAY MANAGEMENT
    // ============================================================

    public void StartDay()
    {
        if (timeManager == null || daySchedule == null)
        {
            Debug.LogError("DayManager requires a TimeManager and a DaySchedule.");
            return;
        }

        currentScheduleIndex = -1;

        timeManager.StartDay();

        currentDay++;

        UpdateSchedule();

        OnDayStarted?.Invoke(currentDay);
    }

    public void EndDay()
    {
        if (timeManager == null)
            return;

        if (!timeManager.isDayFinished)
            timeManager.EndDay();

        if (currentScheduleIndex >= 0)
        {
            OnScheduleEntryEnded?.Invoke(
                daySchedule.Schedule[currentScheduleIndex]
            );

            currentScheduleIndex = -1;
        }

        OnDayEnded?.Invoke(currentDay);
    }

    // ============================================================
    // SCHEDULE MANAGEMENT
    // ============================================================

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
            OnScheduleEntryEnded?.Invoke(
                daySchedule.Schedule[currentScheduleIndex]
            );
        }

        currentScheduleIndex = newScheduleIndex;

        if (currentScheduleIndex >= 0)
        {
            OnScheduleEntryStarted?.Invoke(
                daySchedule.Schedule[currentScheduleIndex]
            );
        }
    }

    private int GetScheduleIndex(float currentTime)
    {
        for (int i = 0; i < daySchedule.Schedule.Count; i++)
        {
            DaySchedule.ScheduleEntry entry = daySchedule.Schedule[i];

            if (currentTime >= entry.totalStartTimeMinutes &&
                currentTime < entry.totalEndMinutes)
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

        currentDay++;

        StartDay();
    }

    // ============================================================
    // INFORMATION
    // ============================================================

    public bool IsClass()
    {
        return CurrentScheduleEntry != null &&
               CurrentScheduleEntry.type ==
               DaySchedule.ScheduleEntry.ScheduleType.Class;
    }

    public bool IsBreak()
    {
        return CurrentScheduleEntry != null &&
               CurrentScheduleEntry.type ==
               DaySchedule.ScheduleEntry.ScheduleType.Break;
    }

    public bool IsLunch()
    {
        return CurrentScheduleEntry != null &&
               CurrentScheduleEntry.type ==
               DaySchedule.ScheduleEntry.ScheduleType.Lunch;
    }*/
}
