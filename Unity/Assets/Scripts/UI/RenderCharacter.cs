using System.Collections.Generic;
using UnityEngine;

public class RenderCharacter : MonoBehaviour
{

    [SerializeField] public SpriteData spriteData;
    [SerializeField] public SpritesDictionary spritesDictionary;

    //
    [SerializeField] public SpriteRenderer hairRenderer;
    [SerializeField] public SpriteRenderer bodyRenderer;
    [SerializeField] public SpriteRenderer shirtRenderer;
    [SerializeField] public SpriteRenderer pantsRenderer;
    [SerializeField] public SpriteRenderer shoesRenderer;

    public void UpdateAppearance()
    {
        hairRenderer.sprite = spritesDictionary.GetSpriteByID(spriteData.HairID, spritesDictionary.Hairs);

        shirtRenderer.sprite = spritesDictionary.GetSpriteByID(spriteData.ShirtID, spritesDictionary.Shirts);

        pantsRenderer.sprite = spritesDictionary.GetSpriteByID(spriteData.PantsID, spritesDictionary.Pants);

        shoesRenderer.sprite = spritesDictionary.GetSpriteByID(spriteData.ShoesID, spritesDictionary.Shoes);

        ColorUtility.TryParseHtmlString(
            spriteData.HairColorHEX,
            out Color hairColor);

        ColorUtility.TryParseHtmlString(
            spriteData.SkinColorHEX,
            out Color skinColor);

        hairRenderer.color = hairColor;
        bodyRenderer.color = skinColor;

        Debug.Log("Appareance Updated.");
    }

}