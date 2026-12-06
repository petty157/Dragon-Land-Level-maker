using System.Collections;
using DarkTonic.MasterAudio;
using SocialPoint.Attributes;
using UnityEngine;

public class GUIStart : MonoBehaviour
{
	private const string GoToEpisodesDirectlyGlobal = "start_directly_to_episodes";

	private static readonly int kFirstLevel = 1;

	public GameObject Loading;

	public UILabel loadingLabel;

	private bool _canStart;

	private bool _enableTouches = true;

	private bool _noConnectionPopupShown;

	private void Awake()
	{
#if UNITY_EDITOR
		// Direct Play jumps to GUIMicroSeriesScene — disable StartScene tap-to-InitScreen flow.
		if (DL_LevelMakerNativeSession.Active)
		{
			enabled = false;
			if (Loading != null) Loading.SetActive(false);
			return;
		}
#endif
		HttpConnectionManager.Instance.LoginErrorResponseEvent += OnLoginErrorResponse;
		ServiceLocator.Instance.AppEvents.RegisterGameWasLoaded(-10000, OnGameWasLoaded);
	}

	private void Start()
	{
#if UNITY_EDITOR
		if (DL_LevelMakerNativeSession.Active) return;
#endif
		if (Loading != null)
		{
			Loading.SetActive(true);
		}
		if (HttpConnectionManager.Instance != null && HttpConnectionManager.Instance.TroubleLogin)
		{
			ShowUnableToStartPopup();
		}
		else
		{
			StartCoroutine(ShowNoConnectionAfter(HttpConnectionManager.Instance.SPLogin.Timeout));
		}
		MasterAudio.PlaySoundAndForget("GameStart");
		ProxyPadController.Instance.PadControlManager.EnableTouchesPad(false);
	}

	private void Update()
	{
		if (_canStart && HttpConnectionManager.Instance.ShouldNotShowPopup())
		{
			if (_noConnectionPopupShown)
			{
				HideUnableToStartPopup();
			}
			else
			{
				FirstClick();
			}
		}
	}

	private void UpdateToNewVersion()
	{
		Caching.CleanCache();
		PersistentAudioSettings.MixerVolume = 1f;
		PersistentAudioSettings.MusicVolume = 1f;
		PlayerPrefs.SetString(ServiceLocator.PlayerPrefVersionKey, GlobalAppData.Version);
		PlayerPrefs.Save();
	}

	public void FirstClick()
	{
		if (_enableTouches)
		{
			_enableTouches = false;
			EventTrackerHelper.LoginStep("1004");
			StopAllCoroutines();
			if (GameData.Instance.GetGlobalByKey("start_directly_to_episodes") != null && GameData.Instance.GetGlobalByKey("start_directly_to_episodes").AsBool && UserState.Instance.MaxLevelReachedAnyEpisode > 1)
			{
				string maxPlayableCampaignIdForMode = UserState.Instance.GetMaxPlayableCampaignIdForMode(GAMEMODE.EPISODE);
				GameData.Instance.GameMode = GAMEMODE.EPISODE;
				GameData.Instance.CurrentEpisodeId = maxPlayableCampaignIdForMode;
			}
			UserState.Instance.CampaignScoreCalculator();
			HttpConnectionManager.Instance.SendGetSocialRanking(null);
			TransitionScreenController.GoToInitScreen(true, false);
		}
	}

	private IEnumerator ShowNoConnectionAfter(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		if (!HttpConnectionManager.Instance.IsLoggedIn && !HttpConnectionManager.Instance.ForceUpgradeNeeded)
		{
			ShowUnableToStartPopup();
		}
	}

	public void ShowUnableToStartPopup()
	{
		if (!_noConnectionPopupShown)
		{
			NodeMapPopUpController nodeMapPopUpController = Object.FindObjectOfType<NodeMapPopUpController>();
			if ((bool)nodeMapPopUpController)
			{
				nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.NoConnection);
				_noConnectionPopupShown = true;
			}
		}
	}

	private void HideUnableToStartPopup()
	{
		if (_noConnectionPopupShown)
		{
			PopUpEffectInformation popUpEffectInformation = Object.FindObjectOfType<PopUpEffectInformation>();
			if ((bool)popUpEffectInformation)
			{
				popUpEffectInformation.OnClose();
				_noConnectionPopupShown = false;
			}
		}
	}

	private void OnGameWasLoaded()
	{
		_canStart = HttpConnectionManager.Instance.IsLoggedIn;
		ProxyPadController.Instance.PadControlManager.CheckPads();
		if (_canStart && UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, GameData.Instance.GetGlobalByKey("first_session_tutorial").Value) == kFirstLevel)
		{
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventFirstFunnel);
		}
		if (PlayerPrefs.HasKey(ServiceLocator.PlayerPrefVersionKey))
		{
			string s = PlayerPrefs.GetString(ServiceLocator.PlayerPrefVersionKey);
			string version = GlobalAppData.Version;
			if (double.Parse(s) < double.Parse(version))
			{
				Caching.CleanCache();
				PlayerPrefs.SetString(ServiceLocator.PlayerPrefVersionKey, GlobalAppData.Version);
			}
		}
		else
		{
			UpdateToNewVersion();
		}
	}

	private void OnLoginErrorResponse(Attr data)
	{
		if (HttpConnectionManager.Instance.ForceUpgradeNeeded)
		{
			_noConnectionPopupShown = true;
			if (UIController.Instance != null)
			{
				PopupForceUpgrade popupForceUpgrade = (PopupForceUpgrade)UIController.Instance.Push(POPUP_TYPE.FORCE_UPGRADE);
				if (popupForceUpgrade != null)
				{
					popupForceUpgrade.SetUpgrade(true, HttpConnectionManager.Instance.UserId.ToString(), data);
				}
			}
			Caching.CleanCache();
		}
		else
		{
			if (!HttpConnectionManager.Instance.CustomerSupportNeeded)
			{
				return;
			}
			_noConnectionPopupShown = true;
			if (UIController.Instance != null)
			{
				PopUpEffectCustomerSupport popUpEffectCustomerSupport = (PopUpEffectCustomerSupport)UIController.Instance.Push(POPUP_TYPE.FORCE_CUSTOMER_SUPPORT);
				if (popUpEffectCustomerSupport != null)
				{
					popUpEffectCustomerSupport.SetInfo(HttpConnectionManager.Instance.UserId.ToString(), false);
				}
			}
		}
	}

	private void OnDestroy()
	{
		// Private Play never subscribed to login; destruction still runs on disabled behaviours.
		if (HttpConnectionManager.Instance != null)
			HttpConnectionManager.Instance.LoginErrorResponseEvent -= OnLoginErrorResponse;
		if (ServiceLocator.IsValid && ServiceLocator.Instance.AppEvents != null)
		{
			ServiceLocator.Instance.AppEvents.UnregisterGameWasLoaded(OnGameWasLoaded);
		}
	}
}
