using System;
using System.Collections;
using UnityEngine;

public class ScreenFade : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private SpriteRenderer fadeSprite;
    [SerializeField] private float defaultFadeDuration = 0.5f;
    [SerializeField] private float defaultWaitTime = 0f;

    private bool isFading = false;

    public void StartFade()
    {
        StartFade(defaultFadeDuration, defaultWaitTime);
    }

    public void StartFade(float fadeDuration)
    {
        StartFade(fadeDuration, defaultWaitTime);
    }

    public void StartFade(float fadeDuration, float waitTime)
    {
        if (isFading)
            return;

        StartCoroutine(FadeRoutine(fadeDuration, waitTime, null));
    }

    public void StartFade(float fadeDuration, float waitTime, Action action)
    {
        Debug.Log("START FADE SE EJECUTÓ");

        if (isFading)
        {
            Debug.Log("YA HAY UN FADE EN CURSO");
            return;
        }

        StartCoroutine(FadeRoutine(fadeDuration, waitTime, action));
    }

    private IEnumerator FadeRoutine(float fadeDuration, float waitTime, Action action)
    {
        Debug.Log("FADE ROUTINE SE EJECUTÓ");

        isFading = true;

        GameManager.instance.isLoading = true;

        Debug.Log("FADE: isLoading = TRUE");

        yield return Fade(0f, 1f, fadeDuration);

        Debug.Log("PANTALLA NEGRA");

        action?.Invoke();

        yield return new WaitForSeconds(waitTime);

        yield return Fade(1f, 0f, fadeDuration);

        Debug.Log("FADE TERMINADO");

        GameManager.instance.isLoading = false;

        isFading = false;
    }

    private IEnumerator Fade(float startAlpha, float endAlpha, float duration)
    {
        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.deltaTime;

            float progress = Mathf.Clamp01(timer / duration);
            float alpha = Mathf.Lerp(startAlpha, endAlpha, progress);

            fadeSprite.color = new Color(0f, 0f, 0f, alpha);

            yield return null;
        }

        fadeSprite.color = new Color(0f, 0f, 0f, endAlpha);
    }
}