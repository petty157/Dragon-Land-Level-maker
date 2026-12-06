using UnityEngine;

public class CopySkinIcon : MonoBehaviour
{
	private void Start()
	{
		if (GUIMain.Instance != null)
		{
			GetComponent<UITexture>().mainTexture = GUIMain.Instance.dragonBookController.GetComponent<UITexture>().mainTexture;
		}
	}
}
