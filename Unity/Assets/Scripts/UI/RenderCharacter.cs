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
        //
        Debug.Log("HairColorRGBA: "+ spriteData.HairColorRGBA);//spriteData.SkinColorRGBA
        Debug.Log("SkinColorRGBA: "+ spriteData.SkinColorRGBA);
        hairRenderer.color = spriteData.HairColorRGBA;
        bodyRenderer.color = spriteData.SkinColorRGBA;

    }

}