using UnityEngine;

public class StarsLevel : MonoBehaviour
{
	public int Stars;

	private void Start()
	{
		for (int i = 0; i < base.transform.childCount; i++)
		{
			UISprite component = base.transform.GetChild(i).GetComponent<UISprite>();
			if (i < Stars)
			{
				component.spriteName = "gr-star-big";
			}
			else
			{
				component.spriteName = "gr-star-big-empty";
			}
		}
	}
}
