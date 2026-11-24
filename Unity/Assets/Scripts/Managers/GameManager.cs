using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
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

    private bool isInUiScene = true; // el juego arranca en un menu
    private bool sceneChangeInProgress = false;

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

    public void ActivatePlayer(bool unlockMovement = true)
    {
        SetPlayerVisible(true);

        renderCharacter.UpdateAppearance();

        dm.timeManager.ResumeTime();

        if (unlockMovement)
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

    public void ChangeScene(Vector3 newPosition, string sceneName, bool isUI, bool startsGame)
    {
        if (sceneChangeInProgress) // Evita iniciar varias transiciones simultáneas.
            return;

        if (ScreenFade.Instance != null && ScreenFade.Instance.IsFading)
            return;

        sceneChangeInProgress = true;
        
        isLoading = true; // Bloquea el movimiento inmediatamente.

        if (Player != null && Player.TryGetComponent<Rigidbody2D>(out Rigidbody2D playerRb))
        {
            playerRb.velocity = Vector2.zero;
        }

        IEnumerator routine = ChangeSceneRoutine(newPosition, sceneName, isUI, startsGame);

        StartCoroutine(ChangeSceneCoroutine(isUI, routine));
    }

    private IEnumerator ChangeSceneCoroutine(bool isUI, IEnumerator routine)
    {
        // Entre dos escenas de UI no hace falta fundido.
        bool skipFade = isInUiScene && isUI;

        if (!skipFade && ScreenFade.Instance != null)
        {
            ScreenFade.Instance.StartTransition(routine);
            yield break;
        }

        //if (!skipFade) no hay ScreenFade; se cambia de escena sin fundido.

        StartCoroutine(routine);
        yield break;
    }

    private IEnumerator ChangeSceneRoutine(Vector3 newPosition, string sceneName, bool isUI, bool startsGame)
    {
        // Makes the scene change asynchronous
        UnityEngine.AsyncOperation operation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName);
        yield return operation;

        // Reactivates Player
        if (!isUI)
        {
            // posicionamiento del jugador.
            Player.transform.position = newPosition;

            // se hace visible y habilitamos el movimiento.
            ActivatePlayer(ScreenFade.Instance == null);

            if (startsGame)
            {
                StartGameplay();
            }
        }

        sceneChangeInProgress = false;

        UnityEngine.Debug.Log("Scene " + sceneName + " loaded");
    }

    #endregion

    public void StartGameplay()
    {
        // The choosen save state is read -!-
        // DayManager starts registering schedule and time -!-
        dm.timeManager.StartDay();
        playerData.ResetConversationsList();
    }
}