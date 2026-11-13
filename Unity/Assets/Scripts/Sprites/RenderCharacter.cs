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

    [Header("Body directional sprites")]
    [SerializeField] private Sprite bodyFront;
    [SerializeField] private Sprite bodyBack;
    [SerializeField] private Sprite bodyLeft;
    [SerializeField] private Sprite bodyRight;

    private CharacterDirection currentDirection = CharacterDirection.Front;

    public void UpdateAppearance()
    {
        UpdateAppearance(currentDirection);
    }

    public void UpdateAppearance(CharacterDirection direction)
    {
        currentDirection = direction;

        if (spriteData == null || spritesDictionary == null)
        {
            Debug.LogError("RenderCharacter: falta asignar SpriteData o SpritesDictionary.", this);
            return;
        }

        if (bodyRenderer != null)
        {
            bodyRenderer.sprite = GetBodySprite(direction);
            bodyRenderer.color = spriteData.skinColorRGBA;
        }

        if (hairRenderer != null)
        {
            hairRenderer.sprite = spritesDictionary.GetSpriteByID(
                spriteData.hairID,
                spritesDictionary.Hairs,
                direction
            );

            hairRenderer.color = spriteData.hairColorRGBA;
        }

        if (shirtRenderer != null)
            shirtRenderer.sprite = spritesDictionary.GetSpriteByID(
                spriteData.shirtID,
                spritesDictionary.Shirts
            );

        if (pantsRenderer != null)
            pantsRenderer.sprite = spritesDictionary.GetSpriteByID(
                spriteData.pantsID,
                spritesDictionary.Pants
            );

        if (shoesRenderer != null)
            shoesRenderer.sprite = spritesDictionary.GetSpriteByID(
                spriteData.shoesID,
                spritesDictionary.Shoes
            );

        Debug.Log($"[HOME] Aplicando aspecto al Player. Color de pelo actual: {spriteData.hairColorRGBA}");
    }

    public void ChangeDirection(CharacterDirection direction)
    {
        if (currentDirection == direction)
            return;

        UpdateAppearance(direction);
    }

    private Sprite GetBodySprite(CharacterDirection direction)
    {
        switch (direction)
        {
            case CharacterDirection.Front:
                return bodyFront;

            case CharacterDirection.Back:
                return bodyBack;

            case CharacterDirection.Left:
                return bodyLeft;

            case CharacterDirection.Right:
                return bodyRight;

            default:
                return bodyFront;
        }
    }
}