using UnityEngine;
using static System.Net.Mime.MediaTypeNames;

public class SceneManager : MonoBehaviour
{
    [Header("Script References")]
    [SerializeField] public GameManager gm;

    [Header("Destination")]
    [SerializeField] private float xPlayerPos;
    [SerializeField] private float yPlayerPos;
    [SerializeField] private string sceneName;

    [Header("Scene Settings")]
    [SerializeField] private bool isUI;
    [SerializeField] private bool startsGame;

    [Header("Transition Message")]
    [SerializeField] private string transitionMessage = "";

    private void Start()
    {
        if (gm == null)
            gm = GameManager.instance != null
                ? GameManager.instance
                : FindObjectOfType<GameManager>();
    }

    public void ChangeScene()
    {
        if (gm == null)
            gm = GameManager.instance;

        Debug.Log("SceneManager: gm = " + (gm != null ? gm.name : "NULL"));

        if (sceneName != "none" && gm != null)
        {
            Vector3 newPosition = new Vector3(
                xPlayerPos,
                yPlayerPos,
                -0.1f
            );

            gm.ChangeScene(
                newPosition,
                sceneName,
                isUI,
                startsGame,
                transitionMessage
            );
        }
    }

    public void OnExitClick()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        UnityEngine.Application.Quit();
    }
}
