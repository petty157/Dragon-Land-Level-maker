using System;
using System.Collections.Generic;
using UnityEngine;

public class ContainerShopItem : MonoBehaviour
{
	public SHOP_KIND ItemKind;

	public UISprite ItemSprite;

	public UITexture ItemSpriteIAP;

	public UILabel ItemSpriteNumberIAP;

	public UISprite ItemSpriteTypeIAPCoin;

	public UISprite ItemSpriteTypeIAPGem;

	public UILabel ItemNameLabel;

	public UILabel PriceLabel;

	public UIWidget NumItemsUserOwnsContainer;

	public UILabel NumItemsUserOwnsLabel;

	public UIButton BuyButton;

	public UISprite CurrencySprite;

	public UISprite GemSprite;

	public GameObject backgroundTop;

	public UILabel StaticBuyForLabel;

	public UISprite backGrass;

	public UISprite frontGrass;

	public UISprite shadow;

	public Color defaultColor = Color.white;

	public Color disabledColor = Color.grey;

	public GameObject loading;

	public GameObject cooldown;

	public GameObject info;

	public GameObject OfferObject;

	public GameObject OfferRay;

	public UILabel OfferPercentageLabel;

	public UILabel OfferPriceLabel;

	public UILabel OfferCrossPriceLabel;

	public UILabel OfferTimeLabel;

	public GameObject ShopOfferBadge;

	public UILabel ShopOfferCrossPriceLabel;

	private GameObject _item;

	private bool _waitingVideoAd;

	private int remOfferTime;

	private IAPData _iapData;

	private List<UIWidget> _childWidgets = new List<UIWidget>();

	public BaseItem ItemUserState { get; set; }

	public event EventHandler<ItemBoughtArgs> BuyButtonClicked;

	public ContainerShopItem Init(BaseItem itemUserState)
	{
		ItemUserState = itemUserState;
		_childWidgets = new List<UIWidget>(BuyButton.gameObject.GetComponentsInChildren<UIWidget>());
		CreateShopItem();
		return this;
	}

	public ContainerShopItem Init(IAPData iapData)
	{
		_iapData = iapData;
		_childWidgets = new List<UIWidget>(BuyButton.gameObject.GetComponentsInChildren<UIWidget>());
		Refresh();
		return this;
	}

	public void CreateShopItem()
	{
		if (ItemUserState != null)
		{
			_item = UnityEngine.Object.Instantiate(ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath(ItemUserState.PrefabGUIName, ResourcesFolderPathHelper.COLLECTABLES))) as GameObject;
			_item.transform.parent = ItemSprite.transform;
			_item.transform.localScale = Vector3.one * 120f;
			_item.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel2"));
			ItemSpriteIAP.gameObject.SetActive(false);
		}
		else
		{
			ItemSprite.spriteName = string.Empty;
			ItemSpriteIAP.gameObject.SetActive(true);
			ItemSpriteIAP.mainTexture = Resources.Load("IAP/" + _iapData.ImageName) as Texture;
		}
		Refresh();
	}

	private void UpdateVideoAdInfo()
	{
		if (_iapData != null && _iapData.VideoAd)
		{
			if (ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardResourceAvaliable())
			{
				cooldown.SetActive(false);
				BuyButton.isEnabled |= !_waitingVideoAd;
				PriceLabel.SetKey("tid_popup_watch_a_trailer_get_a_live");
			}
			else
			{
				cooldown.SetActive(true);
				PriceLabel.SetText(PrototypeHelper.FormatTimeHourMinSec(ServiceLocator.Instance.VideoAdMgr.VideoAdRewardResourceTimeLeft()));
				BuyButton.isEnabled = false;
			}
		}
	}

	private void UpdateFlashOfferInfo()
	{
		if (_iapData != null && _iapData.Id == GameData.Instance.OfferManager.Offer.IDPackOffered)
		{
			int remainingTime = GameData.Instance.OfferManager.GetRemainingTime();
			if (!GameData.Instance.OfferManager.CanBeBought)
			{
				OfferRay.SetActive(false);
				OfferObject.SetActive(false);
				BuyButton.gameObject.SetActive(true);
				Refresh();
			}
			else if (remainingTime != remOfferTime)
			{
				remOfferTime = remainingTime;
				OfferTimeLabel.SetText(PrototypeHelper.FormatTimeHourMinSec(remainingTime));
			}
		}
	}

	private void LateUpdate()
	{
		if ((bool)_item)
		{
			Vector3 position = ItemSprite.transform.position;
			_item.transform.position = position;
		}
		UpdateVideoAdInfo();
		UpdateFlashOfferInfo();
	}

	private bool HasSetOfferElements()
	{
		if (!GameData.Instance.OfferManager.CanBeBought || !GameData.Instance.OfferManager.Offer.ShowOfferShop)
		{
			return false;
		}
		if (_iapData.Id != GameData.Instance.OfferManager.Offer.IDPackOffered)
		{
			return false;
		}
		backGrass.enabled = false;
		frontGrass.enabled = false;
		shadow.enabled = false;
		OfferRay.SetActive(true);
		OfferObject.SetActive(true);
		BuyButton.gameObject.SetActive(false);
		remOfferTime = GameData.Instance.OfferManager.GetRemainingTime();
		OfferPriceLabel.SetText(InAppPurchaseHelper.GetFormattedPriceForProduct(GameData.Instance.OfferManager.Offer.OfferID));
		OfferCrossPriceLabel.SetText(InAppPurchaseHelper.GetFormattedPriceForProduct(_iapData.IapId));
		OfferPercentageLabel.SetKey("tid_offer_percent", false, GameData.Instance.OfferManager.Offer.DiscountNumber.ToString());
		OfferTimeLabel.SetText(PrototypeHelper.FormatTimeHourMinSec(remOfferTime));
		NumItemsUserOwnsContainer.gameObject.SetActive(false);
		ItemSpriteNumberIAP.SetText(PrototypeHelper.FormatValueWithPoints(_iapData.Gems));
		ItemSpriteIAP.gameObject.SetActive(true);
		ItemSpriteIAP.mainTexture = Resources.Load("IAP/" + GameData.Instance.OfferManager.Offer.OfferImageName) as Texture;
		ItemSpriteTypeIAPGem.enabled = true;
		EnableButton(true);
		return true;
	}

	private void SetItemInfo()
	{
		PriceLabel.SetText(PrototypeHelper.FormatValueWithPoints(ItemUserState.Price));
		NumItemsUserOwnsLabel.SetText(PrototypeHelper.FormatValueWithPoints(ItemUserState.Amount));
		ItemNameLabel.SetKey(ItemUserState.Name);
		ItemSpriteIAP.gameObject.SetActive(false);
		ItemSpriteNumberIAP.gameObject.SetActive(false);
		backgroundTop.SetActive(false);
		StaticBuyForLabel.Clear();
		backGrass.enabled = true;
		frontGrass.enabled = true;
		shadow.enabled = true;
		if (ItemUserState.BuyUsing == PayMethod.COINS)
		{
			CurrencySprite.enabled = true;
			GemSprite.enabled = false;
		}
		else
		{
			CurrencySprite.enabled = false;
			GemSprite.enabled = true;
		}
		EnableButton(ItemUserState.ShopButtonCanBuyItem);
	}

	private void SetVideoAdPurchaseInfo()
	{
		if (_iapData.VideoAd)
		{
			ServiceLocator.Instance.VideoAdMgr.RequestRewardedVideo();
			if (!ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardResourceAvaliable())
			{
				cooldown.SetActive(true);
				BuyButton.isEnabled = false;
			}
			backgroundTop.SetActive(false);
			info.SetActive(true);
		}
	}

	private void SetConversionPurchaseInfo()
	{
		ItemSpriteTypeIAPCoin.gameObject.SetActive(!_iapData.VideoAd);
		ItemSpriteNumberIAP.gameObject.SetActive(!_iapData.VideoAd);
		if (_iapData.Gems > 0)
		{
			if (!_iapData.VideoAd)
			{
				ItemSpriteNumberIAP.SetText(PrototypeHelper.FormatValueWithPoints(_iapData.Gems));
			}
		}
		else if (!_iapData.VideoAd)
		{
			ItemSpriteNumberIAP.SetText(PrototypeHelper.FormatValueWithPoints(_iapData.Coins));
		}
	}

	private void SetIAPPurchaseInfo()
	{
		if (PriceLabel != null)
		{
			if (_iapData.PayedPurchase)
			{
				bool active = GameData.Instance.IsShopOfferActive() && _iapData.OfferType == GameData.Instance.ShopIAPManager.OfferType;
				ShopOfferBadge.SetActive(active);
				ShopOfferCrossPriceLabel.gameObject.SetActive(active);
				IAPData iAPDataByInternalId = GameData.Instance.GetIAPDataByInternalId(_iapData.BaseIAPId);
				if (iAPDataByInternalId != null)
				{
					ShopOfferCrossPriceLabel.SetText(InAppPurchaseHelper.GetFormattedPriceForProduct(iAPDataByInternalId.IapId));
				}
				else
				{
					ShopOfferCrossPriceLabel.Clear();
				}
				PriceLabel.SetText(InAppPurchaseHelper.GetFormattedPriceForProduct(_iapData.IapId));
			}
			else if (_iapData.VideoAd)
			{
				PriceLabel.ChangeLocalization(true);
			}
			else
			{
				PriceLabel.SetText(PrototypeHelper.FormatValueWithPoints(_iapData.CostResource.Value));
			}
		}
		NumItemsUserOwnsContainer.gameObject.SetActive(false);
		CurrencySprite.enabled &= !_iapData.PayedPurchase && !_iapData.VideoAd && (_iapData.PayedPurchase || _iapData.CostResource.TypeResource == GameResourcesManager.ResourceType.GOLD);
		GemSprite.enabled &= !_iapData.PayedPurchase && !_iapData.VideoAd && (_iapData.PayedPurchase || _iapData.CostResource.TypeResource == GameResourcesManager.ResourceType.GEMS);
		ItemSpriteIAP.gameObject.SetActive(true);
		ItemSpriteIAP.mainTexture = Resources.Load("IAP/" + _iapData.ImageName) as Texture;
		ItemNameLabel.SetKey(_iapData.Name);
		if (string.IsNullOrEmpty(_iapData.ExtraInfo))
		{
			StaticBuyForLabel.Clear();
			return;
		}
		StaticBuyForLabel.SetKey("tid_shop_card_free", false, _iapData.ExtraInfo);
	}

	public void Refresh()
	{
		if (ItemUserState != null)
		{
			SetItemInfo();
		}
		else if (_iapData != null && !HasSetOfferElements())
		{
			backGrass.enabled = false;
			frontGrass.enabled = false;
			shadow.enabled = false;
			SetVideoAdPurchaseInfo();
			SetConversionPurchaseInfo();
			SetIAPPurchaseInfo();
			EnableButton(true);
		}
	}

	public void EnableButton(bool isEnabled)
	{
		foreach (UIWidget childWidget in _childWidgets)
		{
			childWidget.color = ((!isEnabled) ? disabledColor : defaultColor);
		}
		BuyButton.isEnabled = isEnabled;
		BuyButton.state = ((!isEnabled) ? UIButtonColor.State.Disabled : UIButtonColor.State.Normal);
		if ((bool)OfferPriceLabel)
		{
			UIButton component = OfferPriceLabel.transform.parent.GetComponent<UIButton>();
			component.isEnabled = isEnabled;
			component.state = ((!isEnabled) ? UIButtonColor.State.Disabled : UIButtonColor.State.Normal);
		}
	}

	public void OnBuyButtonClicked()
	{
		if (this.BuyButtonClicked == null)
		{
			return;
		}
		if (ItemUserState != null)
		{
			this.BuyButtonClicked(this, new ItemBoughtArgs(ItemKind, ItemUserState.Id, string.Empty, _item));
		}
		else
		{
			if (_iapData == null)
			{
				return;
			}
			if (_iapData.VideoAd)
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
			else
			{
				this.BuyButtonClicked(this, new ItemBoughtArgs(ItemKind, 0, _iapData.IapId, _item));
			}
		}
	}

	private void ShowVideoAd()
	{
		ServiceLocator.Instance.VideoAdMgr.ShowRewardedVideoResource((_iapData.Coins <= 0) ? "StoreGems" : "StoreGold");
		if (loading != null)
		{
			loading.SetActive(false);
		}
		if (BuyButton != null)
		{
			BuyButton.isEnabled = true;
		}
		_waitingVideoAd = false;
	}

	private void ShowPrepareVideoAd()
	{
		if (loading != null)
		{
			loading.SetActive(true);
		}
		if (BuyButton != null)
		{
			BuyButton.isEnabled = false;
		}
		_waitingVideoAd = true;
		ServiceLocator.Instance.VideoAdMgr.RequestRewardedVideo();
		ServiceLocator.Instance.VideoAdMgr.RegisterOnAdAvailable(ShowVideoAd);
	}

	public void ShowInfo()
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.VideoAdShopInfo);
	}

	private void OnDestroy()
	{
		if ((bool)_item)
		{
			UnityEngine.Object.DestroyImmediate(_item);
		}
		if (ServiceLocator.IsValid)
		{
			ServiceLocator.Instance.VideoAdMgr.UnregisterOnAdAvailable(ShowVideoAd);
		}
	}
}
