using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CharacterCreation : MonoBehaviour
{
    [Header("References")]
    public GameManager gm;

    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private string nextSceneName = "GameplaySimulation";

    private const int MAX_NAME_LETTERS = 20;
    private const int MIN_NAME_LETTERS = 2;

    [Header("Selected genre")]
    [SerializeField] private string selectedGenre = "none";

    public Dictionary<string, string> personalDataList;
    public Dictionary<string, int> spritesIDList;
    public Dictionary<string, Color> spritesColorList;

    private void Start()
    {
        if (gm == null)
            gm = GameManager.instance != null
                ? GameManager.instance
                : FindObjectOfType<GameManager>();

        personalDataList = new Dictionary<string, string>
        {
            ["playerName"] = "none",
            ["playerGenre"] = selectedGenre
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
            ["hairColorRGBA"] = Color.black,
            ["skinColorRGBA"] = new Color(0.82f, 0.65f, 0.46f),
            ["shirtColorRGBA"] = Color.white,
            ["pantsColorRGBA"] = Color.white
        };
    }

    public void SelectGenre(string genre)
    {
        if (genre != "Masculino" &&
            genre != "Femenino" &&
            genre != "Other")
        {
            Debug.LogWarning("CharacterCreation: género no válido.");
            return;
        }

        selectedGenre = genre;
        personalDataList["playerGenre"] = selectedGenre;

        Debug.Log("Género seleccionado: " + selectedGenre);
    }

    public void SetHairID(int id)
    {
        spritesIDList["hairID"] = id;
    }

    public void SetHairColor(Color color)
    {
        spritesColorList["hairColorRGBA"] = color;
    }

    public void SetShirtColor(Color color)
    {
        spritesColorList["shirtColorRGBA"] = color;
    }

    public void SetPantsColor(Color color)
    {
        spritesColorList["pantsColorRGBA"] = color;
    }

    public void NewCharacter()
    {
        string enteredName = nameInput != null
            ? nameInput.text.Trim()
            : "";

        bool validName =
            enteredName.Length >= MIN_NAME_LETTERS &&
            enteredName.Length <= MAX_NAME_LETTERS;

        if (!validName)
        {
            Debug.LogWarning(
                $"El nombre debe tener entre {MIN_NAME_LETTERS} y {MAX_NAME_LETTERS} caracteres."
            );
            return;
        }

        if (selectedGenre == "none")
        {
            Debug.LogWarning("Seleccioná un género antes de continuar.");
            return;
        }

        if (gm == null)
            gm = GameManager.instance != null
                ? GameManager.instance
                : FindObjectOfType<GameManager>();

        if (gm == null)
        {
            Debug.LogError("CharacterCreation: no se encontró GameManager.");
            return;
        }

        personalDataList["playerName"] = enteredName;
        personalDataList["playerGenre"] = selectedGenre;

        if (gm.playerData != null)
            gm.playerData.GenerateIdentity(personalDataList);

        if (gm.spriteData != null)
            gm.spriteData.ChangeAspect(spritesIDList, spritesColorList);

        gm.ChangeScene(
            new Vector3(0f, 0f, 0f),
            nextSceneName,
            false,
            true
        );
    }
}
