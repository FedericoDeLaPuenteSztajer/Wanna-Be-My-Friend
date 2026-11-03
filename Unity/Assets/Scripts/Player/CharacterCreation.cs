using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class CharacterCreation : MonoBehaviour
{
    // References:
    public GameManager gm;

    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private string nextSceneName = "GameplaySimulation"; // Nombre de la escena a la que pasa

    // Constants:
    private const int MAX_NAME_LETTERS = 20;
    private const int MIN_NAME_LETTERS = 2;
    [SerializeField] private List<string> genresList;
    [SerializeField] private List<string> skillsList;

    // Personal Data:
    public Dictionary<string, string> personalDataList;

    // Sprites:
    public Dictionary<string, int> spritesIDList;
    public Dictionary<string, Color> spritesColorList;

    public void Start()
    {
        // Initializing GameManager reference:
        if (gm == null)
            gm = GameManager.instance != null ? GameManager.instance : FindObjectOfType<GameManager>();

        genresList = new List<string>
        {
            "Masculino",
            "Femenino",
            "Other"
        };
        skillsList = new List<string>
        {
            "Amable y Simpatico",
            "Sinceridad Bruta",
            "Mediador Neutro",
            "Amigo Empatico",
            "Cuerpo Atletico",
            "Cerebro Matematico",
            "Fanatico Total",
            "Joven Energico",
            "Mente Optimista",
            "Corazon Aventurero",
            "Favorito del Profesor",
            "Aspecto Llamativo",
            "Mano Amiga"
        };
        personalDataList = new Dictionary<string, string>
        {
            ["playerName"] = "none",
            ["playerGenre"] = "none",
            ["playerSkill"] = "none"
        };
        spritesIDList = new Dictionary<string, int>
        {
            ["hairID"] = 1,
            ["shirtID"] = 0,
            ["pantsID"] = 0,
            ["shoesID"] = 0
        };
        spritesColorList = new Dictionary<string, Color>
        {
            ["hairColorRGBA"] = new Color(0.0f, 0.0f, 0.0f),
            ["skinColorRGBA"] = new Color(0.82f, 0.65f, 0.46f)
        };
    }

    public void NewCharacter()
    {
        Debug.LogError("¡¡¡ NEW CHARACTER SE EJECUTÓ !!!");

        Debug.Log($"[CREACIÓN] Color de pelo guardado: {spritesColorList["hairColorRGBA"]}");
        string enteredName = nameInput != null ? nameInput.text.Trim() : "";

        bool able = enteredName.Length <= MAX_NAME_LETTERS && enteredName.Length >= MIN_NAME_LETTERS;

        if (!able)
        {
            Debug.LogWarning($"El nombre debe tener entre {MIN_NAME_LETTERS} y {MAX_NAME_LETTERS} caracteres.");
            return;
        }

        personalDataList["playerName"] = enteredName;

        if (gm == null)
            gm = GameManager.instance != null ? GameManager.instance : FindObjectOfType<GameManager>();

        if (gm != null)
        {
            if (gm.playerData != null)
                gm.playerData.GenerateIdentity(personalDataList);

            if (gm.spriteData != null)
            {
                Debug.Log($"[CREACIÓN] Colores seleccionados: Pelo={spritesColorList["hairColorRGBA"]}, Piel={spritesColorList["skinColorRGBA"]}");

                gm.spriteData.ChangeAspect(spritesIDList, spritesColorList);

                Debug.Log($"[CREACIÓN] Colores guardados: Pelo={gm.spriteData.hairColorRGBA}, Piel={gm.spriteData.skinColorRGBA}");
            }
            else
            {
                Debug.LogError("[CREACIÓN] GameManager no tiene SpriteData asignado.");
            }

            Debug.Log("Player identity generated.");

       gm.ChangeScene(new Vector3(0f, 0f, 0f), nextSceneName, false);
        }
        else
        {
            Debug.LogError("CharacterCreation: No se encontró la instancia de GameManager.");
        }
    }
}