using UnityEngine;

[CreateAssetMenu(fileName = "new PlayerSpriteData", menuName = "Sprite Data")]
public class PlayerSpriteData : ScriptableObject
{
    [Header("Body")]

    public Sprite body;

    [Header("Hair")]

    public Sprite hairFront;
    public Sprite hairBack;

    [Header("Face")]

    public Sprite eyes;
    public Sprite eyebrows;
    public Sprite mouth;

    [Header("Clothes")]

    public Sprite shirt;
    public Sprite pants;
    public Sprite shoes;

    [Header("Accessories")]

    public Sprite glasses;
    public Sprite hat;

    [SerializeField] private string playerHair;
    [SerializeField] private string playerHairColor;
    [SerializeField] string playerSkinColor; 
}