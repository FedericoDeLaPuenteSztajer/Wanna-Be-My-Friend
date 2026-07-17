using System.Collections.Generic;
using UnityEngine;

// Contains all the design data of the characters

[CreateAssetMenu(fileName = "new SpriteData", menuName = "Sprite Data")]
public class SpriteData : ScriptableObject
{
    [SerializeField] private int hairID = 0;
    [SerializeField] private int shirtID = 0;
    [SerializeField] private int pantsID = 0;
    [SerializeField] private int shoesID = 0;
    [SerializeField] private string hairColorHEX = "#000000";
    [SerializeField] private string skinColorHEX = "#FFFFFF";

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

    public string HairColorHEX
    {
        get => hairColorHEX;
        //set => hairColorHEX = value;
    }

    public string SkinColorHEX
    {
        get => skinColorHEX;
        //set => skinColorHEX = value;
    }

    public void ChangeAspect(Dictionary<string, int> spritesIDList, Dictionary<string, string> spritesColorList)
    {
        hairID = spritesIDList["hairID"];
        shirtID = spritesIDList["shirtID"];
        pantsID = spritesIDList["pantsID"];
        shoesID = spritesIDList["shoesID"];
        hairColorHEX = spritesColorList["hairColorHEX"];
        skinColorHEX = spritesColorList["skinColorHEX"];
    }
}
