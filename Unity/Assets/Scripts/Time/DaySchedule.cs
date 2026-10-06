using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New DaySchedule", menuName = "DaySchedule")]
public class DaySchedule : ScriptableObject
{
    [Serializable]
    public class ScheduleEntry
    {
        public enum ScheduleType
        {
            House,
            Break,
            Class,
            Lunch,
        }

        [Header("Event Data")]
        public ScheduleType type;
        public string eventName;
        public int id;

        [Header("Time")]
        [Min(0)]
        public int startHour;

        [Range(0, 59)]
        public int startMinute;

        [Min(0)]
        public int durationMinutes;

        public int totalStartTimeMinutes => startHour * 60 + startMinute;

        public int totalEndMinutes => totalStartTimeMinutes + durationMinutes;
    }

    // Schedule
    [Header("Schedule")]
    [SerializeField]
    private List<ScheduleEntry> schedule = new List<ScheduleEntry>();

    public List<ScheduleEntry> Schedule
    {
        get => schedule;
        //set => schedule = value;
    }
}
