using System.Collections.Generic;
using UnityEngine;

// Contains all the Sprites for characters of the entire game.

[CreateAssetMenu(fileName = "new SpritesDictionary", menuName = "Sprites Dictionary")]
public class SpritesDictionary : ScriptableObject
{
    [field: SerializeField] public List<SpriteEntry> hairs { get; private set; }
    [field: SerializeField] public List<SpriteEntry> shirts { get; private set; }
    [field: SerializeField] public List<SpriteEntry> pants { get; private set; }
    [field: SerializeField] public List<SpriteEntry> shoes { get; private set; }

    public Sprite GetSpriteByID(int ID, List<SpriteEntry> list)
    {
        if (list == null) return null;

        for (int i = 0; i < list.Count; i++)
        {
            if (list[i].ID == ID)
            {
                return list[i].sprite;
            }
        }
        return null;
    }
}

[System.Serializable]
public class SpriteEntry
{
    [SerializeField] public int ID;
    [SerializeField] public Sprite sprite;

    public SpriteEntry(int ID, Sprite sprite)
    {
        this.ID = ID;
        this.sprite = sprite;
    }
}