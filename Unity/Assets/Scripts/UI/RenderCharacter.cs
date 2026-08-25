using System.Collections.Generic;
using UnityEngine;

public class RenderCharacter : MonoBehaviour
{

    [Header("Scriptable Objects")]
    [SerializeField] public SpriteData spriteData;
    [SerializeField] public SpritesDictionary spritesDictionary;

    [Header("Body Parts")]
    [SerializeField] public SpriteRenderer hairRenderer;
    [SerializeField] public SpriteRenderer bodyRenderer;
    [SerializeField] public SpriteRenderer shirtRenderer;
    [SerializeField] public SpriteRenderer pantsRenderer;
    [SerializeField] public SpriteRenderer shoesRenderer;

    public void UpdateAppearance()
    {
        hairRenderer.sprite = spritesDictionary.GetSpriteByID(spriteData.HairID, spritesDictionary.hairs);
        shirtRenderer.sprite = spritesDictionary.GetSpriteByID(spriteData.ShirtID, spritesDictionary.shirts);
        pantsRenderer.sprite = spritesDictionary.GetSpriteByID(spriteData.PantsID, spritesDictionary.pants);
        shoesRenderer.sprite = spritesDictionary.GetSpriteByID(spriteData.ShoesID, spritesDictionary.shoes);
        //
        //Debug.Log("HairColorRGBA: "+ spriteData.HairColorRGBA);
        //Debug.Log("SkinColorRGBA: "+ spriteData.SkinColorRGBA);
        hairRenderer.color = spriteData.HairColorRGBA;
        bodyRenderer.color = spriteData.SkinColorRGBA;

    }

}