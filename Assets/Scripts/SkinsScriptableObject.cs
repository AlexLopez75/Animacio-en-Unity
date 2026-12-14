using UnityEngine;

[CreateAssetMenu(fileName = "Skins", menuName = "Scriptable Objects/Skins")]
public class SkinsScriptableObject : ScriptableObject
{
    [SerializeField] public Mesh TopPart;
	[SerializeField] public Mesh LowPart;
}
