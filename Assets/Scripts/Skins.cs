using UnityEngine;

public class Skins : MonoBehaviour
{
	public SkinsScriptableObject data;

	public void Update()
	{
	}

	public void OnClick()
	{
		data.TopPart = GetComponent<Mesh>();
		data.LowPart = GetComponent<Mesh>();
		Instantiate(data.TopPart);
		Instantiate(data.LowPart);
	}
}
