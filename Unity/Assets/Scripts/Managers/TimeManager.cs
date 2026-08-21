using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public static TimeManager instance;

    [Header("Day")]
    [SerializeField] private int currentDay = 1;

    [Header("Time")]
    [SerializeField] private int currentMinutes = 7 * 60;
    [SerializeField] private int endMinutes = 18 * 60;

    public int CurrentDay => currentDay;
    public int CurrentMinutes => currentMinutes;

    public bool IsPaused { get; private set; }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        if (IsPaused)
            return;

        AdvanceTime(Time.deltaTime);
    }

    private void AdvanceTime(float seconds)
    {
        // Acá posteriormente podemos hacer que
        // 1 segundo real = X minutos del juego.
    }

    public void PauseTime()
    {
        IsPaused = true;
    }

    public void ResumeTime()
    {
        IsPaused = false;
    }
}