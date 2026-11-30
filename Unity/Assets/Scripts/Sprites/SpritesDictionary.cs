using System;
using System.Collections.Generic;
using UnityEngine;

// Contains all the Sprites for characters of the entire game.

public enum CharacterDirection
{
    Front,
    Back,
    Left,
    Right
}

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
        SpriteEntry entry = GetEntryByID(ID, list);
        return entry != null ? entry.sprite : null;
    }

    public Sprite GetSpriteByID(
        int id,
        List<SpriteEntry> list,
        CharacterDirection direction)
    {
        SpriteEntry entry = GetEntryByID(id, list);

        return entry != null ? entry.GetSprite(direction) : null;
    }

    private SpriteEntry GetEntryByID(int id, List<SpriteEntry> list)
    {
        if (list == null)
            return null;

        foreach (SpriteEntry entry in list)
        {
            if (entry != null && entry.ID == id)
                return entry;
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

    [Header("Directional sprites")]
    [SerializeField]
    public Sprite front;

    [SerializeField]
    public Sprite back;

    [SerializeField]
    public Sprite left;

    [SerializeField]
    public Sprite right;

    public SpriteEntry(int ID, Sprite sprite)
    {
        this.ID = ID;
        this.sprite = sprite;
    }

    public Sprite GetSprite(CharacterDirection direction)
    {
        Sprite directionalSprite = null;

        switch (direction)
        {
            case CharacterDirection.Front:
                directionalSprite = front;
                break;

            case CharacterDirection.Back:
                directionalSprite = back;
                break;

            case CharacterDirection.Left:
                directionalSprite = left;
                break;

            case CharacterDirection.Right:
                directionalSprite = right;
                break;
        }

        return directionalSprite != null ? directionalSprite : sprite;
    }
}