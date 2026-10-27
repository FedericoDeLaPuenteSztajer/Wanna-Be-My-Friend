using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }

    [Header("Script references")]
    public PlayerManager playerManager;
    public RenderCharacter renderCharacter;
    public DayManager dm;

    [Header("ScriptableObject references")]
    public PlayerData playerData;
    public SpriteData spriteData;

    [Header("Object references")]
    public GameObject Player;

    [Header("Game state")]
    public bool isLoading;
    public bool isTalking;

    #region Unity callbacks

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        playerData.ResetDay();
        DesactivatePlayer();
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    #endregion

    #region Player visibility

    public void ActivatePlayer()
    {
        SetPlayerVisible(true);

        renderCharacter.UpdateAppearance();
        dm.timeManager.ResumeTime();

        isLoading = false;
    }

    public void DesactivatePlayer()
    {
        dm.timeManager.PauseTime();

        SetPlayerVisible(false);

        isLoading = true;
    }

    private void SetPlayerVisible(bool visible)
    {
        SetSpriteEnabled(Player, visible);

        foreach (var child in playerManager.allChildren)
            SetSpriteEnabled(child, visible);
    }

    private static void SetSpriteEnabled(GameObject target, bool enabled)
    {
        if (target.TryGetComponent(out SpriteRenderer spriteRenderer))
            spriteRenderer.enabled = enabled;
    }

    // Por si playerManager.allChildren es un array de Transform/Component en vez de GameObject.
    private static void SetSpriteEnabled(UnityEngine.Component target, bool enabled)
    {
        SetSpriteEnabled(target.gameObject, enabled);
    }

    #endregion

    #region Scene management

    /// <summary>
    /// Cambia de escena con fundido a negro. Si en la escena destino es una UI (isUI),
    /// el jugador queda oculto y isLoading en true.
    /// </summary>
    public void ChangeScene(Vector3 newPosition, string sceneName, bool isUI)
    {
        IEnumerator routine = ChangeSceneRoutine(newPosition, sceneName, isUI);

        if (ScreenFade.Instance != null)
        {
            ScreenFade.Instance.StartTransition(routine);
        }
        else
        {
            Debug.LogWarning("GameManager: no hay ScreenFade; se cambia de escena sin fundido.");
            StartCoroutine(routine);
        }
    }

    // Se ejecuta con la pantalla ya negra, para que el jugador no desaparezca antes del fundido.
    private IEnumerator ChangeSceneRoutine(Vector3 newPosition, string sceneName, bool isUI)
    {
        isLoading = true;
        DesactivatePlayer();

        yield return UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName);

        if (isUI)
            yield break;

        Player.transform.position = newPosition;
        ActivatePlayer();
    }

    #endregion

    public void StartGameplay()
    {
        // The choosen save state is read -!-
        // DayManager starts registering schedule and time -!-
        dm.timeManager.StartDay();
    }
}