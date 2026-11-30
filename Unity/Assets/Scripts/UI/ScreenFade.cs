using System;
using System.Collections;
using TMPro;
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
    private void SetRaycastBlocking(bool value)
    {
        if (fadeImage != null)
            fadeImage.raycastTarget = value;

        if (fadeMessageText != null)
            fadeMessageText.raycastTarget = value;
    }

    public static ScreenFade Instance { get; private set; }

    [Header("Configuration")]
    [SerializeField] private Image fadeImage;
    [SerializeField] private TMP_Text fadeMessageText;
    [SerializeField] private float defaultFadeDuration = 0.5f;
    [SerializeField] private float defaultWaitTime = 0f;

    [Header("Default Messages")]
    [SerializeField] private string defaultFadeMessage = "Procesando...";
    [SerializeField] private string defaultTransitionMessage = "Cargando...";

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
        // cambio para que no intercepte clics de otros elementos de la interfaz.
        UnityEngine.UI.GraphicRaycaster[] raycasters =
            GetComponentsInChildren<UnityEngine.UI.GraphicRaycaster>(true);

        foreach (UnityEngine.UI.GraphicRaycaster raycaster in raycasters)
        {
            raycaster.enabled = false;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    #endregion

    #region Public API

    // Fade normal: utiliza el mensaje predeterminado.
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
    public void StartFade(
        float fadeDuration,
        float waitTime,
        Action onScreenBlack = null)
    {
        StartFadeWithMessage(
            defaultFadeMessage,
            fadeDuration,
            waitTime,
            onScreenBlack
        );
    }

    /// <summary>
    /// Fundido a negro con un mensaje personalizado.
    /// </summary>
    public void StartFadeWithMessage(
        string message,
        float fadeDuration,
        float waitTime,
        Action onScreenBlack = null)
    {
        IEnumerator whileBlack = onScreenBlack != null
            ? InvokeRoutine(onScreenBlack)
            : null;

        Begin(
            fadeDuration,
            waitTime,
            whileBlack,
            releaseLoadingAtEnd: true,
            message: message
        );
    }

    /// <summary>
    /// Transición de escena: oscurece, ejecuta <paramref name="whileBlack"/> hasta que termine
    /// (ej. la carga asíncrona) y vuelve a aclarar. Quien llama decide cuándo termina isLoading.
    /// Se ignora si ya hay un fundido en curso.
    /// </summary>
    public void StartTransition(IEnumerator whileBlack)
    {
        StartTransition(whileBlack, defaultTransitionMessage);
    }

    /// <summary>
    /// Transición entre escenas con mensaje personalizado.
    /// </summary>
    public void StartTransition(
        IEnumerator whileBlack,
        string message)
    {
        Begin(
            defaultFadeDuration,
            0f,
            whileBlack,
            releaseLoadingAtEnd: true,
            message: message
        );
    }

    #endregion

    #region Routines

    private void Begin(
        float fadeDuration,
        float waitTime,
        IEnumerator whileBlack,
        bool releaseLoadingAtEnd,
        string message)
    {
        if (IsFading)
            return;

        if (fadeImage == null)
        {
            // Sin imagen no hay fundido, pero el trabajo igual se ejecuta, para no trabar el juego.
            Debug.LogError("ScreenFade: fadeImage no asignado; se omite el fundido.", this);

            SetMessage("");

            if (whileBlack != null)
                StartCoroutine(whileBlack);

            return;
        }

        StartCoroutine(TransitionRoutine(
            fadeDuration,
            waitTime,
            whileBlack,
            releaseLoadingAtEnd,
            message
        ));
    }

    private IEnumerator TransitionRoutine(
        float fadeDuration,
        float waitTime,
        IEnumerator whileBlack,
        bool releaseLoadingAtEnd,
        string message)
    {
        IsFading = true;
        SetLoading(true);
        // Ocultar mensajes anteriores.
        SetMessage("");

        // Oscurecer la pantalla.
        yield return Fade(0f, 1f, fadeDuration);

        // Mostrar el mensaje cuando la pantalla ya está negra.
        SetMessage(message);

        // Ejecutar la acción mientras la pantalla permanece negra.
        if (whileBlack != null)
            yield return whileBlack;

        // Mantener la pantalla negra durante la espera.
        if (waitTime > 0f)
            yield return new WaitForSecondsRealtime(waitTime);

        // Ocultar el texto antes de revelar la pantalla.
        SetMessage("");

        // Volver a mostrar la escena.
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

    private void SetMessage(string message)
    {
        if (fadeMessageText == null)
            return;

        bool showMessage = !string.IsNullOrEmpty(message);

        fadeMessageText.text = showMessage ? message : "";
        fadeMessageText.gameObject.SetActive(showMessage);
    }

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