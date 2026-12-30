using UnityEngine;

[CreateAssetMenu(fileName = "NewSkin", menuName = "Game/Skin")]
public class SkinData : ScriptableObject
{
    public string skinName;
    public Sprite icon;
    public string outfitName;
}

