using System.Collections;
using UnityEngine;

public class ScreenFade : MonoBehaviour
{
    [Header("Configuración del Fade")]
    [SerializeField] private SpriteRenderer fadeSprite;
    [SerializeField] private float fadeDuration = 1.0f;
    [SerializeField] private float waitTime = 2.0f;

    private bool isFading = false;

    public void StartBedFade()
    {
        // Si ya está ocurriendo un fade, no hacer otro
        if (isFading)
            return;

        StartCoroutine(BedFadeRoutine());
    }

    private IEnumerator BedFadeRoutine()
    {
        isFading = true;

        GameManager.instance.isLoading = true;

        float timer = 0f; //PANTALLA A NEGRO

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            float alpha = Mathf.Clamp01(timer / fadeDuration);

            fadeSprite.color = new Color(0f, 0f, 0f, alpha);

            yield return null;
        }

        fadeSprite.color = new Color(0f, 0f, 0f, 1f);// Nos aseguramos de llegar a negro completo
        

        Debug.Log("El jugador está durmiendo...");
        // ESPERA EN NEGRO

        yield return new WaitForSeconds(waitTime);// 3. VOLVER A MOSTRAR

        timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            float alpha = Mathf.Clamp01(1f - (timer / fadeDuration));

            fadeSprite.color = new Color(0f, 0f, 0f, alpha);

            yield return null;
        }

        fadeSprite.color = new Color(0f, 0f, 0f, 0f);// Transparente x completo        

        GameManager.instance.isLoading = false;

        isFading = false;

        Debug.Log("El jugador se despertó.");
    }
}