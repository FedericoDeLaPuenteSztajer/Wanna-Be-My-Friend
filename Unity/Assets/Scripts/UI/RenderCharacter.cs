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

    private void Start()
    {
        UpdateAppearance();
    }

    private void OnEnable()
    {
        UpdateAppearance();
    }
    //public void UpdateAppearance()
    //{
    //    hairRenderer.sprite = spritesDictionary.GetSpriteByID(spriteData.hairID, spritesDictionary.hairs);
    //    shirtRenderer.sprite = spritesDictionary.GetSpriteByID(spriteData.shirtID, spritesDictionary.shirts);
    //    pantsRenderer.sprite = spritesDictionary.GetSpriteByID(spriteData.pantsID, spritesDictionary.pants);
    //    shoesRenderer.sprite = spritesDictionary.GetSpriteByID(spriteData.shoesID, spritesDictionary.shoes);
    //    hairRenderer.color = spriteData.hairColorRGBA;
    //    bodyRenderer.color = spriteData.skinColorRGBA;

    //}
    public void UpdateAppearance()
{
    if (spriteData == null || spritesDictionary == null) return;

    // IMPRIME EN CONSOLA LOS DATOS QUE LLEGAN
    Debug.Log($"[RenderCharacter] Cargando HairID: {spriteData.hairID}, HairColor: {spriteData.hairColorRGBA}");

    hairRenderer.sprite = spritesDictionary.GetSpriteByID(spriteData.hairID, spritesDictionary.hairs);
    shirtRenderer.sprite = spritesDictionary.GetSpriteByID(spriteData.shirtID, spritesDictionary.shirts);
    pantsRenderer.sprite = spritesDictionary.GetSpriteByID(spriteData.pantsID, spritesDictionary.pants);
    shoesRenderer.sprite = spritesDictionary.GetSpriteByID(spriteData.shoesID, spritesDictionary.shoes);    
    hairRenderer.color = spriteData.hairColorRGBA;
    bodyRenderer.color = spriteData.skinColorRGBA;
}
    
}