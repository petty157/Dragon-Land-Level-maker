using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InitScreenWorldCellController : CardAssetReferenceComponent
{
	public GAMEMODE GameMode;

	public UILabel title;

	public UILabel desc;

	public UILabel descSaveMe;

	public UILabel collected;

	public UITexture comingSoonText;

	public UILabel comingSoon;

	public GameObject unlocked;

	public GameObject locked;

	public GameObject locker;

	public UIFlare WhiteFlare;

	public GameObject Crystal;

	public UILabel CrystalLabel;

	public GameObject ContainerDragonToUnlock;

	public ContainerDragonBookSkin dragonBookController;

	public UISprite BadgeCompletedLevel;

	public UIWidget BadgePerfect;

	public GameObject premiumLocker;

	public ColorTintCrystalSprite ColorTintCrystal;

	private string _id;

	private CampaignPhaseData _campaign;

	private CampaignPhaseUserState _campaignUserState;

	private bool _campaginLocked;

	private InitScreenUIController.SwapCard _swapCard;

	private GameObject _cardPrefab;

	private SkinsDragon _skinDragon;

	public string IdCampaing
	{
		get
		{
			return _id;
		}
	}

	public void InitComingSoon(GAMEMODE gameMode = GAMEMODE.NONE)
	{
		SetupCardTexture("card_" + gameMode, "card_coming_soon_locked");
		loadingSprite.SetActive(false);
		Card.color = Color.grey;
		title.color = Card.color;
		base.gameObject.GetComponent<UIButton>().onClick.Clear();
		base.gameObject.GetComponent<UIButton>().onWaitClick.Clear();
		unlocked.SetActive(false);
		locked.SetActive(false);
		locker.SetActive(false);
		if (desc != null)
		{
			desc.gameObject.SetActive(false);
		}
		if (descSaveMe != null)
		{
			descSaveMe.gameObject.SetActive(false);
		}
		comingSoonText.gameObject.SetActive(true);
		comingSoon.SetKey("tid_coming_soon");
		if (gameMode != GAMEMODE.NONE)
		{
			title.SetKey("tid_initScreen_title_" + gameMode, true);
		}
		DisableCrystal();
	}

	private bool HasDragonToUnlock()
	{
		return GameData.Instance.HasDragonToUnlockInCampaign(_campaign) && !UserState.Instance.IsDragonOwned(GameData.Instance.GetDragonToUnlockInCampaign(_campaign).Id);
	}

	private void ConfigureFreeEpisodes(CampaignPhaseUserState campaignUserState)
	{
		if (campaignUserState != null)
		{
			_campaginLocked = campaignUserState.IsLocked;
			if (!campaignUserState.StatusChanged)
			{
				_campaginLocked = campaignUserState.IsLocked;
				if (_campaginLocked)
				{
					Card.color = Color.grey;
					title.color = Card.color;
				}
				unlocked.SetActive(!_campaginLocked);
				locked.SetActive(_campaginLocked);
				locker.SetActive(_campaginLocked);
			}
			if (HasDragonToUnlock())
			{
				locked.SetActive(false);
				ContainerDragonToUnlock.SetActive(true);
				dragonBookController.SetSkinDragon(_skinDragon);
			}
		}
		SetLabels(campaignUserState);
		if (_campaginLocked)
		{
			DisableCrystal();
		}
		else
		{
			SetBadgeCompleted(campaignUserState);
			SetBadgePerfect();
			SetCrystalLabel();
		}
		TintCrystal();
	}

	private void ConfigurePremiumEpisode(CampaignPhaseUserState campaignUserState)
	{
		if (campaignUserState != null)
		{
			_campaginLocked = campaignUserState.IsLocked;
			if (premiumLocker != null)
			{
				premiumLocker.SetActive(_campaginLocked);
			}
			if (!campaignUserState.StatusChanged)
			{
				_campaginLocked = campaignUserState.IsLocked;
				locked.SetActive(_campaginLocked);
			}
			if (HasDragonToUnlock())
			{
				locked.SetActive(false);
				ContainerDragonToUnlock.SetActive(true);
				dragonBookController.SetSkinDragon(_skinDragon);
			}
		}
		SetLabels(campaignUserState);
		TintCrystal();
	}

	private void ConfigureComingSoonCard()
	{
		title.color = Card.color;
		base.gameObject.GetComponent<UIButton>().onClick.Clear();
		base.gameObject.GetComponent<UIButton>().onWaitClick.Clear();
		if (unlocked != null)
		{
			unlocked.SetActive(false);
		}
		if (locked != null)
		{
			locked.SetActive(false);
		}
		if (locker != null)
		{
			locker.SetActive(false);
		}
		if (premiumLocker != null)
		{
			premiumLocker.gameObject.SetActive(false);
		}
		if (title != null)
		{
			title.gameObject.SetActive(false);
		}
		if (desc != null)
		{
			desc.gameObject.SetActive(false);
		}
		if (descSaveMe != null)
		{
			descSaveMe.gameObject.SetActive(false);
		}
		if (comingSoonText != null)
		{
			comingSoonText.gameObject.SetActive(true);
		}
		if (comingSoon != null)
		{
			comingSoon.SetKey("tid_coming_soon");
		}
		SetLabels(null);
		DisableCrystal();
	}

	public void Init(GAMEMODE gameMode, string campaignId, CampaignPhaseUserState campaignUserState, InitScreenUIController.SwapCard swapCard, GameObject cardPrefab)
	{
		GameMode = gameMode;
		_id = campaignId;
		_cardPrefab = cardPrefab;
		_swapCard = swapCard;
		_campaignUserState = campaignUserState;
		_campaign = GetCampaignData(campaignId);
		if (HasDragonToUnlock())
		{
			_skinDragon = GameData.Instance.GetDragonSkinByDragonIdAndSkinId(GameData.Instance.GetDragonToUnlockInCampaign(_campaign).Id, 0);
		}
		string cardName = _campaign.CardName;
		if (string.IsNullOrEmpty(cardName))
		{
			cardName = "card_" + _campaign.Id;
		}
		string defaultCardName = "card_little_coming_soon";
		if (NodeMapHelper.IsPremiumEpisodeLock(campaignId, campaignUserState) && _campaign.IsAvailable)
		{
			cardName = NodeMapHelper.SetupPremiumEpisodeCardName(cardName);
			defaultCardName = "card_coming_soon_locked";
		}
		else if (!_campaign.IsAvailable)
		{
			defaultCardName = "card_coming_soon_locked";
		}
		SetupCardTexture(cardName, defaultCardName);
		if (_campaign.IsAvailable)
		{
			if (NodeMapHelper.IsPremiumEpisodeLock(campaignId, campaignUserState))
			{
				ConfigurePremiumEpisode(campaignUserState);
			}
			else
			{
				ConfigureFreeEpisodes(campaignUserState);
			}
		}
		else
		{
			ConfigureComingSoonCard();
		}
		TintCrystal();
	}

	private void TintCrystal()
	{
		if (ColorTintCrystal != null)
		{
			ColorTintCrystal.TintCrystal(_campaign.Id);
		}
	}

	private void SetBadgeCompleted(CampaignPhaseUserState campaignUserState)
	{
		BadgeCompletedLevel.gameObject.SetActive(campaignUserState.IsComplete);
	}

	private void SetBadgePerfect()
	{
		Dictionary<GameResourcesManager.ResourceType, int> allSpawnResourcesByEpisode = GameData.Instance.GetAllSpawnResourcesByEpisode(GameMode, _campaign.Id);
		int num = allSpawnResourcesByEpisode[GameResourcesManager.ResourceType.RED_CRYSTAL];
		Dictionary<GameResourcesManager.ResourceType, int> allPickedSpawnResourcesByEpisode = UserState.Instance.GetAllPickedSpawnResourcesByEpisode(GameMode, _campaign.Id);
		int num2 = allPickedSpawnResourcesByEpisode[GameResourcesManager.ResourceType.RED_CRYSTAL];
		BadgePerfect.gameObject.SetActive(num2 >= num);
	}

	private IEnumerator UnlockGameModeAnimation()
	{
		yield return new WaitForSeconds(0.5f);
		float time = 1f;
		StartCoroutine(ChangeColorFromTo(Card, time, Color.grey, Color.white));
		StartCoroutine(ChangeColorFromTo(title, time, Color.grey, Color.white));
		if (locker != null)
		{
			StartCoroutine(ChangeColorFromTo(locker.GetComponent<UIWidget>(), time, Color.white, Color.clear));
		}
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
		if (unlocked != null)
		{
			unlocked.SetActive(true);
		}
		if (locker != null)
		{
			locker.SetActive(false);
		}
	}

	public IEnumerator ChangeColorFromTo(UIWidget uiWidget, float fadeTime, Color colorFrom, Color colorTo)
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

	private CampaignPhaseData GetCampaignData(string id)
	{
		GAMEMODE gameMode = GameMode;
		if (gameMode == GAMEMODE.EPISODE)
		{
			return GameData.Instance.GetEpisode(id);
		}
		return null;
	}

	public void SetUnlock(CampaignPhaseUserState campaignUserState)
	{
		if (campaignUserState == null || !_campaign.IsAvailable)
		{
			return;
		}
		_campaginLocked = campaignUserState.IsLocked;
		if (campaignUserState.StatusChanged)
		{
			Card.color = new Color(0.5f, 0.5f, 0.5f);
			title.color = Card.color;
			if (unlocked != null)
			{
				unlocked.SetActive(false);
			}
			if (locked != null)
			{
				locked.SetActive(false);
			}
			if (locker != null)
			{
				locker.SetActive(true);
			}
			StartCoroutine(UnlockGameModeAnimation());
		}
	}

	private bool CheckFirstLevel()
	{
		int num = GameData.Instance.GetGlobalByKey("first_level_tutorial").Value.ToInt();
		if (UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, GameData.Instance.GetGlobalByKey("first_session_tutorial").Value) == num && TutorialManager.Instance.IsTutorialActive())
		{
			GameData.Instance.GameMode = GAMEMODE.EPISODE;
			GameData.Instance.SelectLevelContainerForCurrentGameMode(GameData.Instance.GetGlobalByKey("first_session_tutorial").Value);
			string sceneName = GameData.Instance.GetLevelById(num).SceneName;
			NodemapScenesController.Instance.ShowLoading(true);
			StartCoroutine(OnLoadLevelAsync(sceneName));
			return true;
		}
		return false;
	}

	private IEnumerator OnLoadLevelAsync(string levelName)
	{
		yield return null;
		ServiceLocator.Instance.LoadingManager.LoadLevelAsyncBundle(levelName);
	}

	public void setInitGameModeTutorial(GAMEMODE aType, string campaignId)
	{
		_id = campaignId;
		GameMode = aType;
	}

	public void Action()
	{
		TutorialManager.Instance.ThrowEvent();
		if (!CheckFirstLevel())
		{
			GAMEMODE gameMode = GameMode;
			if (gameMode == GAMEMODE.EPISODE)
			{
				GameData.Instance.GameMode = GAMEMODE.EPISODE;
				SharedDataDragon.Instance.GoToCampaignData = true;
				NodemapScenesController.Instance.EnterNodemap(_id);
			}
			else if (GameMode != GAMEMODE.NONE)
			{
				NodemapScenesController.Instance.OpenMode(GameMode);
			}
		}
	}

	public void OpenUnlockPremiumPopup()
	{
		TutorialManager.Instance.ThrowEvent();
		PopUpUnlockEpisode popUpUnlockEpisode = UIController.Instance.Push(POPUP_TYPE.PREMIUM_EPISODES) as PopUpUnlockEpisode;
		popUpUnlockEpisode.SetParameters(_campaign, _campaignUserState, BuyPremiumCard);
	}

	private void BuyPremiumCard()
	{
		int gems = 0;
		int gold = 0;
		ResourceData[] costPremiumEpisodes = _campaign.CostPremiumEpisodes;
		if (costPremiumEpisodes != null && costPremiumEpisodes.Length > 0)
		{
			for (int i = 0; i < costPremiumEpisodes.Length; i++)
			{
				if (costPremiumEpisodes[i].TypeResource == GameResourcesManager.ResourceType.GOLD)
				{
					gold = costPremiumEpisodes[i].Value;
				}
				else if (costPremiumEpisodes[i].TypeResource == GameResourcesManager.ResourceType.GEMS)
				{
					gems = costPremiumEpisodes[i].Value;
				}
			}
		}
		UserState.Instance.CampaignBought(gems, gold, _campaign.Id, "PremiumEpisodes");
		GameObject gameObject = Object.Instantiate(_cardPrefab);
		gameObject.name = base.gameObject.name;
		gameObject.GetComponent<InitScreenWorldCellController>().Init(GameMode, _campaign.Id, _campaignUserState, null, null);
		if (_swapCard != null)
		{
			_swapCard(gameObject.transform, base.transform);
		}
	}

	private void SetLabels(CampaignPhaseUserState campaignPhaseUserState)
	{
		if (_campaign == null)
		{
			return;
		}
		title.SetKey(_campaign.Name, true);
		if (descSaveMe != null)
		{
			descSaveMe.gameObject.SetActive(_campaginLocked);
		}
		if (!_campaginLocked)
		{
			return;
		}
		GAMEMODE gameMode = GameMode;
		if (gameMode == GAMEMODE.EPISODE)
		{
			if (HasDragonToUnlock())
			{
				locked.SetActive(false);
				ContainerDragonToUnlock.SetActive(true);
				SetCompleteLabel(descSaveMe, campaignPhaseUserState);
				dragonBookController.SetSkinDragon(_skinDragon);
			}
			else
			{
				SetCompleteLabel(desc, campaignPhaseUserState);
			}
		}
	}

	private void SetCompleteLabel(UILabel label, CampaignPhaseUserState campaignPhaseUserState)
	{
		CampaignPhaseData previousCampaing = GameData.Instance.GetPreviousCampaing(GameMode, _campaign.Id);
		if (previousCampaing != null)
		{
			if (campaignPhaseUserState != null && NodeMapHelper.IsPremiumEpisodeLock(_campaign.Id, campaignPhaseUserState))
			{
				label.SetKey("tid_lobby_pass_premium_episode", false, previousCampaing.Name);
			}
			else
			{
				label.SetKey("tid_lobby_pass_episode", false, previousCampaing.Name);
			}
		}
	}

	private void SetCrystalLabel()
	{
		Dictionary<GameResourcesManager.ResourceType, int> allSpawnResourcesByEpisode = GameData.Instance.GetAllSpawnResourcesByEpisode(GameMode, _campaign.Id);
		int num = allSpawnResourcesByEpisode[GameResourcesManager.ResourceType.RED_CRYSTAL];
		Dictionary<GameResourcesManager.ResourceType, int> allPickedSpawnResourcesByEpisode = UserState.Instance.GetAllPickedSpawnResourcesByEpisode(GameMode, _campaign.Id);
		int num2 = Mathf.Min(allPickedSpawnResourcesByEpisode[GameResourcesManager.ResourceType.RED_CRYSTAL], num);
		CrystalLabel.SetKey("tid_powerup_remaining_uses", false, num2.ToString(), num.ToString());
		if (num2 == num)
		{
			collected.SetKey("tid_episode_card_perfect");
		}
		else
		{
			collected.SetKey("Find");
		}
		TintCrystal();
	}

	private void DisableCrystal()
	{
		if (Crystal != null)
		{
			Crystal.SetActive(false);
		}
	}
}
