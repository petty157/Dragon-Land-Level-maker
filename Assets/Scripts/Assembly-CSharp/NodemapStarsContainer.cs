using UnityEngine;

public class NodemapStarsContainer : MonoBehaviour
{
	public int StarsGainedInLevel;

	private void Start()
	{
		for (int i = 0; i < base.transform.childCount; i++)
		{
			UISprite component = base.transform.GetChild(i).GetComponent<UISprite>();
			if (i < StarsGainedInLevel)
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
