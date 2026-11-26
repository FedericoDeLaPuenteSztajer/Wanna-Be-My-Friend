
using System.Diagnostics;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Image = UnityEngine.UI.Image;

public class ColourPicker : MonoBehaviour, IPointerClickHandler
{
    [Header("Configuration")]
    [SerializeField] public string toModify = "hairColorRGBA";

    public Color output;
    public Image imagenQueCambiara;

    [Header("References")]
    [SerializeField] public CharacterCreation characterCreation;

    private void Start()
    {
        if (characterCreation == null)
            characterCreation = FindObjectOfType<CharacterCreation>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Image imageToPick = GetComponent<Image>();

        if (imageToPick == null || imageToPick.sprite == null)
        {
            Debug.LogWarning(
                "ColourPicker: El objeto no tiene un Image o Sprite válido asignado."
            );
            return;
        }

        output = Pick(eventData.position, imageToPick);

        if (imagenQueCambiara != null)
            imagenQueCambiara.color = output;

        if (characterCreation == null)
            characterCreation = FindObjectOfType<CharacterCreation>();

        if (characterCreation == null)
            return;

        switch (toModify)
        {
            case "hairColorRGBA":
                characterCreation.SetHairColor(output);
                break;

            case "skinColorRGBA":
                characterCreation.SetSkinColor(output);
                break;

            case "shirtColorRGBA":
                characterCreation.SetShirtColor(output);
                break;

            case "pantsColorRGBA":
                characterCreation.SetPantsColor(output);
                break;

            default:
                Debug.LogWarning(
                    "ColourPicker: propiedad de color desconocida: " + toModify
                );
                break;
        }
    }

    private Color Pick(Vector2 screenPoint, Image imageToPick)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            imageToPick.rectTransform,
            screenPoint,
            null,
            out Vector2 localPoint
        );

        Rect r = imageToPick.rectTransform.rect;

        float normalizedX = Mathf.InverseLerp(
            r.xMin, r.xMax, localPoint.x
        );

        float normalizedY = Mathf.InverseLerp(
            r.yMin, r.yMax, localPoint.y
        );

        Texture2D t = imageToPick.sprite.texture;

        if (t == null)
            return Color.white;

        int pixelX = Mathf.Clamp(
            (int)(normalizedX * t.width),
            0,
            t.width - 1
        );

        int pixelY = Mathf.Clamp(
            (int)(normalizedY * t.height),
            0,
            t.height - 1
        );

        return t.GetPixel(pixelX, pixelY);
    }
}
