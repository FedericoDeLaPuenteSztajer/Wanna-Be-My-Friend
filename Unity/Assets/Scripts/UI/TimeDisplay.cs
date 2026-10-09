using TMPro;
using UnityEngine;

public class TimeDisplay : MonoBehaviour
{
    // References
    [SerializeField]
    public DayManager dm;

    [SerializeField] public TextMeshProUGUI DayText;
    [SerializeField] public TextMeshProUGUI HourText;

    private TextMeshProUGUI dayText;
    private TextMeshProUGUI hourText;

    void Start()
    {
        dm = FindObjectOfType<DayManager>();
        Debug.Log("dm: "+dm);

        dayText = DayText.GetComponent<TextMeshProUGUI>();
        hourText = HourText.GetComponent<TextMeshProUGUI>();
        Debug.Log("dayText: "+dayText);
        Debug.Log("hourText: "+hourText);

        dayText.text = "Dia: 0";
        hourText.text = "Hora: 00:00";
    }

    void Update()
    {
        UpdateDayText();
        UpdateHourText();
    }

    private void UpdateDayText()
    {
        if (dm != null && dayText != null)
        {
            dayText.text = "Dia: " + dm.CurrentDay;
        }
    }

    private void UpdateHourText()
    {
        if (dm != null && hourText != null)
        {
            hourText.text = "Dia: " + dm.timeManager.GetFormattedTime();
        }
    }
}