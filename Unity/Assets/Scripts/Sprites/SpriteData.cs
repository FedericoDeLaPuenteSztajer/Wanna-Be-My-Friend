using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "new SpriteData", menuName = "Sprite Data")]
public class SpriteData : ScriptableObject
{
    [field: Header("Sprite IDs")]
    [field: SerializeField] public int hairID { get; private set; } = 1;

    [field: SerializeField] public int shirtID { get; private set; } = 0;
    [field: SerializeField] public int pantsID { get; private set; } = 0;
    [field: SerializeField] public int shoesID { get; private set; } = 0;

    [field: Header("Colors")]
    [field: SerializeField] public Color hairColorRGBA { get; private set; } = Color.black;

    [field: SerializeField]
    public Color skinColorRGBA { get; private set; }
        = new Color(0.82f, 0.65f, 0.46f);

    [field: SerializeField] public Color shirtColorRGBA { get; private set; } = Color.white;
    [field: SerializeField] public Color pantsColorRGBA { get; private set; } = Color.white;

    public void ChangeAspect(
        Dictionary<string, int> spritesIDList,
        Dictionary<string, Color> spritesColorList)
    {
        if (spritesIDList != null)
        {
            if (spritesIDList.TryGetValue("hairID", out int newHairID))
                hairID = newHairID;

            if (spritesIDList.TryGetValue("shirtID", out int newShirtID))
                shirtID = newShirtID;

            if (spritesIDList.TryGetValue("pantsID", out int newPantsID))
                pantsID = newPantsID;

            if (spritesIDList.TryGetValue("shoesID", out int newShoesID))
                shoesID = newShoesID;
        }

        if (spritesColorList != null)
        {
            if (spritesColorList.TryGetValue("hairColorRGBA", out Color newHairColor))
                hairColorRGBA = newHairColor;

            if (spritesColorList.TryGetValue("skinColorRGBA", out Color newSkinColor))
                skinColorRGBA = newSkinColor;

            if (spritesColorList.TryGetValue("shirtColorRGBA", out Color newShirtColor))
                shirtColorRGBA = newShirtColor;

            if (spritesColorList.TryGetValue("pantsColorRGBA", out Color newPantsColor))
                pantsColorRGBA = newPantsColor;
        }

        Debug.Log("[SPRITE DATA] Apariencia actualizada.");
    }
}
