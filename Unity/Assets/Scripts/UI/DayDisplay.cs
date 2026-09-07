using TMPro;
using UnityEngine;

public class DayDisplay : MonoBehaviour
{
    private GameManager gm;
    private TextMeshProUGUI dayText;

    void Start()
    {
        gm = GameManager.instance;
        dayText = GetComponent<TextMeshProUGUI>();

        UpdateDayText();
    }

    void Update()
    {
        UpdateDayText();
    }

    private void UpdateDayText()
    {
        if (gm != null && dayText != null)
        {
            dayText.text = "Día " + gm.playerData.PlayerCurrentDay;
        }
    }
}