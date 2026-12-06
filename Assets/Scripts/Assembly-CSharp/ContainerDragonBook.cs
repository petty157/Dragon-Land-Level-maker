using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class ContainerDragonBook : MonoBehaviour
{
	private const string CanBuyLockedDragonsGlobalKey = "can_buy_unlocked_dragons";

	public UILabel nameDragonLabel;

	public UI3DDragonLoader containerDragon;

	public UITexture containerImage;

	public UIButton button;

	public UILabel buttonLabel;

	public UISprite resourceIcon;

	public UIButton tooltipButton;

	public GameObject lockedObj;

	public GameObject unlockedObj;

	public UILabel lockedLabel;

	public UILabel extraSkinLabel;

	public ContainerDragonBookToolTip toolTip;

	public ContainerDragonBookSkinToolTip toolSkinTip;

	public UISprite premiumSprite;

	public UILabel levelLabel;

	[HideInInspector]
	public bool CanChangeDragon;

	[HideInInspector]
	public bool TooltipIsShown;

	[HideInInspector]
	public bool IsInShop;

	[HideInInspector]
	public bool IsInSkinsShop;

	[HideInInspector]
	public bool CanApplyTooltip = true;

	private bool _isUsed;

	private bool _isUsedSkin;

	private bool _isDragonsBook = true;

	private bool _saveDragon;

	private CostDragon _costD;

	private BoxCollider _box;

	[HideInInspector]
	public int _idDragon;

	public int _idDragonSkin;

	private DragonData _dragonData;

	private EventDelegate _delegateBuy;

	private EventDelegate _delegateTooltip;

	private EventDelegate _delegateChange;

	private EventDelegate _delegateUpgrade;

	public bool IsDragonsBook
	{
		get
		{
			return _isDragonsBook;
		}
		set
		{
			_isDragonsBook = value;
		}
	}

	public event EventHandler<OnChangeDragon> EventChangeDragon;

	public event EventHandler<OnTooltip> EventTooltip;

	public bool isDragonOwned()
	{
		return UserState.Instance.IsDragonOwned(_idDragon);
	}

	public void reloadParams(bool isUsed, DragonData dragonData, int dragonId)
	{
		_isUsed = isUsed;
		_idDragon = dragonId;
		_dragonData = dragonData;
		premiumSprite.gameObject.SetActive(!dragonData.IsPremium);
		nameDragonLabel.SetKey(dragonData.Name);
		_delegateTooltip = new EventDelegate(this, "Tooltip");
		if (CanChangeDragon)
		{
			_delegateChange = new EventDelegate(this, "ChangeDragon");
			tooltipButton.onClick.Add(_delegateChange);
			UnityEngine.Object.Destroy(toolTip.gameObject);
			tooltipButton.onClick.Remove(_delegateTooltip);
		}
		else if (IsInShop)
		{
			tooltipButton.onClick.Add(_delegateTooltip);
			tooltipButton.onClick.Remove(_delegateChange);
		}
		else
		{
			UnityEngine.Object.Destroy(toolTip.gameObject);
			tooltipButton.onClick.Remove(_delegateTooltip);
		}
		if (!dragonData.ComingSoonDragon)
		{
			_delegateBuy = new EventDelegate(this, "BuyDragon");
			_delegateUpgrade = new EventDelegate(this, "ChangeDragon");
			_box = button.GetComponent<BoxCollider>();
			containerDragon.ReloadDragon(dragonData.Id, 0, "GUILevel2", 130f, 121f, false);
			tooltipButton.transform.name = "ButtonDragon" + dragonData.Id;
			_costD = GameData.Instance.GetDragonById(_idDragon).Cost;
			toolTip.dragonId = _idDragon;
			levelLabel.SetText(dragonData.StartLevel.ToString());
			ShowButton();
		}
		else
		{
			levelLabel.transform.parent.gameObject.SetActive(false);
			extraSkinLabel.gameObject.SetActive(false);
			lockedObj.SetActive(true);
			unlockedObj.SetActive(false);
			containerDragon.LoadingSprite.SetActive(false);
			containerImage.gameObject.SetActive(true);
			containerImage.mainTexture = Resources.Load(dragonData.ImageName) as Texture;
			lockedLabel.SetKey("Coming");
		}
	}

	public void reloadParamsSkins(bool isUsed, bool isUsedSkin, DragonData dragonData, int dragonId, int skinId)
	{
		_isUsedSkin = isUsedSkin;
		_isUsed = isUsed;
		_idDragon = dragonId;
		_idDragonSkin = skinId;
		premiumSprite.gameObject.SetActive(false);
		SkinsDragon dragonSkinByDragonIdAndSkinId = GameData.Instance.GetDragonSkinByDragonIdAndSkinId(_idDragon, _idDragonSkin);
		nameDragonLabel.SetKey(dragonSkinByDragonIdAndSkinId.Name);
		UnityEngine.Object.Destroy(toolTip.gameObject);
		_delegateBuy = new EventDelegate(this, "BuyDragon");
		_delegateUpgrade = new EventDelegate(this, "ChangeDragon");
		_delegateTooltip = new EventDelegate(this, "Tooltip");
		_box = button.GetComponent<BoxCollider>();
		containerDragon.ReloadDragon(_idDragon, _idDragonSkin, "GUILevel2", 130f, 121f, false);
		levelLabel.transform.parent.gameObject.SetActive(false);
		if (IsInSkinsShop)
		{
			tooltipButton.onClick.Add(_delegateTooltip);
			tooltipButton.onClick.Remove(_delegateChange);
		}
		_costD = dragonSkinByDragonIdAndSkinId.Cost;
		toolSkinTip.dragonId = _idDragon;
		toolSkinTip.skinId = _idDragonSkin;
		ShowButton();
	}

	private void ShowButton()
	{
		extraSkinLabel.gameObject.SetActive(false);
		if (IsDragonsBook)
		{
			lockedObj.SetActive(false);
			unlockedObj.SetActive(true);
			button.gameObject.SetActive(false);
		}
		else if (IsInShop)
		{
			if (_isUsed)
			{
				lockedObj.SetActive(false);
				unlockedObj.SetActive(true);
				button.gameObject.SetActive(false);
				return;
			}
			bool flag = !GameData.Instance.GetDragonToUnlockInGameMode(GAMEMODE.EPISODE, _dragonData.Id) || GameData.Instance.GetGlobalByKey("can_buy_unlocked_dragons").AsBool;
			lockedObj.SetActive(!flag);
			unlockedObj.SetActive(flag);
			bool active = UserState.Instance.HasExtraSkins(_idDragon);
			extraSkinLabel.gameObject.SetActive(active);
			if (flag)
			{
				buttonLabel.SetText(PrototypeHelper.FormatValueWithPoints(_costD.Quantity));
				if (_costD.CostType == CostDragon.UseToBuy.GEMS)
				{
					resourceIcon.spriteName = "diamond_ico";
				}
				button.isEnabled = true;
			}
			else
			{
				lockedLabel.SetKey("tid_shop_unlock_dragon", false, GameData.Instance.GetEpisodeThatUnlocksDragon(_idDragon));
			}
		}
		else if (IsInSkinsShop)
		{
			if (_isUsedSkin)
			{
				lockedObj.SetActive(false);
				unlockedObj.SetActive(true);
				button.gameObject.SetActive(false);
			}
			else if (_isUsed)
			{
				lockedObj.SetActive(false);
				unlockedObj.SetActive(true);
				buttonLabel.SetText(PrototypeHelper.FormatValueWithPoints(_costD.Quantity));
				if (_costD.CostType == CostDragon.UseToBuy.GEMS)
				{
					resourceIcon.spriteName = "diamond_ico";
				}
				button.isEnabled = true;
			}
			else
			{
				lockedObj.SetActive(true);
				unlockedObj.SetActive(false);
				lockedLabel.SetKey("BuyDragonFirst", false, GameData.Instance.GetDragonById(_idDragon).Name);
				button.isEnabled = false;
			}
		}
		else
		{
			buttonLabel.SetKey("Use");
			resourceIcon.spriteName = string.Empty;
			button.onWaitPress.Add(_delegateUpgrade);
		}
	}

	private void PlaySoundPurchase(CostDragon.UseToBuy cd)
	{
		switch (cd)
		{
		case CostDragon.UseToBuy.COINS:
			MasterAudio.PlaySoundAndForget("EFBuyCoins");
			break;
		case CostDragon.UseToBuy.GEMS:
			MasterAudio.PlaySoundAndForget("EFBuyGems");
			break;
		}
	}

	public void BuyDragon()
	{
		if (_costD.CostType == CostDragon.UseToBuy.COINS && UserState.Instance.Coins < _costD.Quantity)
		{
			if (!IsInShop && !IsInSkinsShop)
			{
				SharedDataDragon.Instance.ShopType = SHOP_KIND.NONE;
			}
			NodemapScenesController.Instance.commonElementsObj.OpenNotEnough(NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_COINS, OfferData.TransactionType.DRAGON, _costD.Quantity);
			return;
		}
		if (!IsInSkinsShop && _costD.CostType == CostDragon.UseToBuy.GEMS && UserState.Instance.Gems < _costD.Quantity && GameData.Instance.OfferManager.CheckNeedShowOffer(OfferData.TransactionType.DRAGON))
		{
			UIController.Instance.Push(POPUP_TYPE.FLASH_OFFER);
			PopupFlashOffer.Instance.GemsMissing = _costD.Quantity - UserState.Instance.Gems;
			PopupFlashOffer.Instance.Trigger = OfferData.TransactionType.DRAGON;
			return;
		}
		if (IsInSkinsShop && _costD.CostType == CostDragon.UseToBuy.GEMS && UserState.Instance.Gems < _costD.Quantity && GameData.Instance.OfferManager.CheckNeedShowOffer(OfferData.TransactionType.SKIN))
		{
			UIController.Instance.Push(POPUP_TYPE.FLASH_OFFER);
			PopupFlashOffer.Instance.GemsMissing = _costD.Quantity - UserState.Instance.Gems;
			PopupFlashOffer.Instance.Trigger = OfferData.TransactionType.SKIN;
			return;
		}
		if (!IsInSkinsShop && _costD.CostType == CostDragon.UseToBuy.GEMS && UserState.Instance.Gems < _costD.Quantity)
		{
			NodemapScenesController.Instance.commonElementsObj.OpenNotEnough(NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_GEMS, OfferData.TransactionType.DRAGON, _costD.Quantity);
			return;
		}
		if (IsInSkinsShop && _costD.CostType == CostDragon.UseToBuy.GEMS && UserState.Instance.Gems < _costD.Quantity)
		{
			NodemapScenesController.Instance.commonElementsObj.OpenNotEnough(NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_GEMS, OfferData.TransactionType.SKIN, _costD.Quantity);
			return;
		}
		EnableCollider(false);
		bool flag = false;
		if ((!IsInSkinsShop) ? UserState.Instance.BuyDragon(_idDragon) : UserState.Instance.BuyDragonSkin(_idDragon, _idDragonSkin))
		{
			PlaySoundPurchase(_costD.CostType);
			TutorialManager.Instance.ThrowEvent();
			button.onWaitPress.Remove(_delegateBuy);
			StartCoroutine(buyButtonEffect());
			PlayDragonAnimation();
			PlayParticleEffect();
		}
		if (!IsInShop && !IsInSkinsShop)
		{
			this.EventChangeDragon(this, new OnChangeDragon(this));
		}
	}

	public void PlayDragonAnimation()
	{
		containerDragon.PlayLevelUpAnimation();
	}

	private void PlayParticleEffect()
	{
		if (containerDragon != null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("GUI/Particle_Buy_Dragon")) as GameObject;
			gameObject.transform.position = containerDragon.transform.position;
			gameObject.transform.ChangeLayerAndChildrens(containerDragon.gameObject.layer);
			UnityEngine.Object.Destroy(gameObject, 2f);
		}
	}

	private void EnableCollider(bool enable)
	{
		if (_box != null)
		{
			_box.enabled = enable;
		}
	}

	private IEnumerator buyButtonEffect()
	{
		ProxyPadController.Instance.PadNavigation.LockPress();
		ProxyPadController.Instance.PadNavigation.LockMovement();
		yield return new WaitForSeconds(0.2f);
		ReloadButton();
		UserState.Instance.ChangeDragon(_idDragon);
		if (GameController.instance == null && SharedDataDragon.Instance.nodeMapController != null)
		{
			SharedDataDragon.Instance.nodeMapController.OnReloadDragon();
			EnableCollider(true);
		}
		else if (GameController.instance != null)
		{
			ChangeDragonEffect ddE = GameController.instance.gameObject.AddComponent<ChangeDragonEffect>();
			ddE.IdNewDragon = _idDragon;
			_saveDragon = true;
		}
		if (ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
		{
			FullScreenShop pESI = base.gameObject.GetComponentInParent<FullScreenShop>();
			if ((bool)pESI)
			{
				pESI.AddSuportPad();
			}
		}
		ProxyPadController.Instance.PadNavigation.UnlockPress();
		ProxyPadController.Instance.PadNavigation.UnlockMovement();
	}

	public void Tooltip()
	{
		if (((IsInShop && !_dragonData.ComingSoonDragon) || IsInSkinsShop) && CanApplyTooltip)
		{
			TooltipIsShown = !TooltipIsShown;
			this.EventTooltip(this, new OnTooltip(this));
		}
	}

	public void ChangeDragon()
	{
		this.EventChangeDragon(this, new OnChangeDragon(this));
	}

	public void ReloadButton()
	{
		_isUsed = UserState.Instance.OwnsDragon(GameData.Instance.GetDragonById(_idDragon));
		_isUsedSkin = UserState.Instance.HasSkinOwned(GameData.Instance.GetDragonById(_idDragon), _idDragonSkin);
		ShowButton();
	}

	private void OnDestroy()
	{
		if (_saveDragon)
		{
			UserState.Instance.ChangeDragon(_idDragon);
		}
	}
}
