using UnityEngine;

public class BedInteraction : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            UnityEngine.Debug.Log("El jugador tocó la cama. Arrancando fundido...");

            ScreenFade fader = Camera.main.GetComponent<ScreenFade>();

            if (fader != null)
            {
                fader.StartBedFade();
            }
            else
            {
                UnityEngine.Debug.LogError("No se encontró el script 'ScreenFade' en la Main Camera.");
            }
        }
    }
}
