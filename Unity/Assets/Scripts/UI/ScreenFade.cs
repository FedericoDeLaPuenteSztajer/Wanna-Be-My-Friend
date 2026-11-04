using System;
using System.Collections;
using UnityEngine;
using Image = UnityEngine.UI.Image;

/// <summary>
/// Fundido a negro persistente entre escenas. Se usa para el efecto de dormir
/// (StartFade) y para las transiciones de escena (StartTransition).
/// El objeto debe contener (o tener como hijo) un Canvas Screen Space - Overlay
/// con una Image negra que cubra toda la pantalla.
/// </summary>
public class ScreenFade : MonoBehaviour
{
    public static ScreenFade Instance { get; private set; }

    [Header("Configuration")]
    [SerializeField] private Image fadeImage;
    [SerializeField] private float defaultFadeDuration = 0.5f;
    [SerializeField] private float defaultWaitTime = 0f;

    public bool IsFading { get; private set; }

    #region Unity callbacks

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);

        if (fadeImage == null)
            fadeImage = GetComponentInChildren<Image>(true);

        if (fadeImage == null)
            Debug.LogError("ScreenFade: falta asignar fadeImage en el Inspector.", this);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    #endregion

    #region Public API

    public void StartFade()
    {
        StartFade(defaultFadeDuration, defaultWaitTime);
    }

    public void StartFade(float fadeDuration)
    {
        StartFade(fadeDuration, defaultWaitTime);
    }

    /// <summary>
    /// Fundido simple (ej. dormir). Mantiene isLoading en true durante todo el efecto.
    /// </summary>
    /// <param name="onScreenBlack">Se ejecuta mientras la pantalla está completamente negra.</param>
    public void StartFade(float fadeDuration, float waitTime, Action onScreenBlack = null)
    {
        IEnumerator whileBlack = onScreenBlack != null ? InvokeRoutine(onScreenBlack) : null;
        Begin(fadeDuration, waitTime, whileBlack, releaseLoadingAtEnd: true);
    }

    /// <summary>
    /// Transición de escena: oscurece, ejecuta <paramref name="whileBlack"/> hasta que termine
    /// (ej. la carga asíncrona) y vuelve a aclarar. Quien llama decide cuándo termina isLoading.
    /// Se ignora si ya hay un fundido en curso.
    /// </summary>
    public void StartTransition(IEnumerator whileBlack)
    {
        Begin(defaultFadeDuration, 0f, whileBlack, releaseLoadingAtEnd: false);
    }

    #endregion

    #region Routines

    private void Begin(float fadeDuration, float waitTime, IEnumerator whileBlack, bool releaseLoadingAtEnd)
    {
        if (IsFading)
            return;

        if (fadeImage == null)
        {
            // Sin imagen no hay fundido, pero el trabajo igual se ejecuta, para no trabar el juego.
            Debug.LogError("ScreenFade: fadeImage no asignado; se omite el fundido.", this);

            if (whileBlack != null)
                StartCoroutine(whileBlack);

            return;
        }

        StartCoroutine(TransitionRoutine(fadeDuration, waitTime, whileBlack, releaseLoadingAtEnd));
    }

    private IEnumerator TransitionRoutine(
        float fadeDuration,
        float waitTime,
        IEnumerator whileBlack,
        bool releaseLoadingAtEnd)
    {
        IsFading = true;
        SetLoading(true);

        yield return Fade(0f, 1f, fadeDuration);

        if (whileBlack != null)
            yield return whileBlack;

        if (waitTime > 0f)
            yield return new WaitForSecondsRealtime(waitTime);

        yield return Fade(1f, 0f, fadeDuration);

        if (releaseLoadingAtEnd)
            SetLoading(false);

        IsFading = false;
    }

    // Usa unscaledDeltaTime para que el fundido funcione aunque el tiempo del juego esté pausado.
    private IEnumerator Fade(float from, float to, float duration)
    {
        if (duration > 0f)
        {
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                SetAlpha(Mathf.Lerp(from, to, elapsed / duration));
                yield return null;
            }
        }

        SetAlpha(to);
    }

    private static IEnumerator InvokeRoutine(Action action)
    {
        action();
        yield break;
    }

    #endregion

    #region Helpers

    private void SetAlpha(float alpha)
    {
        Color color = fadeImage.color;
        color.a = alpha;
        fadeImage.color = color;
    }

    private static void SetLoading(bool value)
    {
        if (GameManager.instance != null)
            GameManager.instance.isLoading = value;
    }

    #endregion
}