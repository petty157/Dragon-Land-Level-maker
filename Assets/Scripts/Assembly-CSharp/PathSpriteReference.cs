using System.Collections;
using UnityEngine;

public class PathSpriteReference : MonoBehaviour
{
	public GameObject[] sprites;

	public void DrawPath()
	{
		for (int i = 0; i < sprites.Length; i++)
		{
			UISprite component = sprites[i].GetComponent<UISprite>();
			if (component != null)
			{
				component.fillAmount = 1f;
			}
		}
		for (int j = 0; j < sprites.Length; j++)
		{
			PathSpriteReference component2 = sprites[j].GetComponent<PathSpriteReference>();
			if (component2 != null)
			{
				component2.DrawPath();
			}
		}
	}

	public void AnimatePath()
	{
		if (sprites != null && sprites.Length != 0)
		{
			Hashtable args = iTween.Hash("from", 0f, "to", 1f, "time", 1f, "onupdate", "OnUpdateFillAmount", "easeType", "linear", "ignoretimescale", true, "oncomplete", "OnAnimatePathReferences", "oncompletetarget", base.gameObject);
			iTween.ValueTo(base.gameObject, args);
		}
	}

	private void OnUpdateFillAmount(float fillAmount)
	{
		for (int i = 0; i < sprites.Length; i++)
		{
			UISprite component = sprites[i].GetComponent<UISprite>();
			if (component != null)
			{
				component.fillAmount = fillAmount;
			}
		}
	}

	private void OnAnimatePathReferences()
	{
		for (int i = 0; i < sprites.Length; i++)
		{
			PathSpriteReference component = sprites[i].GetComponent<PathSpriteReference>();
			if (component != null)
			{
				component.AnimatePath();
			}
		}
	}
}
