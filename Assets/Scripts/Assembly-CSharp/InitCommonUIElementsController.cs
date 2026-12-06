using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class InitCommonUIElementsController : MonoBehaviour
{
	public GameObject topObjects;

	public GameObject bottomObjects;

	public GameObject backButton;

	public GameObject sideBar;

	public UILabel CoinsLabel;

	public UILabel GemsLabel;

	public CrystalButtonAnimationController crbac;

	public HeartLivesTime HeartLivesTime;

	public bool updateGui = true;

	public DragonBookBottomSelector DragonBookSelector;

	public UIPanel PanelTopResources;

	public UIButton buttonShopCoins;

	public UIButton buttonShopGems;

	public UIButton buttonShopLives;

	public UILabel MessageCenterMessagesLabel;

	public UIWidget GemsWidget;

	public UIWidget CoinsWidget;

	public UIWidget HeartsWidget;

	public UIButton gatchaButton;

	public UITexture dragonSettings;

	public UITexture dragonLandLogo;

	public ShowSettingsController settings;

	public GameObject OfferBadge;

	public UILabel timeOffer;

	public GameObject ShopIcon;

	public GameObject PanelBadgeObject;

	private float _timeToFadeHeartPlusAnimation = 0.15f;

	private float _timeToMoveHeartAnimationWhileScaling = 0.2f;

	private float _timeToMoveHeartAnimation = 0.5f;

	public UnityEngine.Object particleToExplodeHeart;

	public void EnableTopBarShopButtons(bool enable)
	{
		if (enable)
		{
			buttonShopCoins.state = UIButtonColor.State.Normal;
			buttonShopGems.state = UIButtonColor.State.Normal;
			buttonShopLives.state = UIButtonColor.State.Normal;
		}
		else
		{
			buttonShopCoins.state = UIButtonColor.State.Disabled;
			buttonShopGems.state = UIButtonColor.State.Disabled;
			buttonShopLives.state = UIButtonColor.State.Disabled;
		}
	}

	public void ShowTopBar(bool show, bool BackButton = true, bool showGems = true, bool showCoins = true, bool ShowHearts = true)
	{
		HeartsWidget.gameObject.SetActive(!GameData.Instance.IsInfiniteLivesEnabled() && ShowHearts);
		topObjects.SetActive(show);
		GemsWidget.gameObject.SetActive(showGems);
		CoinsWidget.gameObject.SetActive(showCoins);
		backButton.SetActive(BackButton);
	}

	public void EnableDragonSettings()
	{
		if (!(dragonSettings == null))
		{
			dragonLandLogo.mainTexture = Resources.Load("ic-app-logo") as Texture;
			dragonSettings.mainTexture = Resources.Load("ds_fire_dragon_upgrade_popup") as Texture;
			dragonSettings.transform.GetChild(0).GetComponent<UITexture>().mainTexture = Resources.Load("gr-hand") as Texture;
		}
	}

	public void DisableDragonSettings()
	{
		if (!(dragonSettings == null))
		{
			if (dragonSettings.mainTexture != null)
			{
				Resources.UnloadAsset(dragonSettings.mainTexture);
				dragonSettings.mainTexture = null;
			}
			UITexture component = dragonSettings.transform.GetChild(0).GetComponent<UITexture>();
			if (component.mainTexture != null)
			{
				Resources.UnloadAsset(component.mainTexture);
				component.mainTexture = null;
			}
			if (dragonLandLogo.mainTexture != null)
			{
				Resources.UnloadAsset(dragonLandLogo.mainTexture);
				dragonLandLogo.mainTexture = null;
			}
		}
	}

	public void SetElementsGivenType()
	{
		TYPE_UI_SCREEN cur = (NodemapScenesController.currentScreen == TYPE_UI_SCREEN.COUNT) ? TYPE_UI_SCREEN.LOBBY : NodemapScenesController.currentScreen;
		if (backButton != null) backButton.SetActive(cur != TYPE_UI_SCREEN.LOBBY);
		if (bottomObjects != null) bottomObjects.SetActive(cur != TYPE_UI_SCREEN.SHOP && cur != TYPE_UI_SCREEN.UPGRADE_DRAGON && cur != TYPE_UI_SCREEN.GACHA_MAIN && cur != TYPE_UI_SCREEN.MULTIPLAYER && cur != TYPE_UI_SCREEN.RANKING);
		ShowTopBar(cur != TYPE_UI_SCREEN.RANKING, cur != TYPE_UI_SCREEN.LOBBY && cur != TYPE_UI_SCREEN.MULTIPLAYER, cur != TYPE_UI_SCREEN.MULTIPLAYER, cur != TYPE_UI_SCREEN.MULTIPLAYER, cur != TYPE_UI_SCREEN.RANKING);
		if (sideBar != null) sideBar.SetActive(cur == TYPE_UI_SCREEN.LOBBY || cur == TYPE_UI_SCREEN.EPISODE || cur == TYPE_UI_SCREEN.LEGENDARY || cur == TYPE_UI_SCREEN.PLAY_SET);
	}

	private void Awake()
	{
		ProxyPadController.Instance.PadControlManager.EnableTouchesPad(false);
		ShowTopBar(true, false);
		SetElementsGivenType();
	}

	private void Update_UpdateGUI()
	{
		if (!UserState.IsValid || GameData.Instance == null) return;
		if (updateGui)
		{
			CoinsLabel.SetText(PrototypeHelper.FormatValueWithPoints(UserState.Instance.Coins));
			GemsLabel.SetText(PrototypeHelper.FormatValueWithPoints(UserState.Instance.Gems));
			OfferBadge.SetActive(GameData.Instance.IsShopOfferActive() || GameData.Instance.IsFlashOfferActive());
			ShopIcon.SetActive(!GameData.Instance.IsShopOfferActive() && !GameData.Instance.IsFlashOfferActive());
			if (GameData.Instance.IsShopOfferActive() || GameData.Instance.IsFlashOfferActive())
			{
				int num = ((!GameData.Instance.IsShopOfferActive()) ? GameData.Instance.OfferManager.GetRemainingTime() : GameData.Instance.ShopIAPManager.GetRemainingTime());
				timeOffer.SetText(PrototypeHelper.FormatTimeHourMinSec(num));
			}
		}
	}

	public void UpdateMessageNumberInSidePanel(int number)
	{
		PanelBadgeObject.SetActive(number > 0);
		MessageCenterMessagesLabel.SetText(number.ToString());
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.P))
		{
		}
		Update_UpdateGUI();
	}

	private bool CanPressButtonBack()
	{
		return !SharedDataDragon.Instance.HasMoveOn && TutorialManager.Instance.CanPressButton();
	}

	public void OnBack()
	{
		if (CanPressButtonBack())
		{
			TutorialManager.Instance.ThrowEvent(TutorialStep.TypeButton.BACK);
			NodemapScenesController.Instance.OnBack();
		}
	}

	private void OnEnable()
	{
		gatchaButton.GetComponent<ButtonInitController>().Reload(UserState.Instance.FreeGachaIsUnlocked);
	}

	public void OpenShopGems()
	{
		if (!SharedDataDragon.Instance.nodeMapPopUpController.PopUpClicked)
		{
			SharedDataDragon.Instance.ShopType = SHOP_KIND.IAP_GEMS;
			NodemapScenesController.Instance.OpenShop();
		}
	}

	public void OpenShopGold()
	{
		if (!SharedDataDragon.Instance.nodeMapPopUpController.PopUpClicked)
		{
			SharedDataDragon.Instance.ShopType = SHOP_KIND.IAP_GOLD;
			NodemapScenesController.Instance.OpenShop();
		}
	}

	public void OpenShopHearths()
	{
		if (!SharedDataDragon.Instance.nodeMapPopUpController.PopUpClicked)
		{
			if (UserState.Instance.HasNoLives)
			{
				SharedDataDragon.Instance.nodeMapPopUpController.clickNoMoreLives();
			}
			else
			{
				SharedDataDragon.Instance.nodeMapPopUpController.ClickMoreLives();
			}
		}
	}

	public void OpenShopDragons()
	{
		if (!SharedDataDragon.Instance.nodeMapPopUpController.PopUpClicked)
		{
			SHOP_KIND shopType = SHOP_KIND.DRAGONS;
			if (GameData.Instance.IsGemsIAPOfferActive() || (GameData.Instance.IsFlashOfferActive() && GameData.Instance.OfferManager.EnterDirectlyShop))
			{
				shopType = SHOP_KIND.IAP_GEMS;
			}
			else if (GameData.Instance.IsGoldIAPOfferActive())
			{
				shopType = SHOP_KIND.IAP_GOLD;
			}
			SharedDataDragon.Instance.ShopType = shopType;
			NodemapScenesController.Instance.OpenShop();
		}
	}

	public void OpenShopCrystals(GameResourcesManager.ResourceType resource = GameResourcesManager.ResourceType.BLUE_CRYSTAL)
	{
		if (!SharedDataDragon.Instance.nodeMapPopUpController.PopUpClicked)
		{
			SharedDataDragon.Instance.CenterShopOnCrystal(resource);
			NodemapScenesController.Instance.OpenShop();
		}
	}

	public void OpenNotEnough(NodeMapPopUpController.PopupOpen popup, OfferData.TransactionType triggeredBy, int resourcesNeeded)
	{
		if (!SharedDataDragon.Instance.nodeMapPopUpController.PopUpClicked)
		{
			SharedDataDragon.Instance.ShopType = SHOP_KIND.NONE;
			switch (popup)
			{
			case NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_COINS:
			{
				PopUpEffectNotEnoughGold popUpEffectNotEnoughGold = (PopUpEffectNotEnoughGold)UIController.Instance.Push(POPUP_TYPE.NOT_ENOUGH_GOLD);
				popUpEffectNotEnoughGold.Trigger = triggeredBy;
				popUpEffectNotEnoughGold.ResourcesMissing = resourcesNeeded - UserState.Instance.Coins;
				break;
			}
			case NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_GEMS:
			{
				PopUpEffectNotEnoughItems popUpEffectNotEnoughItems = (PopUpEffectNotEnoughItems)UIController.Instance.Push(POPUP_TYPE.NOT_ENOUGH);
				popUpEffectNotEnoughItems.Trigger = triggeredBy;
				popUpEffectNotEnoughItems.ResourcesMissing = resourcesNeeded - UserState.Instance.Gems;
				break;
			}
			}
		}
	}

	public void OpenGachaButton()
	{
		OpenGachaMain("lobby");
	}

	public void OpenGachaMain(string source)
	{
		if (!SharedDataDragon.Instance.nodeMapPopUpController.PopUpClicked)
		{
			SharedDataDragon.Instance.nodeMapPopUpController.PopUpClicked = true;
			NodemapScenesController.Instance.OpenGachaScene(source);
		}
	}

	public void StartLoseHeartAnimation(Transform targetPos, Action callback = null)
	{
		UIController.Instance.ShowTopBlockScreen();
		MasterAudio.PlaySoundAndForget("UILifeUsed");
		StartCoroutine(LoseHeartAnimation(targetPos, callback));
	}

	private IEnumerator LoseHeartAnimation(Transform targetPos, Action callback)
	{
		if (!GameData.Instance.IsInfiniteLivesEnabled())
		{
			EnableTopBarShopButtons(false);
			PanelTopResources.transform.parent.ChangeLayerAndChildrens(DLUIController.GUILayer6);
			GameObject movingLife = HeartLivesTime.GetHeartsForFade();
			TweenAlpha.Begin(movingLife, _timeToFadeHeartPlusAnimation, 1f);
			yield return new WaitForSeconds(_timeToFadeHeartPlusAnimation);
			float _timeTowait = ((!(_timeToMoveHeartAnimationWhileScaling > 0f)) ? 0f : Mathf.Min(_timeToMoveHeartAnimationWhileScaling, _timeToMoveHeartAnimation));
			iTween.ScaleTo(movingLife, iTween.Hash("scale", Vector3.one * 3f, "time", _timeToMoveHeartAnimation * 0.5f, "easetype", "linear", "looptype", "pingPong"));
			yield return new WaitForSeconds(_timeTowait);
			float _finalTimetoMove = _timeToMoveHeartAnimation - _timeTowait;
			Vector3 position = targetPos.position;
			position.z = movingLife.transform.position.z;
			iTween.MoveTo(movingLife, iTween.Hash("position", position, "time", _finalTimetoMove, "islocal", false, "easetype", "linear"));
			yield return new WaitForSeconds(_finalTimetoMove);
			TweenAlpha.Begin(movingLife, 0.2f, 0f);
			if (particleToExplodeHeart != null)
			{
				GameObject particle = UnityEngine.Object.Instantiate(particleToExplodeHeart) as GameObject;
				particle.transform.parent = movingLife.transform;
				particle.transform.ChangeLayerAndChildrens(targetPos.gameObject.layer);
				particle.transform.localPosition = new Vector3(0f, 0f, -50f);
				particle.transform.localScale = Vector3.one;
				particle.transform.localRotation = Quaternion.identity;
				yield return new WaitForSeconds(0.25f);
			}
			HeartLivesTime.ReleaseHeartsForFade();
		}
		if (callback != null)
		{
			callback();
		}
		yield return null;
		ServiceLocator.Instance.LoadingManager.AllowSceneActivation();
	}
}
