using TMPro;
using UnityEngine;

public class TimeDisplay : MonoBehaviour
{
    // References
    [SerializeField]
    public GameManager gm;

    [SerializeField] public TextMeshProUGUI DayText;
    [SerializeField] public TextMeshProUGUI HourText;

    private TextMeshProUGUI dayText;
    private TextMeshProUGUI hourText;

    void Start()
    {
        gm = GameManager.instance;
        dayText = DayText.GetComponent<TextMeshProUGUI>();
        hourText = HourText.GetComponent<TextMeshProUGUI>();

        dayText.text = "Dia: " + gm.playerData.PlayerCurrentDay;
        //hourText.text = "Hora: " + gm.playerData.PlayerCurrentDay;
        hourText.text = "Hora: 00:00";
    }

    void Update()
    {
        UpdateDayText();
    }

    private void UpdateDayText()
    {
        if (gm != null && dayText != null)
        {
            dayText.text = "Dia: " + gm.playerData.PlayerCurrentDay;
        }
    }

    /*
    private void UpdateHourText()
    {
        if (gm != null && hourText != null)
        {
            hourText.text = "Dia: " + gm.playerData.PlayerCurrentDay;
        }
    }
    */
}