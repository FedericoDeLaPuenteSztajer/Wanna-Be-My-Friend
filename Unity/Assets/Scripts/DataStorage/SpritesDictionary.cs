using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "new SpritesDictionary", menuName = "Sprites Dictionary")]
public class SpritesDictionary : ScriptableObject
{
    [SerializeField] private List<SpriteEntry> hairs;
    [SerializeField] private List<SpriteEntry> shirts;
    [SerializeField] private List<SpriteEntry> pants;
    [SerializeField] private List<SpriteEntry> shoes;

    public List<SpriteEntry> Hairs
    {
        get => hairs;
        set => hairs = value;
    }

    public List<SpriteEntry> Shirts
    {
        get => shirts;
        set => shirts = value;
    }

    public List<SpriteEntry> Pants
    {
        get => pants;
        set => pants = value;
    }

    public List<SpriteEntry> Shoes
    {
        get => shoes;
        set => shoes = value;
    }
}

[System.Serializable]
public class SpriteEntry
{
    [SerializeField] public int id;
    [SerializeField] public Sprite sprite;

    public SpriteEntry(int id, Sprite sprite)
    {
        this.id = id;
        this.sprite = sprite;
    }
}
