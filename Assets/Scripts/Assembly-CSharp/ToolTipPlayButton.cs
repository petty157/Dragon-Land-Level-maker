using UnityEngine;

public class ToolTipPlayButton : MonoBehaviour
{
	public UISprite background;

	public UILabel label;

	private void Start()
	{
	}

	public void setText(string text)
	{
		label.text = text;
	}

	public void show()
	{
		base.gameObject.SetActive(true);
	}

	public void hide()
	{
		base.gameObject.SetActive(false);
	}
}
