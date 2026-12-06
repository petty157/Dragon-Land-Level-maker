using UnityEngine;

public class HighScoreStartScreenController : MonoBehaviour
{
	public UIRoot root;

	public UISprite SpritePanel1;

	public TweenPosition TweenPosition1;

	public UISprite SpritePanel2;

	public TweenPosition TweenPosition2;

	public UISprite SpritePanel3;

	public TweenPosition TweenPosition3;

	public GUIGoals.Direction PanelDirection1;

	public GUIGoals.Direction PanelDirection2;

	public GUIGoals.Direction PanelDirection3;

	private int _screenWidth;

	private void Start()
	{
		float num = (float)root.activeHeight / (float)ScreenResolution.Instance.GetScreenResolutionHeight;
		_screenWidth = Mathf.CeilToInt((float)ScreenResolution.Instance.GetScreenResolutionWidth * num);
		AnimateIntro();
	}

	private void AnimateIntro()
	{
		SpritePanel1.transform.position = new Vector3(SpritePanel1.transform.position.x, (float)SpritePanel1.height * 0.5f, SpritePanel1.transform.position.z);
		TweenPosition1.from.y = SpritePanel1.height;
		TweenPosition1.to.y = SpritePanel1.height;
		SpritePanel1.width = _screenWidth + 20;
		SpritePanel2.transform.position = new Vector3(SpritePanel2.transform.position.x, 0f, SpritePanel2.transform.position.z);
		TweenPosition2.from.y = 0f;
		TweenPosition2.to.y = 0f;
		SpritePanel2.width = _screenWidth + 20;
		SpritePanel3.transform.position = new Vector3(SpritePanel3.transform.position.x, (float)(-SpritePanel2.height) * 0.5f, SpritePanel2.transform.position.z);
		TweenPosition3.from.y = -SpritePanel2.height;
		TweenPosition3.to.y = -SpritePanel2.height;
		SpritePanel3.width = _screenWidth + 20;
		TweenPosition1.enabled = true;
		TweenPosition2.enabled = true;
		TweenPosition3.enabled = true;
	}
}
