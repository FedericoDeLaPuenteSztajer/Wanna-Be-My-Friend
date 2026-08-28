using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    //public static TimeManager Instance { get; private set; } -!-
    [SerializeField] public GameManager gameManager;

    /* Schedule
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
    public float totalCurrentTimeMinutes { get; private set; }
    public int currentHour => Mathf.FloorToInt(totalCurrentTimeMinutes / 60f);
    public int currentMinute => Mathf.FloorToInt(totalCurrentTimeMinutes % 60f);

    // Day Limits:
    public float dayStartMinutes => dayStartHour * 60f + dayStartMinute;
    public float dayEndMinutes => dayEndHour * 60f + dayEndMinute;

    public float remainingMinutes => Mathf.Max(0f, DayEndMinutes - totalCurrentTimeMinutes);
    public bool hasTimeRemaining => totalCurrentTimeMinutes < DayEndMinutes;

    // Time State:
    public bool isTimePaused { get; private set; }
    public bool isDayFinished { get; private set; }

    /* Events: -!-
    // It executes when time changes. Parameters: Current hour and minute
    public event Action<int, int> OnTimeChanged;

    // It executes when day comes to an end
    public event Action OnTimeExpired;

    // It executes when time stops
    public event Action OnTimePaused;

    // It executes when time resumes
    public event Action OnTimeResumed;
    */
    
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
        if (!isTimePaused || !isDayFinished)
        {
            totalCurrentTimeMinutes += Time.deltaTime / 60f;
        }

    }

    // ============================================================
    // REAL TIME
    // ============================================================

    /// <summary>
    /// Avanza el reloj del juego exactamente a la misma velocidad
    /// que el tiempo real.
    ///
    /// 1 segundo real = 1 segundo del juego.
    /// 10 minutos reales = 10 minutos del juego.
    /// </summary>
    private void ConsumeTime()
    {
        totalCurrentTimeMinutes += Time.deltaTime / 60f;

        CheckTimeLimit();
        NotifyTimeChanged();
    }

    // ============================================================
    // TIME CONSUMPTION
    // ============================================================

    /// <summary>
    /// Consume una cantidad determinada de minutos.
    ///
    /// Se utiliza para actividades que tienen una duración fija,
    /// como asistir a una clase o estudiar.
    /// </summary>
    public bool AdvanceRealTime(float minutes)
    {
        if (minutes <= 0f)
            return false;

        if (isDayFinished)
            return false;

        if (RemainingMinutes < minutes)
        {
            totalCurrentTimeMinutes = DayEndMinutes;

            CheckTimeLimit();
            NotifyTimeChanged();

            return false;
        }

        totalCurrentTimeMinutes += minutes;

        CheckTimeLimit();
        NotifyTimeChanged();

        return true;
    }

    // ============================================================
    // PAUSE / RESUME
    // ============================================================

    public void PauseTime()
    {
        isTimePaused = true;

        OnTimePaused?.Invoke();
    }

    public void ResumeTime()
    {
        if (isDayFinished)
            return;

        if (!isTimePaused)
            return;

        isTimePaused = false;

        OnTimeResumed?.Invoke();
    }

    // ============================================================
    // DAY MANAGEMENT
    // ============================================================

    /// <summary>
    /// Inicializa una nueva jornada.
    /// </summary>
    public void StartDay()
    {
        totalCurrentTimeMinutes = DayStartMinutes;

        isTimePaused = false;
        isDayFinished = false;

        NotifyTimeChanged();
    }

    /// <summary>
    /// Finaliza manualmente la jornada.
    /// </summary>
    public void EndDay()
    {
        if (isDayFinished)
            return;

        isDayFinished = true;
        isTimePaused = true;

        totalCurrentTimeMinutes = DayEndMinutes;

        NotifyTimeChanged();
        OnTimeExpired?.Invoke();
    }

    // ============================================================
    // TIME LIMIT
    // ============================================================

    private void CheckTimeLimit()
    {
        if (totalCurrentTimeMinutes < DayEndMinutes)
            return;

        totalCurrentTimeMinutes = DayEndMinutes;

        if (isDayFinished)
            return;

        isDayFinished = true;
        isTimePaused = true;

        OnTimeExpired?.Invoke();
    }

    // ============================================================
    // NOTIFICATION
    // ============================================================

    private void NotifyTimeChanged()
    {
        OnTimeChanged?.Invoke(CurrentHour, CurrentMinute);
    }

    // ============================================================
    // UTILITY
    // ============================================================

    /// <summary>
    /// Devuelve la hora en formato HH:mm.
    /// </summary>
    public string GetFormattedTime()
    {
        return $"{CurrentHour:00}:{CurrentMinute:00}";
    }
}
