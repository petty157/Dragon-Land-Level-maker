using UnityEngine;

public class PopUpEffectSettings : ViewController
{
	public UILabel _userIDLabel;

	public UILabel _versionLabel;

	public UILabel languagePopupLabel;

	public DropDownScroll DropDown;

	public UIWidget ContainerGameCenter;

	public UIWidget ContainerGooglePlay;

	public UILabel LoginLabel;

	public UIButton AchievementButton;

	public UISprite spriteGoogle;

	private bool _connectedGooglePlay = true;

	public static PopUpEffectSettings Create()
	{
		GameObject original = Resources.Load("Popups/PopUpSettings") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopUpEffectSettings component = gameObject.GetComponent<PopUpEffectSettings>();
		component.Init();
		return component;
	}

	public override void Init()
	{
		base.Init();
		ContainerGameCenter.gameObject.SetActive(false);
		ContainerGooglePlay.gameObject.SetActive(true);
	}

	private void OnDestroy()
	{
		ServiceLocator.Instance.LocalizationManager.LanguageFinishedChangingEvent -= ChangeLanguageFinished;
	}

	private void ChangeLanguageFinished()
	{
		languagePopupLabel.SetKey(ServiceLocator.Instance.LocalizationManager.GetCurrentLanguageLocalized());
	}

	private void Start()
	{
		ReignitedBootstrap.AttachSettingsHost(base.gameObject);
		ServiceLocator.Instance.LocalizationManager.LanguageFinishedChangingEvent += ChangeLanguageFinished;
		ChangeLanguageFinished();
		_userIDLabel.SetKey("tid_app_user_id", false, HttpConnectionManager.Instance.UserId.ToString());
		if (GlobalAppData.DeviceInfo != null && GlobalAppData.DeviceInfo.AppInfo != null)
		{
			_versionLabel.SetKey("tid_app_version_id", false, GlobalAppData.DeviceInfo.AppInfo.ShortVersion);
		}
		_connectedGooglePlay = HttpConnectionManager.Instance.GooglePlayIsConnected();
		CheckButtonAchievement();
	}

	public void ChangeLanguage(ContainerDropDown container)
	{
		if (container != null)
		{
			ServiceLocator.Instance.LocalizationManager.ChangeLanguage(container.Key);
		}
		CloseLanguagesPopup();
	}

	public void relinkToGameCenter()
	{
	}

	private void ShowLanguages()
	{
		if (DropDown != null)
		{
			DropDown.CreateChilds();
		}
		languagePopupLabel.SetKey(ServiceLocator.Instance.LocalizationManager.GetCurrentLanguageLocalized());
	}

	public void ShowLanguagesPopup()
	{
		DropDown.gameObject.SetActive(true);
		ShowLanguages();
	}

	public void CloseLanguagesPopup()
	{
		DropDown.DestroyDropDownObjects();
		DropDown.gameObject.SetActive(false);
	}

	public void OnVisitUs()
	{
		Application.OpenURL(GameData.Instance.GetViralityGlobalByKey("facebook_site", string.Empty).AsString);
	}

	public void OnFollowUs()
	{
		Application.OpenURL(GameData.Instance.GetViralityGlobalByKey("twitter_site", string.Empty).AsString);
	}

	public void Login()
	{
		EventTrackerHelper.LinkExternalPlatform("settings_popup", "google_play");
		HttpConnectionManager.Instance.LoginGooglePlay();
	}

	private void CheckButtonAchievement()
	{
		if (HttpConnectionManager.Instance.GooglePlayIsConnected())
		{
			AchievementButton.defaultColor = Color.white;
			AchievementButton.disabledColor = Color.white;
			AchievementButton.pressed = Color.white;
			AchievementButton.GetComponent<Collider>().enabled = true;
			UIButton componentInParent = LoginLabel.GetComponentInParent<UIButton>();
			componentInParent.defaultColor = Color.red;
			componentInParent.pressed = componentInParent.defaultColor;
			componentInParent.hover = componentInParent.pressed;
		}
		else
		{
			LoginLabel.SetKey("tid_google_play_log_in");
			AchievementButton.defaultColor = Color.gray;
			AchievementButton.disabledColor = Color.gray;
			AchievementButton.pressed = Color.gray;
			AchievementButton.GetComponent<Collider>().enabled = false;
			UIButton componentInParent2 = LoginLabel.GetComponentInParent<UIButton>();
			componentInParent2.defaultColor = new Color(0.69803923f, 0.8862745f, 0.2509804f);
			componentInParent2.pressed = componentInParent2.defaultColor;
			componentInParent2.hover = componentInParent2.pressed;
		}
	}

	private void Update()
	{
		if (HttpConnectionManager.Instance.GooglePlayIsConnected() && !_connectedGooglePlay)
		{
			LoginLabel.SetKey("tid_google_play_log_out");
			AchievementButton.defaultColor = Color.white;
			AchievementButton.disabledColor = Color.white;
			AchievementButton.pressed = Color.white;
			AchievementButton.GetComponent<Collider>().enabled = true;
			UIButton componentInParent = LoginLabel.GetComponentInParent<UIButton>();
			componentInParent.defaultColor = Color.red;
			componentInParent.pressed = componentInParent.defaultColor;
			componentInParent.hover = componentInParent.pressed;
			_connectedGooglePlay = true;
		}
		else if (!HttpConnectionManager.Instance.GooglePlayIsConnected() && _connectedGooglePlay)
		{
			_connectedGooglePlay = false;
			LoginLabel.SetKey("tid_google_play_log_in");
			AchievementButton.defaultColor = Color.gray;
			AchievementButton.disabledColor = Color.gray;
			AchievementButton.pressed = Color.gray;
			AchievementButton.GetComponent<Collider>().enabled = false;
			UIButton componentInParent2 = LoginLabel.GetComponentInParent<UIButton>();
			componentInParent2.defaultColor = new Color(0.69803923f, 0.8862745f, 0.2509804f);
			componentInParent2.pressed = componentInParent2.defaultColor;
			componentInParent2.hover = componentInParent2.pressed;
		}
	}

	public void ShowAchievements()
	{
		HttpConnectionManager.Instance.ShowAchievements();
	}

	public void OpenFaq()
	{
	}

	public void OnPrivacyPolicy()
	{
		string asString = GameData.Instance.GetGlobalByKey("privacy_policy_url", "https://www.take2games.com/privacy/").AsString;
		Application.OpenURL(asString);
	}

	public void OnTermsOfService()
	{
		string asString = GameData.Instance.GetGlobalByKey("terms_of_service_url", "https://www.take2games.com/legal/").AsString;
		Application.OpenURL(asString);
	}
}
