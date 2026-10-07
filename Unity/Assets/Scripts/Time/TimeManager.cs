using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    /* 
    Schedule:
    
    08:00 Start
    08:00 + 10m = 08:10 → Break 1
    08:10 + 90m = 09:40 → Class 1
    09:40 + 10m = 09:50 → Break 2
    09:50 + 90m = 11:20 → Class 2
    11:20 + 10m = 11:30 → Break 3
    11:30 + 100m = 13:10 → Lunch
    13:10 + 10m = 13:20 → Break 4
    13:20 + 90m = 14:50 → Class 3
    14:50 + 10m = 15:00 → Break 5
    15:00 Final
    */

    //public static TimeManager Instance -!-

    // Configuration
    [Header("Day Configuration")]
    [SerializeField]
    private int dayStartHour = 8;

    [SerializeField]
    private int dayStartMinute = 0;

    [SerializeField]
    private int dayEndHour = 15;

    [SerializeField]
    private int dayEndMinute = 0;

    // Current Time:
    [Header("Current Time")] // -!-
    [SerializeField]
    private float totalCurrentTimeMinutes=0;

    public float TotalCurrentTimeMinutes{
        get => totalCurrentTimeMinutes;
        //set => => totalCurrentTimeMinutes;
    }

    public int currentHour => Mathf.FloorToInt(totalCurrentTimeMinutes / 60f);
    public int currentMinute => Mathf.FloorToInt(totalCurrentTimeMinutes % 60f);

    // Day Limits:
    public float dayStartMinutes => dayStartHour * 60f + dayStartMinute;
    public float dayEndMinutes => dayEndHour * 60f + dayEndMinute;

    public float remainingMinutes => Mathf.Max(0f, dayEndMinutes - totalCurrentTimeMinutes);
    public bool hasTimeRemaining => totalCurrentTimeMinutes < dayEndMinutes;

    // Time State:
    [SerializeField]
    public bool isTimePaused { get; private set; }
    
    [SerializeField]    
    public bool isDayFinished { get; private set; }

    /* -!-
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    */

    private void Update()
    {
        if (!isTimePaused && !isDayFinished)
        {
            totalCurrentTimeMinutes += (Time.deltaTime / 60f) * 100;
            if (!hasTimeRemaining)
            {
                isDayFinished = true;
            }
        }
    }

    public bool AdvanceCertainTime(float minutesAdvanced)
    {
        bool hasAvanced = false;

        if (minutesAdvanced <= 0f || isDayFinished)
        {
            totalCurrentTimeMinutes += minutesAdvanced;
            hasAvanced = true;
        }

        return hasAvanced;
    }

    public void PauseTime()
    {
        Debug.Log("It stop");
        isTimePaused = true;
    }

    public void ResumeTime()
    {
        if (!isDayFinished)
        {
            Debug.Log("It resumed");
            isTimePaused = false;
        }
    }

    public void StartDay()
    {
        totalCurrentTimeMinutes = dayStartMinutes;
        isTimePaused = false;
        isDayFinished = false;
    }

    public void EndDay()
    {
        totalCurrentTimeMinutes = dayEndMinutes;
        isDayFinished = true;
        isTimePaused = true;
    }

    public string GetFormattedTime()
    {
        return $"{currentHour:00}:{currentMinute:00}";
    }
}
