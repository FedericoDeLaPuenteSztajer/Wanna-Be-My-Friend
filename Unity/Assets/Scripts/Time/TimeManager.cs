using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance { get; private set; }

    /*
    08:00 Inicio
    08:00 + 10m = 08:10 → Recreo 1
    08:10 + 90m = 09:40 → Clase 1
    09:40 + 10m = 09:50 → Recreo 2
    09:50 + 90m = 11:20 → Clase 2 
    11:20 + 10m = 11:30 → Recreo 3
    11:30 + 100m = 13:10 → Almuerzo
    13:10 + 10m = 13:20 → Recreo 4
    13:20 + 90m = 14:50 → Clase 3 
    14:50 + 10m = 15:00 → Recreo 5
    15:00 Final
    */

    // 
    // Configuration
    [Header("Day Configuration")]
    [SerializeField] private int dayStartHour = 8;
    [SerializeField] private int dayStartMinute = 0;
    [SerializeField] private int dayEndHour = 15;
    [SerializeField] private int dayEndMinute = 0;

    // Current Time
    private float totalCurrentTimeMinutes;

    //
    public float CurrentTimeMinutes => totalCurrentTimeMinutes;

    public int CurrentHour => Mathf.FloorToInt(totalCurrentTimeMinutes / 60f);

    public int CurrentMinute => Mathf.FloorToInt(totalCurrentTimeMinutes % 60f);

    // ============================================================
    // DAY LIMITS
    // ============================================================

    public float DayStartMinutes =>
        dayStartHour * 60f + dayStartMinute;

    public float DayEndMinutes =>
        dayEndHour * 60f + dayEndMinute;

    public float RemainingMinutes =>
        Mathf.Max(0f, DayEndMinutes - totalCurrentTimeMinutes);

    public bool HasTimeRemaining =>
        totalCurrentTimeMinutes < DayEndMinutes;

    // ============================================================
    // TIME STATE
    // ============================================================

    private bool isTimePaused;
    private bool isDayFinished;

    public bool IsTimePaused => isTimePaused;
    public bool IsDayFinished => isDayFinished;

    // ============================================================
    // EVENTS
    // ============================================================

    /// <summary>
    /// Se ejecuta cada vez que cambia el tiempo.
    /// Parámetros: hora y minuto actuales.
    /// </summary>
    public event Action<int, int> OnTimeChanged;

    /// <summary>
    /// Se ejecuta cuando el tiempo llega al final de la jornada.
    /// </summary>
    public event Action OnTimeExpired;

    /// <summary>
    /// Se ejecuta cuando el tiempo se pausa.
    /// </summary>
    public event Action OnTimePaused;

    /// <summary>
    /// Se ejecuta cuando el tiempo vuelve a avanzar.
    /// </summary>
    public event Action OnTimeResumed;

    // ============================================================
    // UNITY
    // ============================================================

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

    private void Update()
    {
        if (isTimePaused || isDayFinished)
            return;

        AdvanceRealTime();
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
    private void AdvanceRealTime()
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
    public bool ConsumeTime(float minutes)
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
        if (isDayFinished)
            return;

        if (isTimePaused)
            return;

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