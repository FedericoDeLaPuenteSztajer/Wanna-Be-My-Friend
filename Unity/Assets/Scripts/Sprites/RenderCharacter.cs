using UnityEngine;

public class RenderCharacter : MonoBehaviour
{
    [Header("Scriptable Objects")]
    [SerializeField] public SpriteData spriteData;
    [SerializeField] public SpritesDictionary spritesDictionary;
    //save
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

    [Header("Hair Adjustments")]
    [SerializeField] private HairScale[] hairScales;

    private Vector3 originalHairScale;
    private Vector3 originalHairPosition;

    private CharacterDirection currentDirection = CharacterDirection.Front;

    private void Awake()
    {
        ConfigureSortingOrders();

        if (hairRenderer != null)
        {
            originalHairScale = hairRenderer.transform.localScale;
            originalHairPosition = hairRenderer.transform.localPosition;
        }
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
            Debug.LogError(
                "RenderCharacter: falta asignar SpriteData o SpritesDictionary.",
                this
            );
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

            Vector2 scale = Vector2.one;
            float yOffset = 0f;

            if (hairScales != null &&
                index >= 0 &&
                index < hairScales.Length &&
                hairScales[index] != null)
            {
                scale = hairScales[index].scale;
                yOffset = hairScales[index].yOffset;
            }

            // Aplicar escala individual.
            hairRenderer.transform.localScale = new Vector3(
                originalHairScale.x * scale.x,
                originalHairScale.y * scale.y,
                originalHairScale.z
            );

            // Aplicar posición vertical individual.
            hairRenderer.transform.localPosition = new Vector3(
                originalHairPosition.x,
                originalHairPosition.y + yOffset,
                originalHairPosition.z
            );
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

[System.Serializable]
public class HairScale
{
    public Vector2 scale = Vector2.one;
    public float yOffset = 0f;
}
