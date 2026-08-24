using System.Collections;
using System.Diagnostics;
using UnityEngine;

public class ScreenFade : MonoBehaviour 
{
    // ... Tus variables de antes ...

    [Header("Configuración del Fade Sin Canvas")]
    [SerializeField] private SpriteRenderer fadeSprite; // Arrastrás acá tu objeto 'CameraFade'
    [SerializeField] private float fadeDuration = 1.0f; // Segundos en ponerse negro
    [SerializeField] private float waitTime = 2.0f;     // Segundos durmiendo en negro

    public void StartBedFade()
    {
        StartCoroutine(BedFadeRoutine());
    }

    private IEnumerator BedFadeRoutine()
    {
        GameManager.instance.isLoading = true;
        // Frenás el movimiento del jugador
        float timer = 0f;

        // 1. PANTALLA A NEGRO (Fade In)
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Clamp01(timer / fadeDuration);

            // Modificamos el Alpha del SpriteRenderer
            fadeSprite.color = new Color(0f, 0f, 0f, alpha);
            yield return null;
        }
        fadeSprite.color = new Color(0f, 0f, 0f, 1f); // Negro total

        Debug.Log("El jugador está durmiendo en la cama...");

        // 2. TIEMPO DE ESPERA EN NEGRO
        yield return new WaitForSeconds(waitTime);

        // 3. VOLVER A LA NORMALIDAD (Fade Out)
        timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Clamp01(1f - (timer / fadeDuration));

            fadeSprite.color = new Color(0f, 0f, 0f, alpha);
            yield return null;
        }
        fadeSprite.color = new Color(0f, 0f, 0f, 0f); // Transparente otra vez

        GameManager.instance.isLoading = false;
        // Devolvés el control al jugador
        Debug.Log("El jugador se despertó.");
    }
}
