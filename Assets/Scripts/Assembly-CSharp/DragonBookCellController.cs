using UnityEngine;

public class DragonBookCellController : MonoBehaviour
{
	private const float kScaleDragon = 105f;

	public GameObject DragonObj;

	public GameObject NoDragonObj;

	public GameObject upgradeButton;

	public GameObject loadingSprite;

	public UILabel levelLabel;

	public UILabel nameLabel;

	public GameObject containerDragon;

	public GameObject selectDragonSprite;

	public BadgePotionExpController badgeExp;

	public UISprite cannotUseBackground;

	public UISprite grassBack;

	public UISprite grassFront;

	public UISprite skillFront;

	public UITexture textureSkill;

	private UIButton _button;

	private DragonUserState dus;

	private ItemData _itemData;

	private DragonBookBottomSelector dbbs;

	private int SkinId;

	private GameObject _dragon3D;

	private bool _isPrefabLoaded;

	private bool _isSkinLoaded;

	private bool inGame;

	private bool inPopupPlay;

	private bool isBooster;

	private bool isSkin;

	private bool inMPTournament;

	public UISprite statSprite;

	public UILabel amountStat;

	public UIButton Button
	{
		get
		{
			if (_button == null)
			{
				_button = GetComponent<UIButton>();
			}
			return _button;
		}
	}

	public void Init(int inde, DragonUserState aDus, int skinsID, DragonBookBottomSelector adbbs)
	{
		if (statSprite != null)
		{
			statSprite.gameObject.SetActive(false);
		}
		dus = aDus;
		dbbs = adbbs;
		SkinId = skinsID;
		if (aDus != null)
		{
			Object.Destroy(NoDragonObj);
			if (badgeExp != null)
			{
				if (!inGame && !inPopupPlay && !inMPTournament && !isSkin)
				{
					badgeExp.AskBadge(aDus.Id);
				}
				else
				{
					badgeExp.gameObject.SetActive(false);
				}
			}
			cannotUseBackground.gameObject.SetActive(!UserState.Instance.HasSkinOwned(dus.DragonDataRef, skinsID));
			Transform child = upgradeButton.transform.GetChild(0);
			child.GetComponent<UILabel>().SetKey("UpgradeDragon");
		}
		else
		{
			Object.Destroy(DragonObj);
		}
		base.gameObject.GetComponent<UIButton>().ApplyAllChildren = true;
		if (aDus != null)
		{
			levelLabel.SetText(aDus.Level.ToString());
			nameLabel.SetKey(aDus.DragonDataRef.Name);
			if (ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
			{
				selectDragonSprite.SetActive(false);
			}
			else if (isSkin)
			{
				selectDragonSprite.SetActive(skinsID == aDus.SelectedSkin && (inPopupPlay || inGame || isSkin));
			}
			else
			{
				selectDragonSprite.SetActive(aDus.Id == UserState.Instance.CurrentDragonID && (inPopupPlay || inGame || isSkin));
			}
			ReloadDragon(skinsID);
		}
	}

	public void InitBooster(int inde, ItemData itemData, DragonBookBottomSelector adbbs)
	{
		dbbs = adbbs;
		_itemData = itemData;
		isBooster = true;
		Object.Destroy(NoDragonObj);
		loadingSprite.SetActive(false);
		_dragon3D = Object.Instantiate(ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath(_itemData.PrefabName, ResourcesFolderPathHelper.BOOSTERS))) as GameObject;
		_dragon3D.transform.parent = containerDragon.transform;
		_dragon3D.transform.localPosition = Vector3.up * 123f;
		_dragon3D.transform.localScale = Vector3.one * 110f;
		_dragon3D.transform.localRotation = Quaternion.Euler(-10f, 25f, -5f);
		_dragon3D.transform.ChangeLayerAndChildrens(DLUIController.GUILayer3);
		InitializeBooster component = _dragon3D.GetComponent<InitializeBooster>();
		component.SetUse(InitializeBooster.BoosterUse.GUI);
		if (UserState.Instance.GetAmountItem(_itemData.Id) <= 0)
		{
			upgradeButton.SetActive(false);
			cannotUseBackground.gameObject.SetActive(true);
			grassFront.gameObject.SetActive(false);
			grassBack.gameObject.SetActive(false);
		}
		else
		{
			upgradeButton.SetActive(true);
			cannotUseBackground.gameObject.SetActive(false);
			grassFront.gameObject.SetActive(true);
			grassBack.gameObject.SetActive(true);
		}
		levelLabel.SetText("x" + UserState.Instance.GetAmountItem(_itemData.Id));
		nameLabel.SetKey(_itemData.Name);
		selectDragonSprite.SetActive(false);
	}

	public void InitInGame(int inde, DragonUserState aDus, DragonBookBottomSelector adbbs)
	{
		inGame = true;
		Init(inde, aDus, aDus.SelectedSkin, adbbs);
		Transform child = upgradeButton.transform.GetChild(0);
		child.GetComponent<UILabel>().SetKey("tid_dragon_selector_change");
		skillFront.gameObject.SetActive(true);
		textureSkill.mainTexture = Resources.Load("SpecialSkills/" + GameData.Instance.GetSpecialSkillByDragonId(aDus.Id).IconName) as Texture;
	}

	public void InitInGameBooster(int inde, ItemData itemData, DragonBookBottomSelector adbbs)
	{
		inGame = true;
		InitBooster(inde, itemData, adbbs);
		Transform child = upgradeButton.transform.GetChild(0);
		child.GetComponent<UILabel>().SetKey("Use");
	}

	public void InitInPopupPlay(int inde, DragonUserState aDus, DragonBookBottomSelector adbbs, DragonRequirements req)
	{
		inPopupPlay = true;
		Init(inde, aDus, aDus.SelectedSkin, adbbs);
		if (req.IsStatRequirement())
		{
			statSprite.gameObject.SetActive(true);
			statSprite.spriteName = PrototypeHelper.GetSpriteNameGivenRequirement(req, aDus, true);
			statSprite.keepAspectRatio = UIWidget.AspectRatioSource.Free;
			statSprite.width = statSprite.atlas.GetSprite(statSprite.spriteName).width * statSprite.height / statSprite.atlas.GetSprite(statSprite.spriteName).height;
			switch (req.StatRequirement)
			{
			case DragonRequirements.Requirement.LIFE:
				amountStat.SetText(aDus.MaxHealth().ToString());
				break;
			case DragonRequirements.Requirement.ATTACK_DMG:
				amountStat.SetText(aDus.AttackDamage().ToString());
				break;
			}
		}
		Transform child = upgradeButton.transform.GetChild(0);
		child.GetComponent<UILabel>().SetKey("tid_dragon_selector_change");
	}

	public void InitInTournamentController(int inde, DragonUserState aDus, DragonBookBottomSelector adbbs)
	{
		inMPTournament = true;
		Init(inde, aDus, aDus.SelectedSkin, adbbs);
		Transform child = upgradeButton.transform.GetChild(0);
		child.GetComponent<UILabel>().SetKey("tid_dragon_selector_change");
	}

	public void InitInSkinSelector(int inde, DragonUserState aDus, int skinId, DragonBookBottomSelector adbbs)
	{
		isSkin = true;
		Init(inde, aDus, skinId, adbbs);
		Transform child = upgradeButton.transform.GetChild(0);
		if (UserState.Instance.HasSkinOwned(GameData.Instance.GetDragonById(dus.Id), SkinId))
		{
			child.GetComponent<UILabel>().SetKey("tid_dragon_selector_change");
		}
		else
		{
			child.GetComponent<UILabel>().SetKey("UnlockFirstInShop");
		}
		nameLabel.SetKey(GameData.Instance.GetDragonSkinByDragonIdAndSkinId(aDus.Id, skinId).Name);
	}

	public void ReloadDragon(int skinID = 0)
	{
		DragonData dragonById = GameData.Instance.GetDragonById(dus.Id);
		containerDragon.transform.localScale = Vector3.one;
		while (containerDragon.transform.childCount > 0)
		{
			Object.DestroyImmediate(containerDragon.transform.GetChild(0).gameObject);
		}
		containerDragon.transform.localRotation = Quaternion.identity;
		InitLoading();
		_dragon3D = Object.Instantiate(ResourcesEx.Load(dragonById.PrefabGUIName)) as GameObject;
		_dragon3D.transform.parent = containerDragon.transform;
		_dragon3D.transform.localPosition = Vector3.zero;
		_dragon3D.transform.localScale = Vector3.one * 105f;
		_dragon3D.transform.localRotation = Quaternion.Euler(Vector3.up * 121f);
		_dragon3D.transform.ChangeLayerAndChildrens((!inGame) ? LayerMask.NameToLayer("GUILevel8") : LayerMask.NameToLayer("GUILevel3"));
		SkinEffect component = _dragon3D.GetComponent<SkinEffect>();
		if (component != null)
		{
			component.LoadDefaultShader = true;
			component.ApplySkin(dragonById.Id, skinID);
		}
		SetupLoadingDragon();
	}

	private void InitLoading()
	{
		_isPrefabLoaded = false;
		_isSkinLoaded = false;
		loadingSprite.SetActive(true);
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
			if (componentInChildrenRecursive.IsAssetReadyAndCached)
			{
				PrefabLoaded();
			}
			else
			{
				componentInChildrenRecursive.AssetDependentEvent += PrefabLoaded;
			}
		}
		SkinEffect component = _dragon3D.GetComponent<SkinEffect>();
		if (component != null)
		{
			component.LoadDefaultShader = true;
			if (component.IsAssetLoaded)
			{
				SkinLoaded();
			}
			else
			{
				component.AssetLoadedEvent += SkinLoaded;
			}
		}
	}

	private void PrefabLoaded()
	{
		_isPrefabLoaded = true;
		Animator componentInChildrenRecursive = PrototypeHelper.GetComponentInChildrenRecursive<Animator>(_dragon3D.transform);
		if (componentInChildrenRecursive != null)
		{
			componentInChildrenRecursive.updateMode = AnimatorUpdateMode.UnscaledTime;
		}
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
			loadingSprite.SetActive(false);
		}
	}

	public void SelectDragon()
	{
		if (TutorialManager.Instance.IsTutorialActive() && !dbbs.CanPress)
		{
			return;
		}
		if (NoDragonObj != null)
		{
			if (!TutorialManager.Instance.IsTutorialActive())
			{
				if (UIController.Instance != null)
				{
					UIController.Instance.RegisterBackButtonToUIController();
				}
				OpenShop(SHOP_KIND.DRAGONS);
			}
		}
		else if (_isPrefabLoaded)
		{
			UpgradeDragon();
		}
	}

	public void UnselectDragon()
	{
		selectDragonSprite.SetActive(false);
	}

	private void SelectSkin()
	{
		dbbs.deactivateCallback = delegate
		{
			UserState.Instance.SelectSkin(GameData.Instance.GetDragonById(dus.Id), SkinId);
			if (NodemapScenesController.Instance.DragonUpgradeIsValid && NodemapScenesController.Instance.DragonUpgradeScreenUI.gameObject.activeInHierarchy)
			{
				NodemapScenesController.Instance.DragonUpgradeScreenUI.ChangeSkin();
			}
		};
		dbbs.Close();
		ProxyPadController.Instance.PadNavigation.ReloadNavigationScreen(KScreenNavigationUI.kScreenUpgrade);
	}

	public void UpgradeDragon()
	{
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToUIController();
		}
		if (isSkin)
		{
			if (UserState.Instance.HasSkinOwned(GameData.Instance.GetDragonById(dus.Id), SkinId))
			{
				SelectSkin();
			}
			else
			{
				OpenShop(SHOP_KIND.DRAGON_SKINS);
			}
		}
		else if (inMPTournament)
		{
			UserState.Instance.ChangeDragon(dus.Id);
			dbbs.Close();
			NodemapScenesController.Instance.MultiPlayerRankingUI.ReloadData();
		}
		else if (inPopupPlay)
		{
			UserState.Instance.ChangeDragon(dus.Id);
			dbbs.Close();
			if (SharedDataDragon.Instance.nodeMapController != null)
			{
				SharedDataDragon.Instance.nodeMapController.OnReloadDragon();
			}
			Object.FindObjectOfType<PopUpEffectPlay>().ReloadInfo(UserState.Instance.CurrentDragonID);
			ProxyPadController.Instance.PadNavigation.UnLoadPopUp();
			ProxyPadController.Instance.PadNavigation.LoadPopUp(KScreenNavigationUI.kPopUpPlay);
		}
		else if (!inGame)
		{
			TutorialManager.Instance.ThrowEvent();
			SharedDataDragon.Instance.dragonToUpgrade = dus.Id;
			dbbs.deactivateCallback = delegate
			{
				NodemapScenesController.Instance.OpenUpgradeDragon();
			};
			dbbs.Close();
		}
		else if (isBooster)
		{
			TutorialManager.Instance.CheckSkipTutorial(TutorialManager.Tutorials.BOOSTER_STORAGE);
			GameController.instance.PlayerUsedItem(_itemData);
			TutorialManager.Instance.ThrowEvent();
			dbbs.deactivateCallback = delegate
			{
				GUIMain.Instance.PauseGameWithPopup(false, true);
			};
			dbbs.Close();
		}
		else if (UserState.Instance.CurrentDragonID != dus.Id)
		{
			UserState.Instance.ChangeDragon(dus.Id, false);
			TutorialManager.Instance.ThrowEvent();
			ChangeDragonEffect changeDragonEffect = GameController.instance.gameObject.AddComponent<ChangeDragonEffect>();
			changeDragonEffect.IdNewDragon = dus.Id;
			GUIMain.Instance.PauseGameWithPopup(false, false);
			dbbs.Close();
			GUIMain.Instance.UpdateDragon(dus.Id);
			GameController.instance.UseDragon(dus.Id);
		}
		else if (UserState.Instance.CurrentDragonID == dus.Id)
		{
			dbbs.deactivateCallback = delegate
			{
				GUIMain.Instance.PauseGameWithPopup(false, true);
			};
			dbbs.Close();
		}
	}

	public void OpenShop(SHOP_KIND typeShop)
	{
		dbbs.deactivateCallback = delegate
		{
			if (!SharedDataDragon.Instance.nodeMapPopUpController.PopUpClicked)
			{
				TutorialManager.Instance.ThrowEvent();
				SharedDataDragon.Instance.ShopType = typeShop;
				NodemapScenesController.Instance.OpenShop();
			}
		};
		dbbs.Close();
	}
}
