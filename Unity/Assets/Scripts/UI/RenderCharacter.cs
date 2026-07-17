using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RenderCharacter : MonoBehaviour
{
    [SerializeField] public SpritesDictionary spritesDictionary;

    public void Render(GameObject character, Transform[] childrenList, SpriteData spriteData)
    {
        ColorUtility.TryParseHtmlString(spriteData.SkinColorHEX, out Color realSkinColor);
        ColorUtility.TryParseHtmlString(spriteData.HairColorHEX, out Color realHairColor);

        //
        character.GetComponent<SpriteRenderer>().color = realSkinColor;

        for (int i = 0; i < childrenList.Length; i++)
        {
            if (childrenList[i].name == "Hair")
            {
                childrenList[i].GetComponent<SpriteRenderer>().color = realHairColor;
                childrenList[i].GetComponent<SpriteRenderer>().sprite = spritesDictionary.GetSpriteEntry(spriteData.HairID, spritesDictionary.Hairs).sprite;
            }
            else if (childrenList[i].name == "Shirt")
            {
                childrenList[i].GetComponent<SpriteRenderer>().sprite = spritesDictionary.GetSpriteEntry(spriteData.ShirtID, spritesDictionary.Shirts).sprite;

            }
            else if (childrenList[i].name == "Pants")
            {
                childrenList[i].GetComponent<SpriteRenderer>().sprite = spritesDictionary.GetSpriteEntry(spriteData.PantsID, spritesDictionary.Pants).sprite;

            }
            else if (childrenList[i].name == "Shoes")
            {
                childrenList[i].GetComponent<SpriteRenderer>().sprite = spritesDictionary.GetSpriteEntry(spriteData.ShoesID, spritesDictionary.Shoes).sprite;

            }
        }
    }
}
