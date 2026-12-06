using System;
using DarkTonic.MasterAudio;
using UnityEngine;

public class PopUpUnlockEpisode : ViewController
{
	private const float kDefaultRowsInfo = 3f;

	private const float kColorGray = 0.4754f;

	private const float kScaleDragon = 85f;

	private const float kScaleCards = 0.8f;

	private const float kDragonRotation = 145f;

	private const int kCardLockBottomAnchorWithDragon = 86;

	private const int kCardLockLeftAnchorWithDragon = -37;

	private const int kCardLockRightAnchorWithDragon = -55;

	private const int kCardUnlockedBottomAnchorWithDragon = 131;

	public UILabel title;

	public UILabel titleCard;

	public UILabel titleEnvelop;

	public UILabel labelSaveMe;

	public UILabel coinLabel;

	public UILabel gemsLabel;

	public UILabel unlockLabelButton;

	public UIWidget widgetCoin;

	public UIWidget widgetGems;

	public UIGrid gridUnlock;

	public UIGrid gridInfo;

	public GameObject CenterContainer;

	public UIWidget RowInfo;

	public UIWidget widgetUnlockEpisode;

	public UILabel labelUnlockEpisode;

	public UISprite background;

	public UIFlare Flare;

	public ContainerCardsPopupPremium cardLock;

	public ContainerCardsPopupPremium cardUnlocked;

	public UIButton buttonUnlockEpisode;

	public Transform unlockedDragonPos;

	public UISprite unlockedDragonShadow;

	public UITexture loadingObject;

	public UI3DDragonLoader dragonLoader;

	private Action _callbackUnlock;

	private CampaignPhaseData _campaignPhase;

	private CampaignPhaseUserState _campaignUserState;

	private bool needGold;

	private bool needGems;

	private int costGems;

	private int costGold;

	public static PopUpUnlockEpisode Create()
	{
		GameObject original = Resources.Load("Popups/PopupUnlockEpisode") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate(original);
		PopUpUnlockEpisode component = gameObject.GetComponent<PopUpUnlockEpisode>();
		component.Init();
		return component;
	}

	public void SetParameters(CampaignPhaseData campaign, CampaignPhaseUserState campaignUserState, Action callbackUnlock)
	{
		_campaignPhase = campaign;
		_campaignUserState = campaignUserState;
		_callbackUnlock = callbackUnlock;
	}

	private void Start()
	{
		title.SetKey("tid_unlock_popup_premium_episode", false, _campaignPhase.Name);
		titleCard.SetKey(_campaignPhase.Name, true);
		titleEnvelop.SetKey(_campaignPhase.Name, true);
		string[] infoPremiumEpisodes = _campaignPhase.InfoPremiumEpisodes;
		for (int i = 0; i < infoPremiumEpisodes.Length; i++)
		{
			GameObject gameObject = NGUITools.AddChild(gridInfo.gameObject, RowInfo.gameObject);
			gameObject.SetActive(true);
			gameObject.GetComponentInChildren<UILabel>().SetKey(infoPremiumEpisodes[i]);
		}
		float num = 3f / (float)infoPremiumEpisodes.Length;
		if (num < 1f)
		{
			int num2 = (int)(num * gridInfo.cellHeight);
			gridInfo.cellHeight = num2;
		}
		gridInfo.Reposition();
		ResourceData[] costPremiumEpisodes = _campaignPhase.CostPremiumEpisodes;
		CalculateNeededResources();
		int num3 = 0;
		int num4 = 0;
		if (costPremiumEpisodes != null && costPremiumEpisodes.Length > 0)
		{
			for (int j = 0; j < costPremiumEpisodes.Length; j++)
			{
				if (costPremiumEpisodes[j].TypeResource == GameResourcesManager.ResourceType.GOLD)
				{
					coinLabel.SetText(PrototypeHelper.FormatValueWithPoints(costPremiumEpisodes[j].Value));
					num3 = costPremiumEpisodes[j].Value;
					if (costPremiumEpisodes.Length < 2)
					{
						widgetGems.gameObject.SetActive(false);
						widgetCoin.transform.localPosition = Vector3.zero;
					}
				}
				else if (costPremiumEpisodes[j].TypeResource == GameResourcesManager.ResourceType.GEMS)
				{
					gemsLabel.SetText(PrototypeHelper.FormatValueWithPoints(costPremiumEpisodes[j].Value));
					num4 = costPremiumEpisodes[j].Value;
					if (costPremiumEpisodes.Length < 2)
					{
						widgetCoin.gameObject.SetActive(false);
						widgetGems.transform.localPosition = Vector3.zero;
					}
				}
			}
		}
		else
		{
			widgetCoin.gameObject.SetActive(false);
			widgetGems.gameObject.SetActive(false);
		}
		cardLock.InitCards(_campaignUserState, _campaignPhase.Id, true);
		cardUnlocked.InitCards(_campaignUserState, _campaignPhase.Id, false);
		DragonData dragonToUnlockInCampaign = GameData.Instance.GetDragonToUnlockInCampaign(_campaignPhase);
		if (GameData.Instance.HasDragonToUnlockInCampaign(_campaignPhase) && !UserState.Instance.IsDragonOwned(dragonToUnlockInCampaign.Id))
		{
			labelSaveMe.gameObject.SetActive(true);
			cardLock.Card.transform.localScale = cardLock.Card.transform.localScale * 0.8f;
			cardLock.Card.bottomAnchor.Set(cardLock.Card.bottomAnchor.target, cardLock.Card.bottomAnchor.relative, 86f);
			cardLock.Card.leftAnchor.Set(cardLock.Card.leftAnchor.target, cardLock.Card.leftAnchor.relative, -37f);
			cardLock.Card.rightAnchor.Set(cardLock.Card.rightAnchor.target, cardLock.Card.rightAnchor.relative, -55f);
			cardUnlocked.Card.transform.localScale = cardUnlocked.Card.transform.localScale * 0.8f;
			cardUnlocked.Card.bottomAnchor.Set(cardUnlocked.Card.bottomAnchor.target, cardUnlocked.Card.bottomAnchor.relative, 131f);
			unlockedDragonShadow.gameObject.SetActive(true);
			dragonLoader.ReloadDragon(dragonToUnlockInCampaign.Id, 0, "GUILevel4", 85f, 145f, false);
		}
		else
		{
			labelSaveMe.gameObject.SetActive(false);
		}
		if (NodeMapHelper.IsPremiumEpisodeReadyToBuy(_campaignPhase.Id, _campaignUserState))
		{
			ReadyToBuy();
		}
		else
		{
			LockEpisode();
		}
		EventTrackerHelper.OpenPopupBuyEpisode(_campaignPhase.Id, NodeMapHelper.IsPremiumEpisodeReadyForTheUser(_campaignPhase.Id, _campaignUserState), num3, num4, num3 > 0 && num4 > 0);
	}

	private void ReadyToBuy()
	{
		widgetUnlockEpisode.gameObject.SetActive(false);
	}

	private void LockEpisode()
	{
		string text = GameData.Instance.GetPreviousCampaing(GAMEMODE.EPISODE, _campaignPhase.Id).Name;
		labelUnlockEpisode.SetKey("tid_lobby_pass_premium_episode", false, text);
		buttonUnlockEpisode.enabled = false;
		buttonUnlockEpisode.GetComponent<Collider>().enabled = false;
		buttonUnlockEpisode.GetComponent<UIWidget>().alpha = 0.6f;
		UILabel uILabel = coinLabel;
		bool flag = false;
		unlockLabelButton.applyGradient = flag;
		flag = flag;
		gemsLabel.applyGradient = flag;
		uILabel.applyGradient = flag;
		UILabel uILabel2 = coinLabel;
		Color color = new Color(0.4754f, 0.4754f, 0.4754f);
		unlockLabelButton.color = color;
		color = color;
		gemsLabel.color = color;
		uILabel2.color = color;
		UILabel uILabel3 = coinLabel;
		color = Color.white;
		unlockLabelButton.effectColor = color;
		color = color;
		gemsLabel.effectColor = color;
		uILabel3.effectColor = color;
		background.spriteName = "fr-potionsGray";
	}

	private void CalculateNeededResources()
	{
		needGems = false;
		needGold = false;
		ResourceData[] costPremiumEpisodes = _campaignPhase.CostPremiumEpisodes;
		if (costPremiumEpisodes == null || costPremiumEpisodes.Length <= 0)
		{
			return;
		}
		for (int i = 0; i < costPremiumEpisodes.Length; i++)
		{
			if (costPremiumEpisodes[i].TypeResource == GameResourcesManager.ResourceType.GOLD)
			{
				needGold = true;
				costGold = costPremiumEpisodes[i].Value;
			}
			else if (costPremiumEpisodes[i].TypeResource == GameResourcesManager.ResourceType.GEMS)
			{
				needGems = true;
				costGems = costPremiumEpisodes[i].Value;
			}
		}
	}

	public void Unlock()
	{
		TutorialManager.Instance.ThrowEvent();
		if (needGems && UserState.Instance.Gems < costGems && GameData.Instance.OfferManager.CheckNeedShowOffer(OfferData.TransactionType.EPISODE_BUY))
		{
			UIController.Instance.Push(POPUP_TYPE.FLASH_OFFER);
			PopupFlashOffer.Instance.GemsMissing = costGems - UserState.Instance.Gems;
			PopupFlashOffer.Instance.Trigger = OfferData.TransactionType.EPISODE_BUY;
		}
		else if (needGems && UserState.Instance.Gems < costGems)
		{
			NodemapScenesController.Instance.commonElementsObj.OpenNotEnough(NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_GEMS, OfferData.TransactionType.EPISODE_BUY, costGems);
		}
		else if (needGold && UserState.Instance.Coins < costGold)
		{
			NodemapScenesController.Instance.commonElementsObj.OpenNotEnough(NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_COINS, OfferData.TransactionType.EPISODE_BUY, costGold);
		}
		else
		{
			EpisodeBought();
		}
	}

	public void EpisodeBought()
	{
		if (UIController.Instance != null)
		{
			UIController.Instance.ShowTopBlockScreen();
		}
		MasterAudio.PlaySoundAndForget("UIUnlockBoss");
		if (_callbackUnlock != null)
		{
			_callbackUnlock();
		}
		base.OnClose();
	}

	public override void OnClose()
	{
		base.OnClose();
		if (needGems && UserState.Instance.Gems < costGems)
		{
			if (GameData.Instance.OfferManager.CheckNeedShowOffer(OfferData.TransactionType.EPISODE_BUY_CLOSE))
			{
				UIController.Instance.Push(POPUP_TYPE.FLASH_OFFER);
				PopupFlashOffer.Instance.GemsMissing = costGems - UserState.Instance.Gems;
				PopupFlashOffer.Instance.Trigger = OfferData.TransactionType.EPISODE_BUY_CLOSE;
			}
			else if (SharedDataDragon.Instance.CanRecommendFacebookConnect())
			{
				UserState.Instance.ShowFacebookGift(PopupFacebookGiftController.Mode.Recommendation);
			}
		}
	}
}
