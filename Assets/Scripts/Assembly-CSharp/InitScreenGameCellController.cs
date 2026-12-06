using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InitScreenGameCellController : CardAssetReferenceComponent
{
	private enum fastTrackLabelState
	{
		INFO = 0,
		TIME = 1
	}

	private enum StepVideo
	{
		None = 0,
		Loading = 1,
		Playing = 2
	}

	public GAMEMODE typeGame;

	public UILabel title;

	public UILabel desc;

	public UITexture comingSoonText;

	public UILabel comingSoon;

	public GameObject unlocked;

	public GameObject locked;

	public GameObject locker;

	public UIFlare WhiteFlare;

	public GameObject FacebookCardText;

	public UILabel FacebookRewardText;

	public UILabel LabelButton;

	public GameObject FastTrackObject;

	public GameObject FastTrackTimeObject;

	public UISprite getResourceAtFastTrackSprite;

	public CardFlipperController cardFlipper;

	public UILabel getGemsAtFastTrackLabel;

	public UILabel timeFastTrackLabel;

	public UILabel actualScoreFastTrackLabel;

	private bool gameModeLocked;

	public GameObject OfferObject;

	public UILabel AmountGems;

	public UILabel PercentText;

	public UILabel PriceOffer;

	public UILabel PriceCross;

	public UILabel TimeOffer;

	public UITexture OfferTexture;

	private int remOfferTime;

	public GameObject ShopOfferObject;

	public UILabel ShopOfferTime;

	private int remShopOfferTime;

	public GameObject VideoAdsObject;

	public GameObject GridVideoAds;

	public GameObject GiftVideoAdsPrefab;

	public GameObject NotAvailableVideoAdsObject;

	public UILabel VideoAdsCountdownTop;

	public UILabel VideoAdsCountdownDown;

	private List<GameObject> CreatedGifts = new List<GameObject>();

	private int _maxSizeGrid = 200;

	private UILabel VideoAdsCountdownLabel;

	private UILabel NoVideoAdsCountdownLabel;

	private bool _isOfferWallActivated;

	public GameObject InviteObject;

	public GameObject ProgressiveInviteContainer;

	public GameObject ProgressiveInviteItemPrefab;

	public Transform[] progressiveInviteItemPlaceholders;

	private List<ProgressiveInviteCardItemController> progressiveInviteItemControllers;

	private bool _showFastTrack;

	private float _timeChangeFastTrackInfo = 5f;

	private float _timer;

	private bool _allWaypointsCleared;

	private fastTrackLabelState _fastTrackLabelState;

	private bool facebookBlock;

	private int _remTime = 1;

	private StepVideo videoState;

	private static Vector3[] _gizmoPoints = new Vector3[4]
	{
		new Vector3(-5f, -5f, 0f),
		new Vector3(5f, -5f, 0f),
		new Vector3(5f, 5f, 0f),
		new Vector3(-5f, 5f, 0f)
	};

	public int GameModeDataId { get; private set; }

	public void Init(GameModeUserState gameModeUserState, int gameModeDataId)
	{
		GameModeDataId = gameModeDataId;
		SetupCardTexture(GameData.Instance.GetGameMode(typeGame).Card, "card_coming_soon");
		if (gameModeUserState != null)
		{
			gameModeLocked = gameModeUserState.IsLocked;
			if (!gameModeUserState.StatusChanged)
			{
				gameModeLocked = gameModeUserState.IsLocked;
				facebookBlock = IsFacebookBlocked(gameModeLocked);
				if (gameModeLocked && !facebookBlock)
				{
					Card.color = Color.grey;
					title.color = Card.color;
					base.gameObject.GetComponent<UIButton>().onClick.Clear();
					base.gameObject.GetComponent<UIButton>().onWaitClick.Clear();
				}
			}
		}
		_showFastTrack = typeGame == GAMEMODE.MICRO_SERIES && GameData.Instance.GetGlobalMicroSeriesByKey("show_reset_time_in_card").AsBool && !gameModeLocked;
		if (_showFastTrack)
		{
			SetFastTrackLabelsInfo();
		}
		FastTrackObject.SetActive(_showFastTrack);
		FastTrackTimeObject.SetActive(_showFastTrack);
		title.SetKey("tid_initScreen_title_" + typeGame, true);
		SetLabels();
		UIButton[] allBtns = base.gameObject.GetComponentsInChildren<UIButton>(true);
		for (int b = 0; b < allBtns.Length; b++)
		{
			allBtns[b].onClick.Clear();
			allBtns[b].onWaitClick.Clear();
			if (!gameModeLocked && !facebookBlock)
			{
				allBtns[b].onClick.Add(new EventDelegate(Action));
				allBtns[b].onWaitClick.Add(new EventDelegate(Action));
			}
		}
	}

	private bool IsFacebookBlocked(bool lockedMode)
	{
		GameData instance = GameData.Instance;
		bool flag = (typeGame == GAMEMODE.MULTIPLAYER && instance.GetViralityGlobalByKey("lock_multiplayer_by_facebook", "false").AsBool) || (typeGame == GAMEMODE.RANKING && instance.GetViralityGlobalByKey("lock_ranking_by_facebook", "false").AsBool);
		bool flag2 = flag && !ServiceLocator.Instance.HttpManager.FacebookIsConnected();
		unlocked.SetActive(!lockedMode && !flag2 && typeGame != GAMEMODE.FLASH_OFFER);
		locked.SetActive(lockedMode || flag2);
		locker.SetActive(lockedMode || flag2);
		if (!flag)
		{
			return false;
		}
		UIButton component = base.gameObject.GetComponent<UIButton>();
		if (!lockedMode)
		{
			Card.color = ((!flag2) ? Color.white : Color.grey);
			title.color = Card.color;
			component.onClick.Clear();
			component.onWaitClick.Clear();
			component.onClick.Add(new EventDelegate(base.gameObject.GetComponent<ScaleButton>().scaleButton));
			component.onWaitClick.Add(new EventDelegate(Action));
		}
		else
		{
			Card.color = Color.grey;
			title.color = Card.color;
			if (!flag2)
			{
				component.onClick.Clear();
				component.onWaitClick.Clear();
			}
		}
		return flag2;
	}

	public void SetUnlock(GameModeUserState gameModeUserState)
	{
		bool flag = gameModeUserState != null && gameModeUserState.StatusChanged;
		gameModeLocked = gameModeUserState != null && gameModeUserState.IsLocked;
		facebookBlock = IsFacebookBlocked(gameModeLocked);
		if ((!flag && facebookBlock) || gameModeLocked)
		{
			Card.color = new Color(0.5f, 0.5f, 0.5f);
			title.color = Card.color;
			SetLabels();
		}
		else if (flag)
		{
			Card.color = new Color(0.5f, 0.5f, 0.5f);
			title.color = Card.color;
			facebookBlock = IsFacebookBlocked(false);
			UIController.Instance.CheckPopupPriorities(UnlockAnimation);
		}
		else
		{
			SetLabels();
		}
	}

	private void UnlockAnimation()
	{
		StartCoroutine(UnlockGameModeAnimation());
	}

	private void SetFastTrackLabelsInfo(bool change = false)
	{
		actualScoreFastTrackLabel.SetKey("tid_high_score_score_card", false, PrototypeHelper.FormatValueWithPoints(UserState.Instance.MicroSeriesMaxCoinsPerSession));
		if (change)
		{
			cardFlipper.Flip();
		}
		if (_fastTrackLabelState == fastTrackLabelState.INFO && !_allWaypointsCleared)
		{
			getResourceAtFastTrackSprite.spriteName = UserState.Instance.GetNextWayPointSprite();
			getGemsAtFastTrackLabel.SetKey("tid_at_points", false, PrototypeHelper.FormatValueWithPoints(UserState.Instance.GetCoinsToNextWaypoint()));
		}
		else
		{
			timeFastTrackLabel.SetKey("tid_time_left", false, PrototypeHelper.FormatTimeHourMinSec(UserState.Instance.GetTimeToResetMicroSerie()));
		}
	}

	private void ChangeFastTrackState()
	{
		_fastTrackLabelState = ((_fastTrackLabelState == fastTrackLabelState.INFO) ? fastTrackLabelState.TIME : fastTrackLabelState.INFO);
		SetFastTrackLabelsInfo(true);
		_timer = 0f;
	}

	private void ChangeFastTrackToStateTo(fastTrackLabelState newState)
	{
		_fastTrackLabelState = newState;
	}

	private void Update()
	{
		if (_showFastTrack)
		{
			if (UserState.Instance.GetTimeToResetMicroSerie() <= 0 && UserState.Instance.MicroSeriesMaxCoinsPerSession > 0)
			{
				UserState.Instance.RefreshMicroSerieData();
			}
			_allWaypointsCleared = UserState.Instance.AllMicroLevelWaypointsAreCleared();
			if (!_allWaypointsCleared)
			{
				if (UserState.Instance.GetTimeToResetMicroSerie() > 0)
				{
					_timer += Time.deltaTime;
					if (_timer >= _timeChangeFastTrackInfo)
					{
						ChangeFastTrackState();
					}
					else
					{
						SetFastTrackLabelsInfo();
					}
				}
				else
				{
					cardFlipper.ForceShow(ShownObj.A);
					ChangeFastTrackToStateTo(fastTrackLabelState.INFO);
					SetFastTrackLabelsInfo();
				}
			}
			else
			{
				cardFlipper.ForceShow(ShownObj.B);
				ChangeFastTrackToStateTo(fastTrackLabelState.TIME);
				SetFastTrackLabelsInfo();
			}
		}
		else if (typeGame == GAMEMODE.FLASH_OFFER)
		{
			int remainingTime = GameData.Instance.OfferManager.GetRemainingTime();
			if (remainingTime != remOfferTime)
			{
				remOfferTime = remainingTime;
				if (remainingTime <= 0)
				{
					NodemapScenesController.Instance.InitScreenUI.ReloadInitScreen();
				}
				TimeOffer.SetText(PrototypeHelper.FormatTimeHourMinSec(remainingTime));
			}
		}
		else
		{
			if (typeGame != GAMEMODE.SHOP_OFFER_GEMS && typeGame != GAMEMODE.SHOP_OFFER_GOLD)
			{
				return;
			}
			int remainingTime2 = GameData.Instance.ShopIAPManager.GetRemainingTime();
			if (remainingTime2 != remShopOfferTime)
			{
				remShopOfferTime = remainingTime2;
				if (remainingTime2 <= 0)
				{
					NodemapScenesController.Instance.InitScreenUI.ReloadInitScreen();
				}
				ShopOfferTime.SetText(PrototypeHelper.FormatTimeHourMinSec(remainingTime2));
			}
		}
	}

	private void UpdateFastTrackTimeLabel()
	{
		timeFastTrackLabel.SetKey("tid_time_left", false, PrototypeHelper.FormatTimeHourMinSec(UserState.Instance.GetTimeToResetMicroSerie()));
	}

	public void InitCommonCard(bool isComingSoon, GAMEMODE gameMode, int gameModeDataId)
	{
		typeGame = gameMode;
		GameModeDataId = gameModeDataId;
		SetupCardTexture(GameData.Instance.GetGameMode(gameMode).Card, "card_coming_soon");
		if (isComingSoon)
		{
			InitCommingSoon(gameMode);
		}
		else
		{
			InitCommonCard(gameMode);
		}
	}

	private void InitCommingSoon(GAMEMODE gameMode)
	{
		FastTrackTimeObject.SetActive(false);
		FastTrackObject.SetActive(false);
		Card.color = Color.grey;
		title.color = Card.color;
		base.gameObject.GetComponent<UIButton>().onClick.Clear();
		base.gameObject.GetComponent<UIButton>().onWaitClick.Clear();
		unlocked.SetActive(false);
		locked.SetActive(false);
		locker.SetActive(false);
		desc.gameObject.SetActive(false);
		comingSoonText.gameObject.SetActive(true);
		title.SetKey("tid_coming_soon", true);
		comingSoon.SetKey("tid_coming_soon");
		if (gameMode != GAMEMODE.NONE)
		{
			title.SetKey("tid_initScreen_title_" + typeGame, true);
		}
	}

	private void InitCommonCard(GAMEMODE gameMode)
	{
		FastTrackTimeObject.SetActive(false);
		FastTrackObject.SetActive(false);
		desc.gameObject.SetActive(false);
		SetupGenericCard(gameMode);
		title.SetKey("tid_initScreen_title_" + typeGame, true);
		comingSoonText.gameObject.SetActive(false);
		facebookBlock = IsFacebookBlocked(false);
		UIButton[] allBtns = base.gameObject.GetComponentsInChildren<UIButton>(true);
		for (int b = 0; b < allBtns.Length; b++)
		{
			allBtns[b].onClick.Clear();
			allBtns[b].onWaitClick.Clear();
			if (!facebookBlock)
			{
				allBtns[b].onClick.Add(new EventDelegate(Action));
				allBtns[b].onWaitClick.Add(new EventDelegate(Action));
			}
		}
		if (facebookBlock)
		{
			Card.color = Color.grey;
			title.color = Card.color;
		}
		SetLabels();
	}

	private void OnEnable()
	{
		_isOfferWallActivated = (GameData.Instance != null) && GameData.Instance.IsOfferWallEnabled();
		if (typeGame == GAMEMODE.FLASH_OFFER || typeGame == GAMEMODE.SHOP_OFFER_GEMS || typeGame == GAMEMODE.SHOP_OFFER_GOLD)
		{
			InitCommonCard(typeGame);
		}
	}

	private void SetupGenericCard(GAMEMODE gameMode)
	{
		title.gameObject.SetActive(gameMode != GAMEMODE.FACEBOOK);
		FacebookCardText.gameObject.SetActive(gameMode == GAMEMODE.FACEBOOK);
		InviteObject.gameObject.SetActive(gameMode == GAMEMODE.INVITE);
		switch (gameMode)
		{
		case GAMEMODE.FACEBOOK:
		{
			FacebookGift facebookGift = GameData.Instance.GetFacebookGift();
			if (facebookGift.isValid())
			{
				if (facebookGift.r1Name != null && facebookGift.r2Name != null)
				{
					FacebookRewardText.SetKey("tid_facebook_card_bottom_2", false, facebookGift.skinName, facebookGift.r1Name, facebookGift.r2Name);
				}
				else
				{
					FacebookRewardText.SetKey("tid_facebook_card_bottom", false, facebookGift.skinName, facebookGift.r1Name);
				}
			}
			else
			{
				FacebookRewardText.Clear();
			}
			LabelButton.SetKey("tid_popup_connect_facebook", true);
			break;
		}
		case GAMEMODE.RANKING:
			LabelButton.SetKey("tid_init_screen_card_open", true);
			break;
		case GAMEMODE.INVITE:
			LabelButton.SetKey("tid_invite_card_button", true);
			break;
		case GAMEMODE.FLASH_OFFER:
		{
			OfferObject.SetActive(true);
			unlocked.SetActive(false);
			OfferData offer = GameData.Instance.OfferManager.Offer;
			IAPData iAPDataByInternalId = GameData.Instance.GetIAPDataByInternalId(offer.IDPackOffered);
			remOfferTime = GameData.Instance.OfferManager.GetRemainingTime();
			AmountGems.SetText(iAPDataByInternalId.Gems.ToString());
			PercentText.SetKey("tid_offer_percent", false, offer.DiscountNumber.ToString());
			if (InAppPurchaseHelper.IAPLoaded())
			{
				PriceOffer.SetText(InAppPurchaseHelper.GetFormattedPriceForProduct(offer.OfferID));
				PriceCross.SetText(InAppPurchaseHelper.GetFormattedPriceForProduct(iAPDataByInternalId.IapId));
			}
			else
			{
				base.gameObject.SetActive(false);
			}
			TimeOffer.SetText(PrototypeHelper.FormatTimeHourMinSec(remOfferTime));
			OfferTexture.mainTexture = Resources.Load("IAP/" + offer.OfferImageName) as Texture;
			break;
		}
		case GAMEMODE.SHOP_OFFER_GOLD:
		case GAMEMODE.SHOP_OFFER_GEMS:
			ShopOfferObject.SetActive(true);
			remShopOfferTime = GameData.Instance.ShopIAPManager.GetRemainingTime();
			ShopOfferTime.SetText(PrototypeHelper.FormatTimeHourMinSec(remShopOfferTime));
			LabelButton.SetKey("tid_shop_offer_card_button_label", true);
			break;
		case GAMEMODE.VIDEO_ADS:
		{
			VideoAdsCountdownLabel = ((!_isOfferWallActivated) ? VideoAdsCountdownDown : VideoAdsCountdownTop);
			NoVideoAdsCountdownLabel = (_isOfferWallActivated ? VideoAdsCountdownDown : VideoAdsCountdownTop);
			VideoAdsObject.SetActive(true);
			ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardResourceAvaliable();
			List<ResourceData> rewardResources = GameData.Instance.GetVideoAdsData().RewardResources;
			int indexRewardResource = UserState.Instance.GetVideoAdsUserState().IndexRewardResource;
			CreatedGifts.Clear();
			int num = 0;
			while (GridVideoAds.transform.childCount > 1)
			{
				if (GridVideoAds.transform.GetChild(num).gameObject != GiftVideoAdsPrefab)
				{
					GameObject gameObject2 = GridVideoAds.transform.GetChild(num).gameObject;
					gameObject2.transform.SetParent(null);
					Object.Destroy(gameObject2);
				}
				else
				{
					num++;
				}
			}
			for (int j = 0; j < rewardResources.Count; j++)
			{
				GameObject gameObject3 = NGUITools.AddChild(GridVideoAds, GiftVideoAdsPrefab);
				CreatedGifts.Add(gameObject3);
				gameObject3.SetActive(true);
				gameObject3.GetComponent<VideoAdsGiftItemController>().Init(rewardResources[j], indexRewardResource > j, indexRewardResource == j);
			}
			int num2 = Mathf.Max(1, rewardResources.Count - 1);
			int num3 = _maxSizeGrid / num2;
			UIGrid component2 = GridVideoAds.GetComponent<UIGrid>();
			component2.cellWidth = num3;
			component2.Reposition();
			ChangeVideoAdContent(true);
			ServiceLocator.Instance.VideoAdMgr.UnRegisterOnAdFinished(UpdateGivenGiftsCallback);
			ServiceLocator.Instance.VideoAdMgr.RegisterOnAdFinished(UpdateGivenGiftsCallback);
			break;
		}
		case GAMEMODE.PROGRESSIVE_INVITE:
			if (progressiveInviteItemControllers == null)
			{
				LabelButton.SetKey("tid_invite_reward_card_button");
				ProgressiveInviteContainer.SetActive(true);
				ProgressiveInviteContainer.GetComponentInChildren<UILabel>().SetKey("tid_invite_reward_card_subtitle");
				ProgressiveInviteCardItemController previous = null;
				progressiveInviteItemControllers = new List<ProgressiveInviteCardItemController>();
				for (int i = 0; i < progressiveInviteItemPlaceholders.Length; i++)
				{
					GameObject gameObject = NGUITools.AddChild(ProgressiveInviteContainer, ProgressiveInviteItemPrefab);
					gameObject.transform.localPosition = progressiveInviteItemPlaceholders[i].localPosition;
					ProgressiveInviteCardItemController component = gameObject.GetComponent<ProgressiveInviteCardItemController>();
					progressiveInviteItemControllers.Add(component);
					component.Init(GameData.Instance.ProgressiveInviteManager.Nodes[i], previous);
					previous = component;
				}
			}
			break;
		}
	}

	public void PlayProgressiveInviteClaimAnimation(int claimedNodeIndex, DLUtils.VoidDelegate onAnimationFinishedCallback)
	{
		ProgressiveInviteCardItemController progressiveInviteCardItemController = progressiveInviteItemControllers[claimedNodeIndex];
		StartCoroutine(progressiveInviteCardItemController.PlayClaimAnimation(delegate
		{
			int num = claimedNodeIndex + 1;
			if (num < progressiveInviteItemControllers.Count)
			{
				progressiveInviteItemControllers[num].EnableScaleRewardAnimation();
			}
			if (onAnimationFinishedCallback != null)
			{
				onAnimationFinishedCallback();
			}
		}));
	}

	protected override void DestroyReference()
	{
		base.DestroyReference();
		if (ServiceLocator.IsValid && typeGame == GAMEMODE.VIDEO_ADS)
		{
			ServiceLocator.Instance.VideoAdMgr.UnregisterOnAdAvailable(ShowVideoAd);
			ServiceLocator.Instance.VideoAdMgr.UnRegisterOnAdFinished(UpdateGivenGiftsCallback);
		}
	}

	private void ChangeVideoAdContent(bool setTime)
	{
		bool flag = ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardResourceAvaliable();
		NotAvailableVideoAdsObject.SetActive(!_isOfferWallActivated && !flag);
		VideoAdsCountdownLabel.gameObject.SetActive(false);
		NoVideoAdsCountdownLabel.gameObject.SetActive(false);
		if (_isOfferWallActivated)
		{
			LabelButton.SetKey("tid_videoadcard_offerwall_button", true);
		}
		else if (flag)
		{
			LabelButton.SetKey("tid_init_screen_card_watch", true);
		}
		if (setTime)
		{
			SetTimeVideoAds();
		}
	}

	private void SetTimeVideoAds()
	{
		bool flag = ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardResourceAvaliable();
		bool show = flag && UserState.Instance.GetVideoAdsUserState().IndexRewardResource != 0;
		int num = (int)ServiceLocator.Instance.VideoAdMgr.VideoAdRewardResourceTimeLeft();
		if (num != _remTime && flag)
		{
			_remTime = num;
			ShowVideoAdTimerCountDown(num, show);
		}
		else if (num == 0 && flag && NotAvailableVideoAdsObject.activeSelf)
		{
			UpdateGivenGifts(false);
			ShowVideoAdTimerCountDown(num, show);
		}
		else if (num != _remTime)
		{
			_remTime = num;
			if (_isOfferWallActivated)
			{
				ShowVideoAdTimerCountDown(num, true);
				return;
			}
			ShowVideoAdTimerCountDown();
			LabelButton.SetText(PrototypeHelper.FormatTimeHourMinSec(num));
		}
	}

	private void ShowVideoAdTimerCountDown(int time = 0, bool show = false)
	{
		VideoAdsCountdownLabel.gameObject.SetActive(show);
		if (show)
		{
			VideoAdsCountdownLabel.SetText(PrototypeHelper.FormatTimeHourMinSec(time));
		}
	}

	private void UpdateGivenGiftsCallback(bool result)
	{
		UpdateGivenGifts();
		videoState = StepVideo.None;
	}

	private void UpdateGivenGifts(bool setTime = true)
	{
		ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardResourceAvaliable();
		List<ResourceData> rewardResources = GameData.Instance.GetVideoAdsData().RewardResources;
		int indexRewardResource = UserState.Instance.GetVideoAdsUserState().IndexRewardResource;
		for (int i = 0; i < CreatedGifts.Count; i++)
		{
			CreatedGifts[i].GetComponent<VideoAdsGiftItemController>().Init(rewardResources[i], indexRewardResource > i, indexRewardResource == i);
		}
		ChangeVideoAdContent(setTime);
	}

	private IEnumerator UnlockGameModeAnimation()
	{
		if (typeGame == GAMEMODE.MICRO_SERIES)
		{
			UIController.Instance.ShowTopBlockScreen();
		}
		yield return new WaitForSeconds(0.5f);
		float time = 1f;
		StartCoroutine(ChangeColorFromTo(Card, time, Color.grey, Color.white));
		StartCoroutine(ChangeColorFromTo(title, time, Color.grey, Color.white));
		StartCoroutine(ChangeColorFromTo(locker.GetComponent<UIWidget>(), time, Color.white, Color.clear));
		yield return new WaitForSeconds(0.5f);
		if (WhiteFlare != null)
		{
			WhiteFlare.Show(0.16f);
			yield return new WaitForSeconds(0.16f);
		}
		GameObject particle = Object.Instantiate(Resources.Load("GUI/Particle Item_take_GUI")) as GameObject;
		particle.transform.parent = base.transform;
		particle.transform.ChangeLayerAndChildrens(base.gameObject.layer);
		particle.transform.localPosition = Vector3.zero;
		particle.transform.localScale = Vector3.one;
		particle.transform.localRotation = Quaternion.identity;
		yield return new WaitForSeconds(0.25f);
		unlocked.SetActive(true);
		locker.SetActive(false);
		if (typeGame == GAMEMODE.MICRO_SERIES)
		{
			UIController.Instance.HideTopBlockScreen();
		}
		if (TutorialManager.Instance.CheckIsLoadTutorials(true, TutorialManager.Tutorials.FAST_TRACK))
		{
			PopUpEffectGameCenter pEGC = Object.FindObjectOfType<PopUpEffectGameCenter>();
			if ((bool)pEGC)
			{
				pEGC.OnClose();
			}
			DLPopupCrossPromoController dpCPC = Object.FindObjectOfType<DLPopupCrossPromoController>();
			if ((bool)dpCPC)
			{
				dpCPC.OnClose();
			}
		}
	}

	private IEnumerator ChangeColorFromTo(UIWidget uiWidget, float fadeTime, Color colorFrom, Color colorTo)
	{
		float fTimer = 0f;
		fTimer += Time.deltaTime;
		while (fTimer < fadeTime)
		{
			fTimer += Time.deltaTime;
			uiWidget.color = Color.Lerp(colorFrom, colorTo, fTimer / fadeTime);
			yield return null;
		}
	}

	public void Action()
	{
		TutorialManager.Instance.ThrowEvent();
		if (facebookBlock)
		{
			HttpConnectionManager.Instance.FacebookLogin(null);
		}
		else if (typeGame == GAMEMODE.VIDEO_ADS && videoState == StepVideo.None)
		{
			if (_isOfferWallActivated)
			{
				PopupWatchVideoAdOrOfferWall popupWatchVideoAdOrOfferWall = (PopupWatchVideoAdOrOfferWall)UIController.Instance.Push(POPUP_TYPE.VIDEOAD_OFFERWALL);
				popupWatchVideoAdOrOfferWall.Source = "LobbyCard";
			}
			else if (ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardResourceAvaliable())
			{
				if (ServiceLocator.Instance.VideoAdMgr.IsRewardedVideoAvailable())
				{
					ShowVideoAd();
				}
				else
				{
					ShowPrepareVideoAd();
				}
			}
		}
		else if (typeGame == GAMEMODE.INVITE)
		{
			if (!ServiceLocator.Instance.HttpManager.FacebookIsConnected())
			{
				NodemapScenesController.Instance.commonElementsObj.settings.connectToFacebook(OnSuccesInvite);
			}
			else
			{
				NodemapScenesController.Instance.commonElementsObj.settings.InviteFriends("LobbyCard", null);
			}
		}
		else if (typeGame == GAMEMODE.PROGRESSIVE_INVITE)
		{
			UIController.Instance.Push(POPUP_TYPE.PROGRESSIVE_INVITE);
		}
		else if (typeGame != GAMEMODE.VIDEO_ADS)
		{
			Transform finalHeartPosition = null;
			if (typeGame == GAMEMODE.MICRO_SERIES)
			{
				finalHeartPosition = NodemapScenesController.Instance.InitScreenUI.fastTrackWidget.transform;
			}
			NodemapScenesController.Instance.OpenMode(typeGame, finalHeartPosition);
		}
	}

	private void OnSuccesInvite()
	{
		if (NodemapScenesController.Instance != null)
		{
			NodemapScenesController.Instance.commonElementsObj.settings.InviteFriends("LobbyCard", null);
		}
	}

	private void SetLabels()
	{
		if (gameModeLocked)
		{
			CampaignPhaseData requiredEpisode = GameData.Instance.GetRequiredEpisode(typeGame);
			if (requiredEpisode != null)
			{
				desc.SetKey("tid_lobby_pass_episode", false, requiredEpisode.Name);
			}
		}
		if (facebookBlock)
		{
			desc.gameObject.SetActive(true);
			desc.SetKey("tid_lock_facebook_card_button");
		}
	}

	private void updateColliders(bool enable, Transform t = null)
	{
		if (t == null)
		{
			t = base.transform;
		}
		if ((bool)t.gameObject.GetComponent<BoxCollider>())
		{
			t.gameObject.GetComponent<BoxCollider>().enabled = enable;
		}
		foreach (Transform item in t)
		{
			updateColliders(enable, item);
		}
	}

	private void UnlockElement(bool enable)
	{
		loadingSprite.SetActive(!enable);
	}

	private void ShowVideoAd()
	{
		videoState = StepVideo.Playing;
		ServiceLocator.Instance.VideoAdMgr.ShowRewardedVideoResource("LobbyCard");
		UnlockElement(true);
	}

	private void ShowPrepareVideoAd()
	{
		videoState = StepVideo.Loading;
		UnlockElement(false);
		ServiceLocator.Instance.VideoAdMgr.RequestRewardedVideo();
		ServiceLocator.Instance.VideoAdMgr.RegisterOnAdAvailable(ShowVideoAd);
	}

	private void LateUpdate()
	{
		if (typeGame == GAMEMODE.VIDEO_ADS)
		{
			SetTimeVideoAds();
		}
	}

	private void OnDrawGizmos()
	{
		for (int i = 0; i < progressiveInviteItemPlaceholders.Length; i++)
		{
			Transform transform = progressiveInviteItemPlaceholders[i];
			for (int j = 0; j < _gizmoPoints.Length; j++)
			{
				Debug.DrawLine(transform.TransformPoint(_gizmoPoints[j % _gizmoPoints.Length]), transform.TransformPoint(_gizmoPoints[(j + 1) % _gizmoPoints.Length]));
			}
		}
	}
}
