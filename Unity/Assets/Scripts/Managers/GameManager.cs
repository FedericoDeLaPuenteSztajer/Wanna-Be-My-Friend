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

    private bool isInUiScene = true; // el juego arranca en un menú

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
        Debug.Log($"[GAME MANAGER] Pelo antes de actualizar: {spriteData.hairColorRGBA}");
        Debug.Log($"[GAME MANAGER] Piel antes de actualizar: {spriteData.skinColorRGBA}");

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
    private static void SetSpriteEnabled(Component target, bool enabled)
    {
        SetSpriteEnabled(target.gameObject, enabled);
    }

    #endregion

    #region Scene management

    public void ChangeScene(Vector3 newPosition, string sceneName, bool isUI)
    {
        IEnumerator routine = ChangeSceneRoutine(newPosition, sceneName, isUI);

        // Entre dos escenas de UI no hace falta fundido.
        bool skipFade = isInUiScene && isUI;

        if (!skipFade && ScreenFade.Instance != null)
        {
            ScreenFade.Instance.StartTransition(routine);
            return;
        }

        if (!skipFade)
            Debug.LogWarning("GameManager: no hay ScreenFade; se cambia de escena sin fundido.");

        StartCoroutine(routine);
    }

    private IEnumerator ChangeSceneRoutine(Vector3 newPosition, string sceneName, bool isUI)
    {
        // Makes the scene change asynchronous
        AsyncOperation operation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName);
        yield return operation;

        // Reactivates Player
        if (!isUI)
        {
            ActivatePlayer();
            isLoading = false;
            Player.transform.position = newPosition;
        }

        Debug.Log("Scene " + sceneName + " loaded");
    }

    #endregion

    public void StartGameplay()
    {
        // The choosen save state is read -!-
        // DayManager starts registering schedule and time -!-
        dm.timeManager.StartDay();
    }
}