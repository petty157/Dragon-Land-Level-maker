using SocialPoint.Login;
using UnityEngine;

public class PopUpEffectGameCenter : ViewController
{
	public UILabel GameCenterLabel;

	public UILabel GooglePlayLabel;

	public GameObject CloseButton;

	public GameObject AcceptButton;

	public GameObject DeclineButton;

	public GameObject IOSContainer;

	public GameObject AndroidContainer;

	private bool _useExternalPlatforn;

	public override bool CanBeClosed()
	{
		return CloseButton.activeSelf;
	}

	public static PopUpEffectGameCenter Create()
	{
		GameObject original = Resources.Load("Popups/PopupGameCenterAccount") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopUpEffectGameCenter component = gameObject.GetComponent<PopUpEffectGameCenter>();
		component.Init();
		return component;
	}

	public override void Init()
	{
		ProxyPadController.Instance.PadNavigation.LoadPopUp(KScreenNavigationUI.kPopUpGameCenter);
		if (AndroidContainer != null)
		{
			AndroidContainer.SetActive(true);
		}
		base.Init();
	}

	public void SetExternalPlatformMessage(string key, bool enableButtons = true)
	{
		if (GooglePlayLabel != null)
		{
			GooglePlayLabel.SetKey(key, false, PlayerPrefs.GetString(HttpConnectionManager.CreateLinkNameKey(GooglePlayLink.LinkName)));
		}
		if (CloseButton != null)
		{
			CloseButton.SetActive(enableButtons);
		}
		if (AcceptButton != null)
		{
			AcceptButton.SetActive(enableButtons);
		}
		if (DeclineButton != null)
		{
			DeclineButton.SetActive(enableButtons);
		}
	}

	public void OnUseGameCenter()
	{
		if (TutorialManager.Instance.IsTutorialActive())
		{
			TutorialManager.Instance.DestroyTutorial();
		}
		_useExternalPlatforn = true;
		ExternalPlatformPopupManager.Instance.UseExternalPlatform(_useExternalPlatforn);
		SetExternalPlatformMessage("tid_google_play_loading", false);
		ServiceLocator.Instance.AppEvents.RegisterGameWasLoaded(50000, OnGameWasLoaded);
		Time.timeScale = 1f;
	}

	private void OnGameWasLoaded()
	{
		ServiceLocator.Instance.AppEvents.UnregisterGameWasLoaded(OnGameWasLoaded);
		OnClose();
	}

	public void OnClosePopupButton()
	{
		OnClose();
	}

	public override void OnClose()
	{
		if (!_useExternalPlatforn)
		{
			ExternalPlatformPopupManager.Instance.UseExternalPlatform(_useExternalPlatforn);
		}
		ProxyPadController.Instance.PadNavigation.UnLoadPopUp();
		base.OnClose();
	}
}
