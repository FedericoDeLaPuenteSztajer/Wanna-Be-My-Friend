using System.Collections.Generic;
using UnityEngine;

// Contains all the design data of the character

[CreateAssetMenu(fileName = "new SpriteData", menuName = "Sprite Data")]
public class SpriteData : ScriptableObject
{
    [SerializeField] private int hairID = 0;
    [SerializeField] private int shirtID = 0;
    [SerializeField] private int pantsID = 0;
    [SerializeField] private int shoesID = 0;
    [SerializeField] private Color hairColorRGBA = new Color(100.100f, 100.0f, 100.0f);
    [SerializeField] private Color skinColorRGBA = new Color(1.0f, 1.0f, 1.0f);

    public int HairID
    {
        get => hairID;
        //set => hairID = value;
    }

    public int ShirtID
    {
        get => shirtID;
        //set => shirtID = value;
    }

    public int PantsID
    {
        get => pantsID;
        //set => pantsID = value;
    }

    public int ShoesID
    {
        get => shoesID;
        //set => shoesID = value;
    }

    public Color HairColorRGBA
    {
        get => hairColorRGBA;
        //set => hairColorRGBA = value;
    }

    public Color SkinColorRGBA
    {
        get => skinColorRGBA;
        //set => skinColorRGBA = value;
    }

    public void ChangeAspect(Dictionary<string, int> spritesIDList, Dictionary<string, Color> spritesColorList)
    {
        hairID = spritesIDList["hairID"];
        shirtID = spritesIDList["shirtID"];
        pantsID = spritesIDList["pantsID"];
        shoesID = spritesIDList["shoesID"];
        hairColorRGBA = spritesColorList["hairColorRGBA"];
        skinColorRGBA = spritesColorList["skinColorRGBA"];
    }
}
