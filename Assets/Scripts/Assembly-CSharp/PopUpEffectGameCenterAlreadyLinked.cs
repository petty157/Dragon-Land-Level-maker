using SocialPoint.Login;
using UnityEngine;

public class PopUpEffectGameCenterAlreadyLinked : ViewController
{
	public UILabel GameCenterLabel;

	public UILabel GooglePlayLabel;

	public GameObject IOSContainer;

	public GameObject AndroidContainer;

	public static PopUpEffectGameCenterAlreadyLinked Create()
	{
		GameObject original = Resources.Load("Popups/PopupGameCenterAccountAlreadyLinked") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopUpEffectGameCenterAlreadyLinked component = gameObject.GetComponent<PopUpEffectGameCenterAlreadyLinked>();
		component.Init();
		return component;
	}

	public override void Init()
	{
		base.Init();
		if (AndroidContainer != null)
		{
			AndroidContainer.SetActive(true);
		}
		if (GooglePlayLabel != null)
		{
			GooglePlayLabel.SetKey("tid_google_play_popup_account_already_linked", false, PlayerPrefs.GetString(GooglePlayLink.LinkName));
		}
	}
}
