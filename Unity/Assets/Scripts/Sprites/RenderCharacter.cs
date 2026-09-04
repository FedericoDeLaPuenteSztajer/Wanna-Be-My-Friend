using System.Collections.Generic;
//using System.Diagnostics;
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
        Debug.Log("Debería pasar aca");
        Debug.Log("Esto: "+ spritesDictionary.GetSpriteByID(spriteData.hairID, spritesDictionary.Hairs));
        Debug.Log("Y esto: " + spritesDictionary.Hairs);
        hairRenderer.sprite = spritesDictionary.GetSpriteByID(spriteData.hairID, spritesDictionary.Hairs);
        shirtRenderer.sprite = spritesDictionary.GetSpriteByID(spriteData.shirtID, spritesDictionary.Shirts);
        pantsRenderer.sprite = spritesDictionary.GetSpriteByID(spriteData.pantsID, spritesDictionary.Pants);
        shoesRenderer.sprite = spritesDictionary.GetSpriteByID(spriteData.shoesID, spritesDictionary.Shoes);
        hairRenderer.color = spriteData.hairColorRGBA;
        bodyRenderer.color = spriteData.skinColorRGBA;
        Debug.Log("Ya paso?");
    }
}