using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class ColourPicker : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] public string toModify;
    public Color output;
    // Especificamos la librería directamente aquí
    public UnityEngine.UI.Image imagenQueCambiara;

    [SerializeField] public CharacterCreation characterCreation;

    public void OnPointerClick(PointerEventData eventData)
    {
        // Pasamos eventData.position directamente, sin convertirlo con Camera.main.WorldToScreenPoint
        output = Pick(eventData.position, GetComponent<UnityEngine.UI.Image>());

        if (imagenQueCambiara != null)
        {
            imagenQueCambiara.color = output;

            // Assuming it's an spriteColor
            characterCreation.spritesColorList[toModify] = output.ToString();
        }
    }

    Color Pick(Vector2 screenPoint, UnityEngine.UI.Image imageToPick)
    {
        Vector2 localPoint;
        // Pasamos 'null' en lugar de 'Camera.main' porque el Canvas ahora es Overlay
        RectTransformUtility.ScreenPointToLocalPointInRectangle(imageToPick.rectTransform, screenPoint, null, out localPoint);

        Rect r = imageToPick.rectTransform.rect;
        float normalizedX = Mathf.InverseLerp(r.xMin, r.xMax, localPoint.x);
        float normalizedY = Mathf.InverseLerp(r.yMin, r.yMax, localPoint.y);

        Texture2D t = imageToPick.sprite.texture;

        int pixelX = Mathf.Clamp((int)(normalizedX * t.width), 0, t.width - 1);
        int pixelY = Mathf.Clamp((int)(normalizedY * t.height), 0, t.height - 1);

        return t.GetPixel(pixelX, pixelY);
    }
}