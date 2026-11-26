using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F9))
        {
            Debug.Log(
                "DEBUG GameManager | isLoading: " + isLoading +
                " | sceneChangeInProgress: " + sceneChangeInProgress +
                " | ScreenFade IsFading: " +
                (ScreenFade.Instance != null && ScreenFade.Instance.IsFading)
            );
        }
    }
    private void RefreshManagerReferences()
    {
        if (playerManager == null)
            playerManager = FindObjectOfType<PlayerManager>();

        if (renderCharacter == null)
            renderCharacter = FindObjectOfType<RenderCharacter>();

        if (dm == null)
            dm = DayManager.instance;

        if (dm != null)
        {
            dm.gm = this;
        }
    }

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

    private bool isInUiScene = true;
    private bool sceneChangeInProgress = false;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        RefreshManagerReferences();
        playerData.ResetDay();
        DesactivatePlayer();
    }

        private void SetPlayerVisible(bool visible)
    {
        if (Player != null)
            SetSpriteEnabled(Player, visible);

        if (playerManager != null && playerManager.allChildren != null)
        {
            foreach (Transform child in playerManager.allChildren)
            {
                if (child != null)
                    SetSpriteEnabled(child, visible);
            }
        }
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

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

    private static void SetSpriteEnabled(GameObject target, bool enabled)
    {
        if (target != null && target.TryGetComponent(out SpriteRenderer sr))
        {
            sr.enabled = enabled;
        }
    }

    private static void SetSpriteEnabled(UnityEngine.Component target, bool enabled)
    {
        if (target != null)
        {
            SetSpriteEnabled(target.gameObject, enabled);
        }
    }

    #endregion

    #region Scene management

    public void ChangeScene(
        Vector3 newPosition,
        string sceneName,
        bool isUI,
        bool startsGame,
        string transitionMessage = null)
    {
        if (sceneChangeInProgress)
            return;

        if (ScreenFade.Instance != null && ScreenFade.Instance.IsFading)
            return;

        sceneChangeInProgress = true;
        isLoading = true;

        if (Player != null &&
            Player.TryGetComponent<Rigidbody2D>(out Rigidbody2D playerRb))
        {
            playerRb.velocity = Vector2.zero;
        }

        IEnumerator routine = ChangeSceneRoutine(
            newPosition,
            sceneName,
            isUI,
            startsGame
        );

        StartCoroutine(ChangeSceneCoroutine(
            isUI,
            routine,
            transitionMessage
        ));
    }


    private IEnumerator ChangeSceneCoroutine(
        bool isUI,
        IEnumerator routine,
        string transitionMessage)
    {
        bool skipFade = isInUiScene && isUI;

        if (!skipFade && ScreenFade.Instance != null)
        {
            if (string.IsNullOrEmpty(transitionMessage))
                ScreenFade.Instance.StartTransition(routine);
            else
                ScreenFade.Instance.StartTransition(routine, transitionMessage);

            yield break;
        }

        // Esperar a que termine carga
        yield return StartCoroutine(routine);

        // transicion sin Fade, libera el bloqueo.
        isLoading = false;
    }


    private IEnumerator ChangeSceneRoutine(
        Vector3 newPosition,
        string sceneName,
        bool isUI,
        bool startsGame)
    {
        UnityEngine.AsyncOperation operation =
            UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName);

        yield return operation;
        RefreshManagerReferences();
        if (!isUI)
        {
            Player.transform.position = newPosition;

            ActivatePlayer(ScreenFade.Instance == null);

            if (startsGame)
                StartGameplay();
        }

        isInUiScene = isUI;
        sceneChangeInProgress = false;

        Debug.Log("Scene " + sceneName + " loaded");
    }

    #endregion

    public void StartGameplay()
    {
        dm.timeManager.StartDay();
        playerData.ResetConversationsList();
    }
}
