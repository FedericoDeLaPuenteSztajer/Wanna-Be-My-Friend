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
        hairRenderer.sprite = spritesDictionary.GetSpriteByID(spriteData.hairID, spritesDictionary.hairs);
        shirtRenderer.sprite = spritesDictionary.GetSpriteByID(spriteData.shirtID, spritesDictionary.shirts);
        pantsRenderer.sprite = spritesDictionary.GetSpriteByID(spriteData.pantsID, spritesDictionary.pants);
        shoesRenderer.sprite = spritesDictionary.GetSpriteByID(spriteData.shoesID, spritesDictionary.shoes);
        hairRenderer.color = spriteData.hairColorRGBA;
        bodyRenderer.color = spriteData.skinColorRGBA;

    }

}