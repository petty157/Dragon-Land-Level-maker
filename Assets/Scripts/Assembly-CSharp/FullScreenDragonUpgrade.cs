using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using SocialPoint.Utils;
using UnityEngine;

public class FullScreenDragonUpgrade : ScreenController
{
	private const float kTimeProgressBar = 0.175f;

	public UITexture skillIcon;

	public UISprite specialAttackIcon;

	public UpgradeStatController HealthStat;

	public UpgradeStatController AttackDMGStat;

	public UILabel levelLabel;

	public UILabel levelMaxLabel;

	public UILabel dragonNameLabel;

	public UILabel maxLevelLabel;

	public UIButton buttonUpgrade;

	public UILabel buttonUpgradeLabel;

	public UILabel buttonUpgradeXPLabel;

	public UISprite DragonExpBar;

	public GameObject dragonElement;

	public GameObject containerDragon;

	public GameObject LoadingSprite;

	public Transform buttonParentTransform;

	public GameObject containerButtons;

	public UILabel expLabel;

	public UILabel LabelEvolveTimer;

	private int _dragonId;

	private DragonData _dragonData;

	private DragonUserState _dragonUser;

	private GameObject _dragon3D;

	private bool _isPrefabLoaded;

	private bool _isSkinLoaded;

	private GameObject _particleUpgradeBar;

	private GameObject _podium;

	private GameObject _particle;

	private bool _firstTime = true;

	private List<GameObject> _particles = new List<GameObject>();

	private FillBarController fbc;

	private ZoomRotateObject zoomRotate;

	private bool _appearEffectStarDragon;

	private List<GameObject> _confeti = new List<GameObject>();

	private int diffLevels;

	private bool _changeDragon;

	private bool _usedSpeedUp;

	private bool _globalSpeedUp;

	public CardFlipperController dragonCardFlipper;

	public CardFlipperController statsCardFlipper;

	public UISprite specialAttackBackIcon;

	public UILabel attackName;

	public UILabel attackDescription;

	public UITexture skillBackIcon;

	public UILabel skillName;

	public UILabel skillDescription;

	public ButtonUpgradeController bUC;

	public GameObject confeti;

	public UIGrid starDragonGrid;

	private bool _isInit;

	public static FullScreenDragonUpgrade Create()
	{
		GameObject original = Resources.Load("Popups/PopupDragonUpgrade") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		FullScreenDragonUpgrade component = gameObject.GetComponent<FullScreenDragonUpgrade>();
		component.Init();
		return component;
	}

	public override void Init()
	{
		if (!TutorialManager.Instance.IsTutorialActive())
		{
			UIController.Instance.HideTopBlockScreen();
		}
		base.Init();
	}

	private void OnEnable()
	{
		_globalSpeedUp = GameData.Instance.GetGlobalSettingsByKeyBool("use_speed_up", false);
		_firstTime = true;
		dragonCardFlipper.ForceShow(ShownObj.A);
		statsCardFlipper.ForceShow(ShownObj.A);
		containerButtons.SetActive(true);
		_isInit = true;
		ReloadData();
		ProxyPadController.Instance.PadNavigation.ReloadNavigationScreen(KScreenNavigationUI.kScreenUpgrade);
	}

	public void UpdateStats()
	{
		HealthStat.SetInfo(_dragonData.Id);
		AttackDMGStat.SetInfo(_dragonData.Id);
	}

	private bool CheckIfIpad()
	{
		float num = 0.75f;
		float num2 = (float)Screen.height / (float)Screen.width;
		return num == num2;
	}

	public override void ReloadData()
	{
		fbc = DragonExpBar.transform.parent.GetComponent<FillBarController>();
		bool flag = _dragonId != SharedDataDragon.Instance.dragonToUpgrade;
		_dragonId = SharedDataDragon.Instance.dragonToUpgrade;
		_dragonData = GameData.Instance.GetDragonById(_dragonId);
		_dragonUser = UserState.Instance.GetDragonOwnedById(_dragonId);
		if (flag)
		{
			fbc.Reset();
		}
		bUC.ReloadButton(_dragonId);
		UpdateStats();
		ReloadInfo();
		reloadUpgradeCoolDown(true);
		if (flag || _dragon3D == null)
		{
			ShowDragon();
		}
		else
		{
			ChangeSkin();
		}
		ShowSpecialAttack();
		UpdateBar();
		UpdateStarsDragon(_changeDragon || _isInit);
		_isInit = false;
		_changeDragon = false;
	}

	private void UpdateBar()
	{
		float num = (float)_dragonUser.GetCurrentLevelExperience() / (float)_dragonUser.GetNextLevelExperience();
		num = ((!_dragonUser.MaxLevel) ? num : 1f);
		fbc.SetStartSize(num, "GUILevel3");
		if (_dragonUser.MaxLevel)
		{
			expLabel.gameObject.SetActive(true);
			expLabel.SetKey("MaxLevel");
		}
		else
		{
			expLabel.gameObject.SetActive(true);
			expLabel.SetText(PrototypeHelper.FormatValueWithPoints(_dragonUser.GetCurrentLevelExperience()) + " XP");
		}
	}

	private void SwitchStar(int capStar, UISprite sprite)
	{
		switch (capStar)
		{
		case 0:
			sprite.spriteName = "ic-star_bronze";
			break;
		case 1:
			sprite.spriteName = "ic-star_silver";
			break;
		case 2:
			sprite.spriteName = "ic-rate";
			break;
		}
	}

	private void UpdateStarsDragon(bool updateStars = false)
	{
		if (!updateStars)
		{
			return;
		}
		foreach (Transform child in starDragonGrid.GetChildList())
		{
			Object.DestroyImmediate(child.gameObject);
		}
		int num = Mathf.Min(8, _dragonUser.CapEvolution);
		int capStar = num / 3;
		int num2 = num % 3;
		GameObject prefab = Resources.Load("StarDragonEffect") as GameObject;
		GameObject prefab2 = Resources.Load("StarDragon") as GameObject;
		for (int i = 0; i <= num2; i++)
		{
			GameObject gameObject = null;
			if (i == num2 && _appearEffectStarDragon)
			{
				gameObject = NGUITools.AddChild(starDragonGrid.gameObject, prefab);
				_appearEffectStarDragon = false;
			}
			else
			{
				gameObject = NGUITools.AddChild(starDragonGrid.gameObject, prefab2);
			}
			SwitchStar(capStar, gameObject.GetComponent<UISprite>());
		}
		starDragonGrid.Reposition();
	}

	public void SetButtonAndUpgradeInfoToStats()
	{
		HealthStat.SetButtonAndAmountInfo();
		AttackDMGStat.SetButtonAndAmountInfo();
	}

	public void ShowSpecialAttack()
	{
		specialAttackIcon.spriteName = _dragonData.SpecialAttackIcon;
		specialAttackBackIcon.spriteName = specialAttackIcon.spriteName;
		attackName.SetKey(_dragonData.SpecialAttackName);
		attackDescription.SetKey(_dragonData.SpecialAttackDescription);
	}

	public void ShowDragon()
	{
		InitLoading();
		if (_dragon3D != null)
		{
			Object.DestroyImmediate(_dragon3D);
		}
		if (_podium != null)
		{
			Object.DestroyImmediate(_podium);
		}
		if (_particle != null)
		{
			Object.DestroyImmediate(_particle);
		}
		_dragon3D = Object.Instantiate(ResourcesEx.Load(_dragonData.PrefabGUIName)) as GameObject;
		_dragon3D.transform.parent = containerDragon.transform;
		_dragon3D.transform.localPosition = Vector3.zero;
		_dragon3D.transform.localScale = Vector3.one * 130f;
		_dragon3D.transform.localRotation = Quaternion.Euler(Vector3.up * 121f);
		_dragon3D.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel2"));
		zoomRotate = _dragon3D.AddComponent<ZoomRotateObject>();
		SetupLoadingDragon();
		_particle = Object.Instantiate(Resources.Load("PFX_PodiumDragonBook")) as GameObject;
		_particle.transform.parent = containerDragon.transform;
		_particle.transform.localPosition = Vector3.zero;
		_particle.transform.localPosition += Vector3.forward * 350f;
		_particle.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel2"));
	}

	public void ChangeSkin()
	{
		SkinEffect component = _dragon3D.GetComponent<SkinEffect>();
		if (component != null)
		{
			component.LoadDefaultShader = true;
			component.ApplySkin(_dragonId, UserState.Instance.GetSelectedSkin(_dragonId));
		}
	}

	private void SetAnimationLevelUpgrade()
	{
		PlayAnimation();
		GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.DRAGON_LEVEL_UP, _dragon3D.transform.position + Vector3.up * 0.2f + Vector3.back, Quaternion.identity);
		gameObject.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel5"));
		_particles.Add(gameObject);
	}

	private void PlayAnimation()
	{
		if (_dragon3D != null)
		{
			Animator componentInChildren = _dragon3D.GetComponentInChildren<Animator>();
			if (componentInChildren != null)
			{
				componentInChildren.SetTrigger("LevelUp");
			}
		}
	}

	private void UpdateUpgradeDragon(int previousExpDragon, int previousMaxExpDragon, int previousLevel)
	{
		SetButtonAndUpgradeInfoToStats();
		if (_dragonUser.MaxLevel)
		{
			expLabel.gameObject.SetActive(true);
			expLabel.SetKey("MaxLevel");
		}
		else
		{
			expLabel.gameObject.SetActive(true);
			float value = _dragonUser.GetCurrentLevelExperience();
			if (_dragonUser.Level - previousLevel == 0)
			{
				expLabel.SetText(PrototypeHelper.FormatValueWithPoints(value) + " XP");
			}
			else
			{
				expLabel.SetText(PrototypeHelper.FormatValueWithPoints(previousMaxExpDragon) + " XP");
			}
		}
		float startValue = (float)previousExpDragon / (float)previousMaxExpDragon;
		float endValue = (float)_dragonUser.GetCurrentLevelExperience() / (float)_dragonUser.GetNextLevelExperience();
		diffLevels = _dragonUser.Level - previousLevel;
		if ((bool)_particleUpgradeBar)
		{
			Object.DestroyImmediate(_particleUpgradeBar);
			_particleUpgradeBar = null;
		}
		if (diffLevels > 0)
		{
			HealthStat.SetUpgradeLabel(_dragonUser.MaxHealth());
			AttackDMGStat.SetUpgradeLabel(_dragonUser.AttackDamage());
			levelLabel.SetText(GameData.Instance.GetDragonLevel(_dragonId).ToString());
			levelLabel.transform.parent.GetComponent<LevelBadgeController>().Bounce();
			levelMaxLabel.SetText("/ " + GameData.Instance.GetMaxLevel(_dragonId));
			if (GameData.Instance.MaxTierDragonEvolution(_dragonId))
			{
				maxLevelLabel.SetKey("tid_dragon_cap_level_up_more_dragons_text");
				bUC.ReloadButton(_dragonId);
			}
		}
		fbc.FinishFullBar = GameData.Instance.MaxTierDragonEvolution(_dragonId);
		fbc.SetSize(startValue, endValue, diffLevels, delegate
		{
			OnEndUpdateExperience();
		}, delegate
		{
			OnLevelReachedAction();
		});
		fbc.SetMarkBarTime(0f);
		reloadButtonInfo();
	}

	private void OnEndUpdateExperience()
	{
		if ((bool)_particleUpgradeBar)
		{
			Object.Destroy(_particleUpgradeBar);
			_particleUpgradeBar = null;
		}
		ReloadInfo();
		if (_firstTime)
		{
			_firstTime = false;
			return;
		}
		GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.DRAGON_LEVEL_UPGRADE, fbc.transform.position, Quaternion.identity);
		gameObject.transform.ChangeLayerAndChildrens(fbc.gameObject.layer);
		Object.Destroy(gameObject, 3f);
	}

	private void OnLevelReachedAction()
	{
		diffLevels--;
		if (diffLevels > 0)
		{
			int expNeededForLevel = GameData.Instance.DragonLevelExperience.GetExpNeededForLevel(_dragonUser.Level - diffLevels);
			expLabel.SetText(PrototypeHelper.FormatValueWithPoints(expNeededForLevel) + " XP");
		}
		else
		{
			float value = _dragonUser.GetCurrentLevelExperience();
			MakeEffectUpgradeDragon();
			GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.DRAGON_LEVEL_UPGRADE, buttonUpgrade.transform.position, Quaternion.identity);
			gameObject.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel3"));
			_particles.Add(gameObject);
			expLabel.SetText(PrototypeHelper.FormatValueWithPoints(value) + " XP");
		}
		if (_dragonUser.MaxLevel)
		{
			expLabel.gameObject.SetActive(true);
			expLabel.SetKey("MaxLevel");
		}
		MasterAudio.PlaySoundAndForget("ANDragonLevelUp");
		showDragonLevel();
		ReloadInfo();
	}

	public void PressBoostButton()
	{
		UIController.Instance.Push(POPUP_TYPE.BOOST_STAT);
	}

	public void showDragonSkill()
	{
		skillIcon.mainTexture = Resources.Load("SpecialSkills/" + GameData.Instance.GetSpecialSkillByDragonId(_dragonId).IconName) as Texture;
		skillBackIcon.mainTexture = skillIcon.mainTexture;
		skillName.SetKey("tid_dragon_skill_name_" + GameData.Instance.GetSpecialSkillByDragonId(_dragonId).Name);
		skillDescription.SetKey("tid_dragon_skill_desc_" + GameData.Instance.GetSpecialSkillByDragonId(_dragonId).Name);
	}

	public void showDragonLevel()
	{
		levelLabel.SetText((GameData.Instance.GetDragonLevel(_dragonId) - diffLevels).ToString());
		levelMaxLabel.SetText("/ " + GameData.Instance.GetMaxLevel(_dragonId));
		if (GameData.Instance.MaxTierDragonEvolution(_dragonId))
		{
			maxLevelLabel.SetKey("tid_dragon_cap_level_up_more_dragons_text");
			bUC.ReloadButton(_dragonId);
		}
	}

	public void OpenSkins()
	{
		NodemapScenesController.Instance.commonElementsObj.DragonBookSelector.OpenSkins(zoomRotate);
	}

	private IEnumerator OnClosePopUp(GameObject blockedToScreen)
	{
		yield return new WaitForSeconds(1f);
		Object.DestroyImmediate(blockedToScreen);
		OnClose();
	}

	private void ShowEvolveDragonInfo()
	{
		bUC.ReloadButton(_dragonId);
		UpdateEvolvingDragonByTime();
	}

	private void LateUpdate()
	{
		if (_globalSpeedUp)
		{
			UpdateEvolvingDragonByTime();
		}
	}

	private void UpdateWithoutSpeedUp()
	{
		TutorialManager.Instance.ThrowEvent();
		int costByDragon = GameData.Instance.GetCostByDragon(_dragonId);
		_usedSpeedUp = false;
		FeedDragon(costByDragon, GameResourcesManager.ResourceType.GEMS);
		int dragonEvolveTS = UserState.Instance.GetDragonEvolveTS(_dragonId);
		int time = dragonEvolveTS - (int)TimeUtils.GetTimestampDouble(TimeUtils.Now);
		StartDragonEvolutionAnimation(time, costByDragon);
	}

	private void UpdateWithSpeedUp()
	{
		if (UserState.Instance.IsDragonEvolving(_dragonId))
		{
			int dragonEvolveTS = UserState.Instance.GetDragonEvolveTS(_dragonId);
			int num = dragonEvolveTS - (int)TimeUtils.GetTimestampDouble(TimeUtils.Now);
			LabelEvolveTimer.gameObject.SetActive(dragonEvolveTS > DragonCapData.DefaultEvolutionTime);
			if (num > DragonCapData.DefaultEvolutionTime)
			{
				LabelEvolveTimer.SetText(PrototypeHelper.FormatTimeHourMinSec(num));
				bUC.ReloadGemsInfo(_dragonId);
			}
			if (num <= DragonCapData.DefaultEvolutionTime)
			{
				StartDragonEvolutionAnimation(num);
			}
		}
		else
		{
			LabelEvolveTimer.gameObject.SetActive(false);
		}
	}

	private void UpdateEvolvingDragonByTime()
	{
		if (_globalSpeedUp)
		{
			UpdateWithSpeedUp();
		}
		else
		{
			UpdateWithoutSpeedUp();
		}
	}

	private void StartDragonEvolutionAnimation(int time = 0, int gems = 0)
	{
		EventTrackerHelper.PopupUpgradeEvolveEnd(_usedSpeedUp, time, gems, _dragonData.Id, _dragonData.Name, _dragonUser.Level, _dragonUser.SelectedSkin, string.Empty, string.Empty, string.Empty);
		UserState.Instance.EvolveDragon(_dragonId, (!_globalSpeedUp) ? gems : GameData.Instance.GetGemsCostForSpeedUp(_dragonId));
		_usedSpeedUp = false;
		LabelEvolveTimer.gameObject.SetActive(false);
		bUC.ReloadButton(_dragonId);
		UpdateBar();
		reloadButtonInfo();
		GameObject gameObject = Object.Instantiate(confeti);
		_confeti.Add(gameObject);
		gameObject.gameObject.SetActive(true);
		gameObject.transform.parent = confeti.transform.parent;
		gameObject.transform.localPosition = Vector3.zero;
		_appearEffectStarDragon = true;
		UpdateStarsDragon(true);
		SetAnimationLevelUpgrade();
	}

	public void UpgradeDragon()
	{
		buttonUpgrade.isEnabled = false;
		int coins = Mathf.CeilToInt((float)_dragonUser.GetNextLevelExperience() / 2f);
		if (UserState.Instance.IsDragonEvolving(_dragonId) && _globalSpeedUp)
		{
			int gemsCostForSpeedUp = GameData.Instance.GetGemsCostForSpeedUp(_dragonId);
			if (UserState.Instance.Gems < gemsCostForSpeedUp)
			{
				int num = gemsCostForSpeedUp - UserState.Instance.Gems;
				if (GameData.Instance.OfferManager.CheckNeedShowOffer(OfferData.TransactionType.EVOLVE_SPEED_UP))
				{
					UIController.Instance.Push(POPUP_TYPE.FLASH_OFFER);
					PopupFlashOffer.Instance.GemsMissing = gemsCostForSpeedUp - UserState.Instance.Gems;
					PopupFlashOffer.Instance.Trigger = OfferData.TransactionType.EVOLVE_SPEED_UP;
				}
				else if (SharedDataDragon.Instance.CanRecommendFacebookConnect() && num <= GameData.Instance.GetFacebookGift().gemsAmount())
				{
					UserState.Instance.ShowFacebookGift(PopupFacebookGiftController.Mode.Recommendation);
				}
				else
				{
					NodemapScenesController.Instance.commonElementsObj.OpenNotEnough(NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_GEMS, OfferData.TransactionType.EVOLVE_SPEED_UP, gemsCostForSpeedUp);
				}
			}
			else
			{
				_usedSpeedUp = true;
				FeedDragon(gemsCostForSpeedUp, GameResourcesManager.ResourceType.GEMS);
				int dragonEvolveTS = UserState.Instance.GetDragonEvolveTS(_dragonId);
				int time = dragonEvolveTS - (int)TimeUtils.GetTimestampDouble(TimeUtils.Now);
				StartDragonEvolutionAnimation(time, gemsCostForSpeedUp);
			}
		}
		else if (GameData.Instance.MaxTierDragonEvolution(_dragonId) && _globalSpeedUp)
		{
			bUC.ReloadButton(_dragonId);
			PopUpEffectDragonCap popUpEffectDragonCap = UIController.Instance.Push(POPUP_TYPE.CAP_DRAGON) as PopUpEffectDragonCap;
			popUpEffectDragonCap.SetDragonId(_dragonId);
			popUpEffectDragonCap.SetCallbackEvolution(UpdateEvolvingDragonByTime);
		}
		else if (GameData.Instance.MaxTierDragonEvolution(_dragonId))
		{
			int costByDragon = GameData.Instance.GetCostByDragon(_dragonId);
			if (UserState.Instance.Gems < costByDragon)
			{
				int num2 = costByDragon - UserState.Instance.Gems;
				if (GameData.Instance.OfferManager.CheckNeedShowOffer(OfferData.TransactionType.EVOLVE_SPEED_UP))
				{
					UIController.Instance.Push(POPUP_TYPE.FLASH_OFFER);
					PopupFlashOffer.Instance.GemsMissing = costByDragon - UserState.Instance.Gems;
					PopupFlashOffer.Instance.Trigger = OfferData.TransactionType.EVOLVE_SPEED_UP;
				}
				else if (SharedDataDragon.Instance.CanRecommendFacebookConnect() && num2 <= GameData.Instance.GetFacebookGift().gemsAmount())
				{
					UserState.Instance.ShowFacebookGift(PopupFacebookGiftController.Mode.Recommendation);
				}
				else
				{
					NodemapScenesController.Instance.commonElementsObj.OpenNotEnough(NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_GEMS, OfferData.TransactionType.EVOLVE_SPEED_UP, costByDragon);
				}
			}
			else
			{
				TutorialManager.Instance.ThrowEvent();
				bUC.ReloadButton(_dragonId);
				PopUpEffectDragonCap popUpEffectDragonCap2 = UIController.Instance.Push(POPUP_TYPE.CAP_DRAGON) as PopUpEffectDragonCap;
				popUpEffectDragonCap2.SetDragonId(_dragonId);
				popUpEffectDragonCap2.SetCallbackEvolution(UpdateEvolvingDragonByTime);
			}
		}
		else if (UserState.Instance.Coins < coins)
		{
			NodemapScenesController.Instance.commonElementsObj.OpenNotEnough(NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_COINS, OfferData.TransactionType.LEVEL_UP, coins);
		}
		else
		{
			dragonCardFlipper.AddFinishCallback(delegate
			{
				BuyUpgradeDragon(coins);
			});
			statsCardFlipper.FlipTo(ShownObj.A);
			dragonCardFlipper.FlipTo(ShownObj.A);
		}
		buttonUpgrade.isEnabled = true;
	}

	private void BuyUpgradeDragon(int coins)
	{
		dragonCardFlipper.RemoveCallback();
		int currentLevelExperience = _dragonUser.GetCurrentLevelExperience();
		int nextLevelExperience = _dragonUser.GetNextLevelExperience();
		int level = _dragonUser.Level;
		UserState.Instance.AddExperienceToDragon(_dragonData.Id, false, true, Mathf.CeilToInt((float)_dragonUser.GetNextLevelExperience() / 2f), "g", coins.ToString(), coins);
		TutorialManager.Instance.ThrowEvent();
		UserState.Instance.RemoveCoins(coins, true, "Dragon_Upgrade", _dragonData.Name);
		reloadUpgradeCoolDown(false);
		FeedDragon(coins, GameResourcesManager.ResourceType.GOLD);
		UpdateUpgradeDragon(currentLevelExperience, nextLevelExperience, level);
		MasterAudio.PlaySoundAndForget("EFBuyCoins");
	}

	private void FeedDragon(int coins, GameResourcesManager.ResourceType type)
	{
		GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.DRAGON_LEVEL_UPGRADE_COINS, Vector3.zero + Vector3.forward, Quaternion.identity, buttonParentTransform.GetComponentInChildren<UIPanel>().transform, LayerMask.NameToLayer("GUILevel3"));
		gameObject.transform.localScale = Vector3.one;
		UILabel componentInChildren = gameObject.GetComponentInChildren<UILabel>();
		if (componentInChildren != null)
		{
			componentInChildren.SetText("-" + PrototypeHelper.FormatValueWithPoints(coins));
		}
		UISprite componentInChildren2 = gameObject.GetComponentInChildren<UISprite>();
		if (componentInChildren2 != null)
		{
			componentInChildren2.spriteName = GameResourcesManager.GetIconResource(type);
		}
		Object.Destroy(gameObject, 1f);
	}

	private void MakeEffectUpgradeDragon()
	{
		SetAnimationLevelUpgrade();
	}

	private void ReloadInfo()
	{
		_dragonData = GameData.Instance.GetDragonById(_dragonId);
		dragonNameLabel.SetKey(_dragonData.Name);
		showDragonLevel();
		showDragonSkill();
		reloadButtonInfo();
	}

	private void reloadUpgradeCoolDown(bool forceInstantBar)
	{
		if (forceInstantBar)
		{
			Vector3 localScale = DragonExpBar.transform.localScale;
			DragonExpBar.transform.localScale = localScale;
		}
	}

	private void reloadButtonInfo()
	{
		if (UserState.Instance.IsDragonEvolving(_dragonId))
		{
			buttonUpgrade.gameObject.SetActive(true);
			int num = GameData.Instance.NextMaxLevelDragonEvolution(_dragonId);
			maxLevelLabel.SetKey("tid_dragon_upgrade_evolving", false, _dragonData.Name, num.ToString());
			return;
		}
		if (UserState.Instance.IsMaxLevel(_dragonId))
		{
			buttonUpgrade.gameObject.SetActive(false);
			if (!GameData.Instance.MaxTierDragonEvolution(_dragonId))
			{
				maxLevelLabel.SetKey("tid_max_level_reached");
			}
			fbc.SetStartSize(1f, "GUILevel3");
			return;
		}
		buttonUpgrade.gameObject.SetActive(true);
		buttonUpgradeLabel.SetText(PrototypeHelper.FormatValueWithPoints(Mathf.CeilToInt((float)_dragonUser.GetNextLevelExperience() / 2f)));
		if (!GameData.Instance.MaxTierDragonEvolution(_dragonId))
		{
			maxLevelLabel.SetKey("tid_max_level_x", false, GameData.Instance.GetMaxLevel(_dragonUser.Id).ToString());
		}
	}

	public void ClosePopupButton()
	{
		UIController.Instance.UnlockCamera();
		OnClose();
	}

	private void OnDisable()
	{
		for (int i = 0; i < _confeti.Count; i++)
		{
			if (_confeti[i] != null)
			{
				Object.Destroy(_confeti[i]);
			}
		}
		for (int j = 0; j < _particles.Count; j++)
		{
			if (_particles[j] != null)
			{
				ParticleSystem[] componentsInChildren = _particles[j].GetComponentsInChildren<ParticleSystem>();
				ParticleManager.Instance.StopParticles(componentsInChildren);
			}
		}
		OnClose();
	}

	private void OnDestroy()
	{
		if ((bool)_dragon3D)
		{
			Object.DestroyImmediate(_dragon3D);
		}
		if ((bool)_podium)
		{
			Object.DestroyImmediate(_podium);
		}
		if ((bool)_particle)
		{
			Object.DestroyImmediate(_particle);
		}
	}

	private void InitLoading()
	{
		_isPrefabLoaded = false;
		_isSkinLoaded = false;
		EnableLoading(true);
	}

	private void PrefabLoaded()
	{
		_isPrefabLoaded = true;
		EvaluateLoading();
	}

	private void SkinLoaded()
	{
		_isSkinLoaded = true;
		EvaluateLoading();
	}

	private void EvaluateLoading()
	{
		if (_isPrefabLoaded && _isSkinLoaded)
		{
			EnableLoading(false);
		}
	}

	private void EnableLoading(bool enable)
	{
		if (LoadingSprite != null)
		{
			LoadingSprite.SetActive(enable);
		}
	}

	private void SetupLoadingDragon()
	{
		if (!(_dragon3D != null))
		{
			return;
		}
		PrefabReferenceComponent componentInChildrenRecursive = PrototypeHelper.GetComponentInChildrenRecursive<PrefabReferenceComponent>(_dragon3D.transform);
		if (componentInChildrenRecursive != null)
		{
			if (componentInChildrenRecursive.IsAssetLoaded)
			{
				_isPrefabLoaded = true;
				EvaluateLoading();
			}
			else
			{
				componentInChildrenRecursive.AssetLoadedEvent += PrefabLoaded;
			}
		}
		SkinEffect component = _dragon3D.GetComponent<SkinEffect>();
		if (component != null)
		{
			component.LoadDefaultShader = true;
			if (component.IsAssetLoaded)
			{
				_isSkinLoaded = true;
				EvaluateLoading();
			}
			else
			{
				component.AssetLoadedEvent += SkinLoaded;
			}
		}
	}

	public void UpChangeDragon()
	{
		int shopOrder = GameData.Instance.GetShopOrder(_dragonId);
		shopOrder++;
		shopOrder %= GameData.Instance.GetDragonCount();
		int idDragonByShopOrder = GameData.Instance.GetIdDragonByShopOrder(shopOrder);
		while (!UserState.Instance.GetDragonsOwned.ContainsKey(idDragonByShopOrder))
		{
			shopOrder++;
			shopOrder %= GameData.Instance.GetDragonCount();
			idDragonByShopOrder = GameData.Instance.GetIdDragonByShopOrder(shopOrder);
		}
		ChangeDragon(idDragonByShopOrder);
	}

	public void DownChangeDragon()
	{
		int shopOrder = GameData.Instance.GetShopOrder(_dragonId);
		shopOrder--;
		if (shopOrder < 0)
		{
			shopOrder = GameData.Instance.GetDragonCount() - 1;
		}
		int idDragonByShopOrder = GameData.Instance.GetIdDragonByShopOrder(shopOrder);
		while (!UserState.Instance.GetDragonsOwned.ContainsKey(idDragonByShopOrder))
		{
			shopOrder--;
			if (shopOrder < 0)
			{
				shopOrder = GameData.Instance.GetDragonCount() - 1;
			}
			idDragonByShopOrder = GameData.Instance.GetIdDragonByShopOrder(shopOrder);
		}
		ChangeDragon(idDragonByShopOrder);
	}

	private void ChangeDragon(int dragonId)
	{
		_changeDragon = true;
		HealthStat.Reset();
		AttackDMGStat.Reset();
		SharedDataDragon.Instance.dragonToUpgrade = dragonId;
		NodemapScenesController.Instance.OpenUpgradeDragon();
	}

	public override void OnBack()
	{
		NodemapScenesController.Instance.InitScreenUI.OnBack();
	}
}
