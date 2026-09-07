using UnityEngine;

public class BedInteraction : MonoBehaviour
{
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private float sleepTime = 2f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("El jugador tocó la cama. Arrancando fundido...");

            ScreenFade fader = Camera.main.GetComponent<ScreenFade>();

            if (fader != null)
            {
                fader.StartFade(fadeDuration, sleepTime);
            }
            else
            {
                Debug.LogError("No se encontró ScreenFade en la Main Camera.");
            }
        }
    }
}