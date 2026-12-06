using System.Collections;
using SocialPoint.Utils;
using UnityEngine;

public class PopUpNewWorld : ViewController
{
	public static bool isActive;

	public UIWidget BackgroundWidget;

	public UILabel LabelSkip;

	public static PopUpNewWorld Create()
	{
		GameObject original = Resources.Load("Popups/PopupNewWorld") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopUpNewWorld component = gameObject.GetComponent<PopUpNewWorld>();
		component.Init();
		return component;
	}

	public override void Init()
	{
		base.Init();
		isActive = true;
		BackgroundWidget.GetComponent<UIButton>().enabled = false;
		StartCoroutine(EnableButton());
	}

	private IEnumerator EnableButton()
	{
		yield return StartCoroutine(CoroutineUtils.WaitForRealSeconds(2f));
		BackgroundWidget.GetComponent<UIButton>().enabled = true;
		LabelSkip.SetKey("tid_tutorial_tap_to_skip");
	}

	public override void Close()
	{
		if (!TutorialManager.Instance.IsTutorialActive())
		{
			SharedDataDragon.Instance.nodeMapPopUpController.ShowPopUpPlay(UserState.Instance.CurrentLevel);
		}
		base.Close();
		UIController.Instance.LockCamera(false);
		UIController.Instance.UnlockCamera(false);
	}

	private void OnDestroy()
	{
		isActive = false;
	}
}
