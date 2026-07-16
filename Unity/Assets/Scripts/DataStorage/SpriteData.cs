using UnityEngine;

[CreateAssetMenu(fileName = "new SpriteData", menuName = "Sprite Data")]
public class SpriteData : ScriptableObject
{
    [SerializeField] private int hairID = 0;
    [SerializeField] private string hairColorHEX = "#FFFFFF";
    [SerializeField] private string skinColorHEX = "#FFFFFF";
    [SerializeField] private int shirtID = 0;
    [SerializeField] private int pantsID = 0;
    [SerializeField] private int shoesID = 0;

    public int HairID
    {
        get => hairID;
        //set => hairID = value;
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

    public void ChangeAspect(int hairID, string hairColorHEX, string skinColorHEX, int shirtID, int pantsID, int shoesID)
    {
        this.hairID = hairID;
        this.hairColorHEX = hairColorHEX;
        this.skinColorHEX = skinColorHEX;
        this.shirtID = shirtID;
        this.pantsID = pantsID;
        this.shoesID = shoesID;
    }
}
