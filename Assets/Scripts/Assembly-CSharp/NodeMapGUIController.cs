using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class NodeMapGUIController : ScreenController
{
	private const float kPunchScale = 0.1f;

	private const float kTimeScale = 1.5f;

	public static NodeMapGUIController Instance;

	public NodeMapController nodemapController;

	public GameObject closeInfoBackground;

	public GameObject buttonRewardsBackground;

	public UILabel nameNodemap;

	public UILabel KeyLabel;

	public UILabel CrystalLabel;

	public UILabel VideoAdsLabel;

	public float timeToHideResources = 5f;

	public NodeMapCameraEffects cameraObj;

	public UIWidget CrossPromoButtonContainer;

	public bool inited;

	public GameObject VideoAdsButton;

	public GameObject VideoAdsLoadingObj;

	private float _timeDelta;

	private bool _showedResources;

	private bool _isOfferWallActivated;

	public override void ReloadData()
	{
		if (!inited)
		{
			inited = true;
			OnEnable();
		}
		cameraObj = Object.FindObjectOfType<NodeMapCameraEffects>();
		if (cameraObj != null)
		{
			cameraObj.enabled = true;
		}
		SetLabels();
	}

	private void SetLabels()
	{
		nameNodemap.SetKey(GameData.Instance.GetCurrentCampaign().Name);
		Dictionary<GameResourcesManager.ResourceType, int> allSpawnResourcesByEpisode = GameData.Instance.GetAllSpawnResourcesByEpisode();
		int num = allSpawnResourcesByEpisode[GameResourcesManager.ResourceType.RED_CRYSTAL];
		int num2 = allSpawnResourcesByEpisode[GameResourcesManager.ResourceType.KEY];
		Dictionary<GameResourcesManager.ResourceType, int> allPickedSpawnResourcesByEpisode = UserState.Instance.GetAllPickedSpawnResourcesByEpisode();
		int num3 = Mathf.Min(allPickedSpawnResourcesByEpisode[GameResourcesManager.ResourceType.RED_CRYSTAL], num);
		int num4 = Mathf.Min(allPickedSpawnResourcesByEpisode[GameResourcesManager.ResourceType.KEY], num2);
		KeyLabel.SetText(num4 + "/" + num2);
		CrystalLabel.SetText(num3 + "/" + num);
	}

	public void ShowMostValuableResources()
	{
		if (_showedResources)
		{
			_timeDelta = 0f;
			return;
		}
		SharedDataDragon.Instance.nodeMapController.ShowMostValuableNotPickedResources();
		_timeDelta = 0f;
		_showedResources = true;
	}

	public void ShowTreasuresPanel(bool show, bool animate = false)
	{
		float alpha = ((!show) ? 0f : 1f);
		float duration = ((!animate) ? 0f : 0.2f);
		TweenAlpha.Begin(buttonRewardsBackground, duration, alpha);
	}

	public void HideMostValuableResources()
	{
		_showedResources = false;
		if (SharedDataDragon.Instance != null && SharedDataDragon.Instance.nodeMapController != null)
		{
			SharedDataDragon.Instance.nodeMapController.HideMostValuableNotPickedResources();
		}
	}

	private void OnEnable()
	{
		if (inited)
		{
			if (!UIController.Instance.HasViewControllersOpeneded())
			{
				UIController.Instance.UnlockCamera();
			}
			_isOfferWallActivated = GameData.Instance.GetOfferWallData().Enable;
			CampaignPhaseData currentCampaign = GameData.Instance.GetCurrentCampaign();
			if (currentCampaign != null && SharedDataDragon.Instance.nodeMapController != null)
			{
				SharedDataDragon.Instance.nodeMapController.Init(currentCampaign);
			}
			ServiceLocator.Instance.CrossPromotion.CreateButtonCrossPromo();
			ShowVideoAdsButtonButton(true);
		}
	}

	private void Awake()
	{
		Instance = this;
		SharedDataDragon.Instance.nodeMapGUI = this;
		if (ServiceLocator.IsValid)
		{
			ServiceLocator.Instance.VideoAdMgr.RegisterOnAdFinished(ShowVideoAdsButtonButton);
		}
	}

	private void OnDisable()
	{
		HideMostValuableResources();
	}

	private void OnDestroy()
	{
		MasterAudio.FadeAllPlaylistsToVolume(0f, 0.5f);
		Instance = null;
		if (ServiceLocator.IsValid)
		{
			ServiceLocator.Instance.VideoAdMgr.UnregisterOnAdAvailable(ShowVideoAd);
			ServiceLocator.Instance.VideoAdMgr.UnRegisterOnAdFinished(ShowVideoAdsButtonButton);
		}
	}

	public override void OnBack()
	{
		NodemapScenesController.Instance.commonElementsObj.OnBack();
	}

	public void Update()
	{
		if (_showedResources)
		{
			_timeDelta += Time.deltaTime;
			if (_timeDelta >= timeToHideResources)
			{
				HideMostValuableResources();
			}
		}
	}

	public override void OnClose()
	{
		UIController.Instance.PushScreen(NodemapScenesController.Instance.InitScreenUI);
	}

	public void OnVideoAdPressed()
	{
		if (_isOfferWallActivated)
		{
			PopupWatchVideoAdOrOfferWall popupWatchVideoAdOrOfferWall = (PopupWatchVideoAdOrOfferWall)UIController.Instance.Push(POPUP_TYPE.VIDEOAD_OFFERWALL);
			popupWatchVideoAdOrOfferWall.Source = "NodemapIcon";
		}
		else if (ServiceLocator.Instance.VideoAdMgr.IsRewardedVideoAvailable())
		{
			ShowVideoAd();
		}
		else
		{
			ShowPrepareVideoAd();
		}
	}

	private void UnlockElement(bool enabled)
	{
		updateColliders(enabled, VideoAdsLoadingObj.transform);
		VideoAdsLoadingObj.SetActive(!enabled);
	}

	private void ShowVideoAd()
	{
		ServiceLocator.Instance.VideoAdMgr.ShowRewardedVideoResource("NodemapIcon");
		UnlockElement(true);
	}

	private void ShowPrepareVideoAd()
	{
		UnlockElement(false);
		ServiceLocator.Instance.VideoAdMgr.RequestRewardedVideo();
		ServiceLocator.Instance.VideoAdMgr.RegisterOnAdAvailable(ShowVideoAd);
	}

	public void ShowVideoAdsButtonButton(bool result)
	{
		if (!ServiceLocator.IsValid)
		{
			return;
		}
		if (GameData.Instance.GetVideoAdsData().Enable && GameData.Instance.GetVideoAdsData().ShowAtNodemap && ServiceLocator.Instance.VideoAdMgr.ShowVideoAdRewardAccesors)
		{
			if (_isOfferWallActivated || ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardResourceAvaliable())
			{
				VideoAdsButton.SetActive(true);
				VideoAdsLabel.SetKey("tid_popup_wall_offer_title");
			}
		}
		else
		{
			VideoAdsButton.SetActive(false);
		}
		Vector3 zero = Vector3.zero;
		zero.y = (ServiceLocator.Instance.CrossPromotion.ShowCrossPromo() ? (zero.y - (float)CrossPromoButtonContainer.height - 20f) : zero.y);
		VideoAdsButton.transform.localPosition = zero;
	}
}
