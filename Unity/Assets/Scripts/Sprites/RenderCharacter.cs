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

    [Header("Hair Runtime Adjustments")]
    [SerializeField] private float[] hairScales;
    [SerializeField] private Vector2[] hairPositions;

    private Vector3 originalHairScale;

    private CharacterDirection currentDirection = CharacterDirection.Front;

    private void Awake()
    {
        if (hairRenderer != null)
        {
            originalHairScale = hairRenderer.transform.localScale;
        }
        ConfigureSortingOrders();
    }

    private void ConfigureSortingOrders()
    {
        if (shoesRenderer != null)
            shoesRenderer.sortingOrder = 0;

        if (pantsRenderer != null)
            pantsRenderer.sortingOrder = 1;

        if (bodyRenderer != null)
            bodyRenderer.sortingOrder = 2;

        if (shirtRenderer != null)
            shirtRenderer.sortingOrder = 3;

        if (hairRenderer != null)
            hairRenderer.sortingOrder = 4;
    }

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

            int index = spriteData.hairID - 1;

            float scale = 1f;

            if (hairScales != null && index >= 0 && index < hairScales.Length)
            {
                scale = hairScales[index];
            }

            hairRenderer.transform.localScale = originalHairScale * scale;
        }

        if (shirtRenderer != null)
        {
            shirtRenderer.sprite = spritesDictionary.GetSpriteByID(
                spriteData.shirtID,
                spritesDictionary.Shirts
            );

            shirtRenderer.color = spriteData.shirtColorRGBA;
        }

        if (pantsRenderer != null)
        {
            pantsRenderer.sprite = spritesDictionary.GetSpriteByID(
                spriteData.pantsID,
                spritesDictionary.Pants
            );

            pantsRenderer.color = spriteData.pantsColorRGBA;
        }

        if (shoesRenderer != null)
        {
            shoesRenderer.sprite = spritesDictionary.GetSpriteByID(
                spriteData.shoesID,
                spritesDictionary.Shoes
            );
        }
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
