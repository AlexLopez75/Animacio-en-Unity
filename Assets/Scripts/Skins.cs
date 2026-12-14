using UnityEngine;

public class Skins : MonoBehaviour
{
	public class Pickup : MonoBehaviour
	{
		public SkinsScriptableObject data;

		public void Update()
		{
		}

		public void Click()
		{
			data.TopPart = GetComponent<Mesh>();
			data.LowPart = GetComponent<Mesh>();
			Instantiate(data.TopPart);
			Instantiate(data.LowPart);
		}
	}
}
