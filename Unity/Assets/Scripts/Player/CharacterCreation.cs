using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Image = UnityEngine.UI.Image;

public class CharacterCreation : MonoBehaviour
{
    [Header("References")]
    public GameManager gm;

    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private string nextSceneName = "GameplaySimulation";

    [Header("Preview Images")]
    [SerializeField] private SpritesDictionary spritesDictionary;

    [SerializeField] private Image previewHair;
    [SerializeField] private Image previewBody;
    [SerializeField] private Image previewShirt;
    [SerializeField] private Image previewPants;
    [SerializeField] private Image previewShoes;

    [Header("Clothes overlay on the body preview")]
    // Se crean solos como hijos de previewBody si no se asignan en el Inspector.
    [SerializeField] private Image previewBodyShirt;
    [SerializeField] private Image previewBodyPants;
    [Header("Hair Preview Scale")]
    [SerializeField] private float[] hairScales;
    [Header("Hair Preview Position")]
    [SerializeField] private Vector2 baseHairPosition = new Vector2(44f, 176.19f);
    [SerializeField] private Vector2[] hairPositions;

    [Header("Preview Direction")]
    [SerializeField]
    private CharacterDirection previewDirection =
        CharacterDirection.Front;

    private const int MAX_NAME_LETTERS = 20;
    private const int MIN_NAME_LETTERS = 2;

    [Header("Selected genre")]
    [SerializeField] private string selectedGenre = "none";
    [Header("Selection Visuals")]
    [SerializeField] private Button[] hairButtons;
    [SerializeField] private Button[] genreButtons;

    [SerializeField] private Color selectedButtonColor = new Color(0.5f, 0.8f, 1f, 1f);
    [SerializeField] private Color normalButtonColor = Color.white;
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

        CreateClothesOverlays();
        UpdatePreview();
        
            Debug.Log(
        "Hair ID: " + spritesIDList["hairID"] +
        " | Sprite asignado: " +
        (previewHair.sprite != null ? previewHair.sprite.name : "NULL")
    );

    }

    // -------------------------
    // GENRE
    // -------------------------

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

        UpdateGenreSelectionVisuals();

        Debug.Log("Género seleccionado: " + selectedGenre);
    }

    // -------------------------
    // HAIR
    // -------------------------

    public void SetHairID(int id)
    {
        Debug.Log("SET HAIR ID EJECUTADO | ID: " + id);

        spritesIDList["hairID"] = id;

        UpdatePreview();
        UpdateHairSelectionVisuals();

        if (previewHair == null || id < 1)
            return;

        int index = id - 1;

        if (previewHair == null)
            return;

        // Restablecer valores antes de aplicar los del nuevo pelo.
        previewHair.rectTransform.localScale = Vector3.one;
        previewHair.rectTransform.anchoredPosition = Vector2.zero;

        // Aplicar escala individual.
        if (hairScales != null && index < hairScales.Length)
        {
            previewHair.rectTransform.localScale =
                Vector3.one * hairScales[index];
        }

        // Posición individual respecto de la posición original.
        if (hairPositions != null && index < hairPositions.Length)
        {
            previewHair.rectTransform.anchoredPosition =
                baseHairPosition + hairPositions[index];
        }
        else
        {
            previewHair.rectTransform.anchoredPosition =
                baseHairPosition;
        }
    }

    //para que no se deseleccionen visualmente los botones
    private void UpdateHairSelectionVisuals() 
    {
        if (hairButtons == null)
            return;

        for (int i = 0; i < hairButtons.Length; i++)
        {
            if (hairButtons[i] == null)
                continue;

            Image buttonImage = hairButtons[i].GetComponent<Image>();

            if (buttonImage != null)
            {
                buttonImage.color =
                    (i + 1 == spritesIDList["hairID"])
                    ? selectedButtonColor
                    : normalButtonColor;
            }
        }
    }

    private void UpdateGenreSelectionVisuals()
    {
        if (genreButtons == null)
            return;

        string[] genres =
        {
        "Masculino",
        "Femenino",
        "Other"
    };

        for (int i = 0; i < genreButtons.Length; i++)
        {
            if (genreButtons[i] == null)
                continue;

            Image buttonImage = genreButtons[i].GetComponent<Image>();

            if (buttonImage != null)
            {
                buttonImage.color =
                    (i < genres.Length && genres[i] == selectedGenre)
                    ? selectedButtonColor
                    : normalButtonColor;
            }
        }
    }

    public void SetHairColor(Color color)
    {
        spritesColorList["hairColorRGBA"] = color;
        UpdatePreviewColors();
    }

    // -------------------------
    // OTHER COLORS
    // -------------------------

    public void SetSkinColor(Color color)
    {
        spritesColorList["skinColorRGBA"] = color;
        UpdatePreviewColors();
    }

    public void SetShirtColor(Color color)
    {
        spritesColorList["shirtColorRGBA"] = color;
        UpdatePreviewColors();
    }

    public void SetPantsColor(Color color)
    {
        spritesColorList["pantsColorRGBA"] = color;
        UpdatePreviewColors();
    }

    // -------------------------
    // PREVIEW
    // -------------------------

    // Crea las capas de camisa y pantalon encima del cuerpo del preview.
    // Ocupan el mismo rectangulo que previewBody, asi que quedan alineadas.
    private void CreateClothesOverlays()
    {
        if (previewBody == null)
            return;

        previewBodyPants = previewBodyPants != null
            ? previewBodyPants
            : CreateOverlay("PreviewBodyPants");

        previewBodyShirt = previewBodyShirt != null
            ? previewBodyShirt
            : CreateOverlay("PreviewBodyShirt");
    }

    private Image CreateOverlay(string objectName)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(Image));
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.SetParent(previewBody.rectTransform, false);
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        Image img = go.GetComponent<Image>();
        img.preserveAspect = previewBody.preserveAspect;
        img.raycastTarget = false;

        // Que el pelo siga dibujandose por encima de la ropa.
        if (previewHair != null && previewHair.transform.parent == previewBody.transform)
            rt.SetSiblingIndex(previewHair.transform.GetSiblingIndex());

        return img;
    }

    public void UpdatePreview()
    {
        if (spritesDictionary == null)
        {
            Debug.LogWarning(
                "CharacterCreation: falta asignar SpritesDictionary."
            );
            return;
        }

        // Hair: usa el sprite correspondiente a la dirección.
        if (previewHair != null)
        {
            Sprite selectedSprite = spritesDictionary.GetSpriteByID(
                spritesIDList["hairID"],
                spritesDictionary.Hairs,
                previewDirection
            );

            Debug.Log(
                "PREVIEW HAIR | " +
                "ID: " + spritesIDList["hairID"] +
                " | Dirección: " + previewDirection +
                " | Sprite encontrado: " +
                (selectedSprite != null ? selectedSprite.name : "NULL") +
                " | Imagen: " + previewHair.name
            );

            previewHair.sprite = selectedSprite;
        }
        else
        {
            Debug.LogWarning("PREVIEW HAIR: previewHair es NULL.");
        }

        // PreviewShirt / PreviewPant (los rectangulos del panel) quedan como muestras de color
        // lisas, igual que antes (antes recibian sprite null porque las listas estaban vacias).
        if (previewShirt != null) previewShirt.sprite = null;
        if (previewPants != null) previewPants.sprite = null;

        // Shirt / Pants: se dibujan sobre el cuerpo (usan el sprite "sprite" del
        // diccionario, que es la version del preview, alineada con Skin_M).
        if (previewBodyShirt != null)
        {
            previewBodyShirt.sprite = spritesDictionary.GetSpriteByID(
                spritesIDList["shirtID"],
                spritesDictionary.Shirts
            );
            previewBodyShirt.enabled = previewBodyShirt.sprite != null;
        }

        if (previewBodyPants != null)
        {
            previewBodyPants.sprite = spritesDictionary.GetSpriteByID(
                spritesIDList["pantsID"],
                spritesDictionary.Pants
            );
            previewBodyPants.enabled = previewBodyPants.sprite != null;
        }

        // Shoes
        if (previewShoes != null)
        {
            previewShoes.sprite = spritesDictionary.GetSpriteByID(
                spritesIDList["shoesID"],
                spritesDictionary.Shoes
            );
        }

        UpdatePreviewColors();
    }

    public void UpdatePreviewColors()
    {
        if (spritesColorList == null)
            return;

        if (previewHair != null)
            previewHair.color = spritesColorList["hairColorRGBA"];

        if (previewBody != null)
            previewBody.color = spritesColorList["skinColorRGBA"];

        if (previewShirt != null)
            previewShirt.color = spritesColorList["shirtColorRGBA"];

        if (previewPants != null)
            previewPants.color = spritesColorList["pantsColorRGBA"];

        if (previewBodyShirt != null)
            previewBodyShirt.color = spritesColorList["shirtColorRGBA"];

        if (previewBodyPants != null)
            previewBodyPants.color = spritesColorList["pantsColorRGBA"];
    }

    public void SetPreviewDirection(CharacterDirection direction)
    {
        previewDirection = direction;
        UpdatePreview();
    }

    // -------------------------
    // CREATE CHARACTER
    // -------------------------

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
            Debug.LogWarning(
                "Seleccioná un género antes de continuar."
            );
            return;
        }

        if (gm == null)
            gm = GameManager.instance != null
                ? GameManager.instance
                : FindObjectOfType<GameManager>();

        if (gm == null)
        {
            Debug.LogError(
                "CharacterCreation: no se encontró GameManager."
            );
            return;
        }

        personalDataList["playerName"] = enteredName;
        personalDataList["playerGenre"] = selectedGenre;

        if (gm.playerData != null)
            gm.playerData.GenerateIdentity(personalDataList);

        if (gm.spriteData != null)
        {
            Debug.Log(
                "[ANTES DE GUARDAR] Hair ID seleccionado: " +
                spritesIDList["hairID"]
            );

            gm.spriteData.ChangeAspect(
                spritesIDList,
                spritesColorList
            );

            Debug.Log(
                "[DESPUÉS DE GUARDAR] Hair ID en SpriteData: " +
                gm.spriteData.hairID
            );
        }
        else
        {
            Debug.LogError("GameManager no tiene SpriteData asignado.");
        }

        gm.ChangeScene(
            new Vector3(0f, 0f, 0f),
            nextSceneName,
            false,
            true
        );
    }
}
