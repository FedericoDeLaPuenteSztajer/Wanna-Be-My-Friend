using System.Collections.Generic;
using UnityEngine;

// Contains all the design data of the character

[CreateAssetMenu(fileName = "new SpriteData", menuName = "Sprite Data")]
public class SpriteData : ScriptableObject 
{
    [SerializeField] public int hairID {get; private set;} = 0;
    [SerializeField] public int shirtID {get; private set;} = 0;
    [SerializeField] public int pantsID {get; private set;} = 0;
    [SerializeField] public int shoesID {get; private set;} = 0;
    [SerializeField] public Color hairColorRGBA {get; private set;} = new Color(100.100f, 100.0f, 100.0f);
    [SerializeField] public Color skinColorRGBA {get; private set;} = new Color(1.0f, 1.0f, 1.0f);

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
