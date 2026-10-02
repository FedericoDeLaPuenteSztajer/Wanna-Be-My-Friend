using UnityEngine;
using UnityEngine.UI;

public class EnergyDisplay : MonoBehaviour
{
    public GameManager gm;
    public UnityEngine.UI.Image batteryFill;

    void Start()
    {
        gm = GameManager.instance;

        UpdateEnergy();
    }

    void Update()
    {
        UpdateEnergy();
    }

    private void UpdateEnergy()
    {
        if (gm != null && gm.playerData != null && batteryFill != null)
        {
            float energyPercentage =
                (float)gm.playerData.PlayerEnergy / gm.playerData.PlayerMaxEnergy;

            batteryFill.fillAmount = energyPercentage;
        }
    }
}