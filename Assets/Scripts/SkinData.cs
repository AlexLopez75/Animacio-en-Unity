using UnityEngine;

[CreateAssetMenu(fileName = "NewSkin", menuName = "Game/Skin")]
public class SkinData : ScriptableObject
{
    public string skinName;
    public Texture2D icon;
    public string outfitName;
}

