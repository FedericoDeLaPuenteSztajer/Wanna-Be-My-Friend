using System;
using System.Collections.Generic;
using UnityEngine;

// Contains all the Sprites for characters of the entire game.

[CreateAssetMenu(fileName = "new SpritesDictionary", menuName = "Sprites Dictionary")]
public class SpritesDictionary : ScriptableObject
{
    [SerializeField]
    private List<SpriteEntry> hairs;

    [SerializeField]
    private List<SpriteEntry> shirts;

    [SerializeField]
    private List<SpriteEntry> pants;

    [SerializeField]
    private List<SpriteEntry> shoes;

    public List<SpriteEntry> Hairs
    {
        get => hairs;
        //set => hairs = value;
    }

    public List<SpriteEntry> Shirts
    {
        get => shirts;
        //set => hairs = value;
    }

    public List<SpriteEntry> Pants
    {
        get => pants;
        //set => hairs = value;
    }

    public List<SpriteEntry> Shoes
    {
        get => shoes;
        //set => hairs = value;
    }

    public Sprite GetSpriteByID(int ID, List<SpriteEntry> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i].ID == ID)
            {
                Debug.Log("Hair id: "+list[i].sprite);
                return list[i].sprite;
            }
        }

        return null;
    }
}

[System.Serializable]
public class SpriteEntry
{
    [SerializeField]
    public int ID;

    [SerializeField]
    public Sprite sprite;

    public SpriteEntry(int ID, Sprite sprite)
    {
        this.ID = ID;
        this.sprite = sprite;
    }
}
