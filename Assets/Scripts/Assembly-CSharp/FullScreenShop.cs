using System;
using System.Collections.Generic;
using System.Linq;
using DarkTonic.MasterAudio;
using UnityEngine;

public class FullScreenShop : ScreenController
{
	public delegate void RefreshNodes();

	private const string selectedObj = "Selected";

	private const string notSelectedObj = "NotSelected";

	private const string selectedOfferObj = "Selected Offer";

	private const string notSelectedOfferObj = "NotSelected Offer";

	[HideInInspector]
	public SHOP_KIND _shopContent = SHOP_KIND.EXP_POTIONS;

	private bool _IAPConfirmed;

	public UILabel TotalCoinsLabel;

	public UILabel TotalGemsLabel;

	public UIScrollView ScrollView;

	public List<GameObject> listContainerItems;

	public List<string> listNameItems;

	public UIButton CloseButton;

	public UIGrid ScrollGrid;

	private List<ContainerShopResourceItems> _shopCrystals = new List<ContainerShopResourceItems>();

	private List<ContainerShopResourceItems> _shopPotions = new List<ContainerShopResourceItems>();

	private List<ContainerShopItem> _shopItems = new List<ContainerShopItem>();

	private List<ContainerDragonBook> _dragons = new List<ContainerDragonBook>();

	private List<ContainerDragonBook> _dragonsSkins = new List<ContainerDragonBook>();

	private List<GameObject> _emptyElements = new List<GameObject>();

	public UIPanel ShopClipPanel;

	public UIButton BoosterTabSprite;

	public UIButton GemsTabSprite;

	public UIButton DragonsTabSprite;

	public UIButton DragonsSkinsTabSprite;

	public UIButton CoinsTabSprite;

	public GameObject itemsPrefab;

	public GameObject dragonsPrefab;

	public GameObject emptyPrefab;

	public GameObject buyLoading;

	public UILabel GemsOfferTimerEnabled;

	public UILabel GemsOfferTimerDisabled;

	public UILabel GoldOfferTimerEnabled;

	public UILabel GoldOfferTimerDisabled;

	private Vector3 _gridInitialPosition;

	private bool _repositionFirstTime;

	private Vector3 _localPosition = Vector3.zero;

	private bool _firstTime = true;

	private UILabel TimerLabel;

	private bool shopOfferActive;

	private bool flasOfferActive;

	private bool gemOfferActive;

	private bool goldOfferActive;

	private bool _dirty;

	public void SetDirty()
	{
		_dirty = true;
	}

	public static FullScreenShop Create()
	{
		GameObject original = Resources.Load("Popups/PopupShop") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate(original);
		FullScreenShop component = gameObject.GetComponent<FullScreenShop>();
		component.Init();
		return component;
	}

	public override void Init()
	{
		GetOffersInfo();
		if (GameController.instance != null)
		{
			ShowTabs(false, false, false, false, true);
		}
		else
		{
			EnableTabs(true);
			ShowTabs(true, true, true, true, true);
		}
		ProxyPadController.Instance.PadNavigation.ReloadNavigationScreen(KScreenNavigationUI.kShopScreen);
		if ((_shopContent != SharedDataDragon.Instance.ShopType && SharedDataDragon.Instance.ShopType != SHOP_KIND.NONE) || _dirty)
		{
			DestroyCurrentItems();
			_shopContent = SharedDataDragon.Instance.ShopType;
			SharedDataDragon.Instance.ShopType = SHOP_KIND.NONE;
			switch (_shopContent)
			{
			case SHOP_KIND.ITEMS:
				SelectBoosters();
				CreateShopBoosters(GameData.Instance.ItemManager.ShopItems);
				break;
			case SHOP_KIND.IAP_GEMS:
				SelectGems();
				CreateShopItems(GameData.Instance.GetIAPGems(), SHOP_KIND.IAP_GEMS);
				break;
			case SHOP_KIND.IAP_GOLD:
				SelectCoins();
				CreateShopItems(GameData.Instance.GetIAPGold(), SHOP_KIND.IAP_GOLD);
				break;
			case SHOP_KIND.DRAGONS:
				SelectDragons();
				CreateDragons();
				break;
			case SHOP_KIND.DRAGON_SKINS:
				SelectDragonsSkins();
				CreateDragonsSkins();
				break;
			}
			_dirty = false;
		}
		else if (_shopContent == SharedDataDragon.Instance.ShopType)
		{
			switch (_shopContent)
			{
			case SHOP_KIND.ITEMS:
				SelectBoosters();
				break;
			case SHOP_KIND.IAP_GEMS:
				SelectGems();
				break;
			case SHOP_KIND.IAP_GOLD:
				SelectCoins();
				break;
			case SHOP_KIND.DRAGONS:
				SelectDragons();
				break;
			case SHOP_KIND.DRAGON_SKINS:
				SelectDragonsSkins();
				break;
			case SHOP_KIND.STORAGE:
				break;
			}
		}
	}

	private void GetOffersInfo()
	{
		shopOfferActive = GameData.Instance.IsShopOfferActive();
		flasOfferActive = GameData.Instance.IsFlashOfferActive();
		goldOfferActive = GameData.Instance.IsGoldIAPOfferActive();
		gemOfferActive = GameData.Instance.IsGemsIAPOfferActive();
		CheckTimerToUpdate();
	}

	private void CheckTimerToUpdate()
	{
		if (gemOfferActive || flasOfferActive)
		{
			TimerLabel = ((_shopContent != SHOP_KIND.IAP_GEMS) ? GemsOfferTimerDisabled : GemsOfferTimerEnabled);
			UpdateTimer();
		}
		else if (goldOfferActive)
		{
			TimerLabel = ((_shopContent != SHOP_KIND.IAP_GOLD) ? GoldOfferTimerDisabled : GoldOfferTimerEnabled);
			UpdateTimer();
		}
		else
		{
			TimerLabel = null;
		}
	}

	public void AddSuportPad()
	{
		if (!ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < ScrollGrid.transform.childCount; i++)
		{
			Transform child = ScrollGrid.GetChild(i);
			if (!GetButton(child))
			{
				continue;
			}
			if (num == 0)
			{
				UIButton button = GetButton(child);
				UIButton nextButton = GetNextButton(i);
				string text = ((!ExistMoreOneDragonTOUpgrade() || !nextButton) ? string.Empty : nextButton.name);
				if (text != string.Empty)
				{
					num++;
				}
				ProxyPadController.Instance.PadNavigation.LoadElementInScrollView(button, text, string.Empty, false, true);
				ProxyPadController.Instance.PadNavigation.Focus(button);
			}
			else if (num == ScrollGrid.transform.childCount - 1)
			{
				UIButton button2 = GetButton(child);
				UIButton previousButton = GetPreviousButton(i);
				string text2 = ((!ExistMoreOneDragonTOUpgrade() || !previousButton) ? string.Empty : previousButton.name);
				if (text2 != string.Empty)
				{
					num++;
				}
				ProxyPadController.Instance.PadNavigation.LoadElementInScrollView(button2, string.Empty, text2, false, false);
			}
			else
			{
				UIButton button3 = GetButton(child);
				UIButton previousButton2 = GetPreviousButton(i);
				UIButton nextButton2 = GetNextButton(i);
				string previous = ((!(previousButton2 != null)) ? string.Empty : previousButton2.name);
				string next = ((!(nextButton2 != null)) ? string.Empty : nextButton2.name);
				ProxyPadController.Instance.PadNavigation.LoadElementInScrollView(button3, next, previous, false, false);
				num++;
			}
		}
		ProxyPadController.Instance.PadNavigation.AddCustomNavigationButton("BackButton");
	}

	private bool ExistMoreOneDragonTOUpgrade()
	{
		int num = 0;
		for (int i = 0; i < ScrollGrid.transform.childCount; i++)
		{
			Transform child = ScrollGrid.GetChild(i);
			UIButton[] componentsInChildren = child.GetComponentsInChildren<UIButton>();
			UIButton[] array = componentsInChildren;
			foreach (UIButton uIButton in array)
			{
				if (uIButton.name.Contains("Button - BuyButton"))
				{
					num++;
				}
			}
		}
		return num > 1;
	}

	private UIButton GetNextButton(int index)
	{
		for (int i = index + 1; i < ScrollGrid.transform.childCount; i++)
		{
			Transform child = ScrollGrid.GetChild(i);
			UIButton[] componentsInChildren = child.GetComponentsInChildren<UIButton>();
			UIButton[] array = componentsInChildren;
			foreach (UIButton uIButton in array)
			{
				if (uIButton.name.Contains("Button - BuyButton"))
				{
					return uIButton;
				}
			}
		}
		return null;
	}

	private UIButton GetButton(Transform child)
	{
		UIButton[] componentsInChildren = child.GetComponentsInChildren<UIButton>();
		UIButton[] array = componentsInChildren;
		foreach (UIButton uIButton in array)
		{
			if (uIButton.name.Contains("Button - BuyButton"))
			{
				return uIButton;
			}
		}
		return null;
	}

	private UIButton GetPreviousButton(int index)
	{
		for (int num = index - 1; num >= 0; num--)
		{
			Transform child = ScrollGrid.GetChild(num);
			UIButton[] componentsInChildren = child.GetComponentsInChildren<UIButton>();
			UIButton[] array = componentsInChildren;
			foreach (UIButton uIButton in array)
			{
				if (uIButton.name.Contains("Button - BuyButton"))
				{
					return uIButton;
				}
			}
		}
		return null;
	}

	public override void ReloadData()
	{
		Init();
		if (GameController.instance != null)
		{
			ShowTabs(false, false, false, false, true);
			return;
		}
		EnableTabs(true);
		ShowTabs(true, true, true, true, true);
	}

	private void Update()
	{
		if (_repositionFirstTime && (!ScrollView.GetComponent<SpringPanel>() || !ScrollView.GetComponent<SpringPanel>().enabled))
		{
			ScrollView.RestrictWithinBounds(false);
			if ((bool)ScrollView.GetComponent<SpringPanel>() && ScrollView.GetComponent<SpringPanel>().enabled)
			{
				ScrollView.GetComponent<SpringPanel>().strength = 30f;
				_repositionFirstTime = false;
			}
		}
	}

	private void LateUpdate()
	{
		UpdateTimer();
	}

	private void UpdateTimer()
	{
		if (shopOfferActive || flasOfferActive)
		{
			int num = ((!shopOfferActive) ? GameData.Instance.OfferManager.GetRemainingTime() : GameData.Instance.ShopIAPManager.GetRemainingTime());
			if (num <= 0)
			{
				GetOffersInfo();
				OfferFinished();
				ReloadData();
			}
			else if (TimerLabel != null)
			{
				TimerLabel.SetText(PrototypeHelper.FormatTimeHourMinSec(num));
			}
		}
	}

	private void CreateShopBoosters(List<BaseItem> items)
	{
		int num = 0;
		ScrollView.ResetPosition();
		for (int i = 0; i < items.Count; i++)
		{
			if (items[i].ItemInShop && items[i].ItemType != PowerUpType.LIFE && items[i].ItemType != PowerUpType.ENERGY)
			{
				GameObject gameObject = NGUITools.AddChild(ScrollGrid.gameObject, itemsPrefab);
				ContainerShopItem component = gameObject.GetComponent<ContainerShopItem>();
				component.ItemKind = _shopContent;
				_shopItems.Add(component);
				component.Init(items[i]);
				_shopItems[num].EnableButton(_shopItems[num].ItemUserState.ShopButtonCanBuyItem);
				_shopItems[num].BuyButton.name = "Button - BuyButton " + i;
				num++;
			}
		}
		SharedDataDragon.Instance.ShopType = SHOP_KIND.ITEMS;
		ScrollGrid.Reposition();
		ScrollView.ResetPosition();
		if (_firstTime)
		{
			_localPosition = ScrollView.transform.localPosition;
		}
		ScrollView.transform.localPosition = _localPosition + new Vector3((float)Screen.width + 200f, 0f, 0f);
		_repositionFirstTime = true;
		ScrollView.RestrictWithinBounds(false);
		RegisterBuyButtonHandlers();
		RefreshAll();
		AddSuportPad();
		GetOffersInfo();
	}

	private static int SortByOrder(int o1, int o2)
	{
		return (o1 > o2) ? 1 : ((o1 < o2) ? (-1) : 0);
	}

	private void CreateDragons()
	{
		ScrollView.ResetPosition();
		GameObject gameObject = null;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = 0; i < GameData.Instance.GetDragonCount(); i++)
		{
			dictionary.Add(GameData.Instance.GetDragonById(i).ShopOrder, i);
		}
		List<int> list = new List<int>(dictionary.Keys);
		list.Sort(SortByOrder);
		for (int j = 0; j < list.Count; j++)
		{
			DragonData dragonData = null;
			GameObject gameObject2 = NGUITools.AddChild(ScrollGrid.gameObject, dragonsPrefab);
			bool flag = false;
			int num = dictionary[list[j]];
			dragonData = GameData.Instance.GetDragonById(num);
			flag = UserState.Instance.OwnsDragon(GameData.Instance.GetDragonById(num));
			gameObject2.name = "ContainerChangeDragon" + num;
			ContainerDragonBook component = gameObject2.GetComponent<ContainerDragonBook>();
			if (component != null)
			{
				component.EventTooltip += HandleEventTooltip;
				component.CanChangeDragon = false;
				component.IsInShop = true;
				component.IsInSkinsShop = false;
				component.IsDragonsBook = false;
				component.reloadParams(flag, dragonData, num);
			}
			component.button.name = "Button - BuyButton " + j;
			_dragons.Add(gameObject2.GetComponent<ContainerDragonBook>());
			if (gameObject == null && SharedDataDragon.Instance.ShouldCenterDragon && SharedDataDragon.Instance.CenterDragonId == num)
			{
				SharedDataDragon.Instance.ProcessCenterShopOnDragon();
				gameObject = gameObject2;
			}
		}
		if (GameData.Instance.GetDragonCount() < 5)
		{
			for (int k = GameData.Instance.GetDragonCount(); k < 5; k++)
			{
				GameObject item = NGUITools.AddChild(ScrollGrid.gameObject, emptyPrefab);
				_emptyElements.Add(item);
			}
		}
		SharedDataDragon.Instance.ShopType = SHOP_KIND.DRAGONS;
		ScrollGrid.Reposition();
		ScrollView.ResetPosition();
		if (_firstTime)
		{
			_localPosition = ScrollView.transform.localPosition;
		}
		ScrollView.transform.localPosition = _localPosition + new Vector3((float)Screen.width + 200f, 0f, 0f);
		if (gameObject != null)
		{
			ScrollGrid.GetComponent<UICenterOnChild>().CenterOnDragonLandMenu(gameObject.transform);
		}
		else
		{
			_repositionFirstTime = true;
		}
		ScrollView.RestrictWithinBounds(false);
		if (TutorialManager.Instance.IsTutorialActive())
		{
			TutorialManager.Instance.ThrowEvent();
		}
		AddSuportPad();
		GetOffersInfo();
	}

	private void CreateDragonsSkins()
	{
		ScrollView.ResetPosition();
		int num = 0;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = 0; i < GameData.Instance.GetDragonCount(); i++)
		{
			dictionary.Add(GameData.Instance.GetDragonById(i).ShopOrder, i);
		}
		List<int> list = new List<int>(dictionary.Keys);
		list.Sort(SortByOrder);
		for (int j = 0; j < list.Count; j++)
		{
			int num2 = dictionary[list[j]];
			DragonData dragonById = GameData.Instance.GetDragonById(num2);
			if (dragonById == null || dragonById.ComingSoonDragon)
			{
				continue;
			}
			List<SkinsDragon> dragonSkinsByDragonId = GameData.Instance.GetDragonSkinsByDragonId(num2);
			for (int k = 0; k < dragonSkinsByDragonId.Count; k++)
			{
				if (dragonSkinsByDragonId[k].SkinID > 0 && dragonSkinsByDragonId[k].InStore)
				{
					GameObject gameObject = NGUITools.AddChild(ScrollGrid.gameObject, dragonsPrefab);
					bool isUsed = UserState.Instance.OwnsDragon(GameData.Instance.GetDragonById(num2));
					bool isUsedSkin = UserState.Instance.HasSkinOwned(dragonById, dragonSkinsByDragonId[k].SkinID);
					ContainerDragonBook component = gameObject.GetComponent<ContainerDragonBook>();
					if (component != null)
					{
						component.EventTooltip += HandleEventTooltip;
						component.CanChangeDragon = false;
						component.IsInShop = false;
						component.IsInSkinsShop = true;
						component.IsDragonsBook = false;
						component.reloadParamsSkins(isUsed, isUsedSkin, dragonById, num2, dragonSkinsByDragonId[k].SkinID);
					}
					component.button.name = "Button - BuyButton " + num;
					_dragonsSkins.Add(gameObject.GetComponent<ContainerDragonBook>());
					num++;
				}
			}
		}
		if (num < 5)
		{
			for (int l = num; l < 5; l++)
			{
				GameObject item = NGUITools.AddChild(ScrollGrid.gameObject, emptyPrefab);
				_emptyElements.Add(item);
			}
		}
		SharedDataDragon.Instance.ShopType = SHOP_KIND.DRAGON_SKINS;
		ScrollGrid.Reposition();
		ScrollView.ResetPosition();
		if (_firstTime)
		{
			_localPosition = ScrollView.transform.localPosition;
		}
		ScrollView.transform.localPosition = _localPosition + new Vector3((float)Screen.width + 200f, 0f, 0f);
		_repositionFirstTime = true;
		ScrollView.RestrictWithinBounds(false);
		AddSuportPad();
		GetOffersInfo();
	}

	private void CreateShopItems(List<BaseItem> items)
	{
		ScrollView.ResetPosition();
		for (int i = 0; i < items.Count; i++)
		{
			GameObject gameObject = NGUITools.AddChild(ScrollGrid.gameObject, itemsPrefab);
			ContainerShopItem component = gameObject.GetComponent<ContainerShopItem>();
			component.ItemKind = _shopContent;
			_shopItems.Add(component);
			component.ItemKind = SHOP_KIND.ITEMS;
			component.Init(items[i]);
			component.EnableButton(component.ItemUserState.ShopButtonCanBuyItem);
		}
		ScrollGrid.Reposition();
		ScrollView.ResetPosition();
		if (_firstTime)
		{
			_localPosition = ScrollView.transform.localPosition;
		}
		ScrollView.transform.localPosition = _localPosition + new Vector3((float)Screen.width + 200f, 0f, 0f);
		_repositionFirstTime = true;
		ScrollView.RestrictWithinBounds(false);
		RefreshAll();
		AddSuportPad();
		GetOffersInfo();
	}

	private void HandleEventTooltip(object sender, OnTooltip e)
	{
		if (e._container.IsInShop)
		{
			foreach (ContainerDragonBook dragon in _dragons)
			{
				if (dragon.GetInstanceID() == e._container.GetInstanceID())
				{
					e._container.toolTip.gameObject.SetActive(e._container.TooltipIsShown);
				}
				else
				{
					dragon.toolTip.gameObject.SetActive(false);
					dragon.TooltipIsShown = false;
				}
			}
			return;
		}
		if (!e._container.IsInSkinsShop)
		{
			return;
		}
		foreach (ContainerDragonBook dragonsSkin in _dragonsSkins)
		{
			if (dragonsSkin.GetInstanceID() == e._container.GetInstanceID())
			{
				e._container.toolSkinTip.gameObject.SetActive(e._container.TooltipIsShown);
				continue;
			}
			dragonsSkin.toolSkinTip.gameObject.SetActive(false);
			dragonsSkin.TooltipIsShown = false;
		}
	}

	public void OpenNotEnoughCoinsPopup(OfferData.TransactionType triggered, int coins)
	{
		NodemapScenesController.Instance.commonElementsObj.OpenNotEnough(NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_COINS, triggered, coins);
		SharedDataDragon.Instance.ShopType = _shopContent;
	}

	public void OpenNotEnoughGemsPopup(OfferData.TransactionType triggered, int gems)
	{
		NodemapScenesController.Instance.commonElementsObj.OpenNotEnough(NodeMapPopUpController.PopupOpen.NOT_ENOUGHT_GEMS, triggered, gems);
		SharedDataDragon.Instance.ShopType = _shopContent;
	}

	private void CreateShopItems(IEnumerable<IAPData> iaps, SHOP_KIND shopType)
	{
		int num = 0;
		GameObject gameObject = null;
		for (int i = 0; i < iaps.Count(); i++)
		{
			IAPData iAPData = iaps.ElementAt(i);
			if (iAPData.Show && (!iAPData.VideoAd || (GameData.Instance.GetVideoAdsData().Enable && ServiceLocator.Instance.VideoAdMgr.ShowVideoAdRewardAccesors)))
			{
				GameObject gameObject2 = NGUITools.AddChild(ScrollGrid.gameObject, itemsPrefab);
				ContainerShopItem component = gameObject2.GetComponent<ContainerShopItem>();
				_shopItems.Add(component);
				component.BuyButton.name = "Button - BuyButton " + i;
				component.Init(iAPData);
				component.EnableButton(true);
				if (gameObject == null && GameData.Instance.OfferManager.CanBeBought && GameData.Instance.OfferManager.Offer.IDPackOffered == iAPData.Id)
				{
					gameObject = gameObject2;
				}
				num++;
			}
		}
		SharedDataDragon.Instance.ShopType = shopType;
		ScrollGrid.Reposition();
		ScrollView.ResetPosition();
		if (gameObject != null)
		{
			ScrollGrid.GetComponent<UICenterOnChild>().CenterOnDragonLandMenu(gameObject.transform);
		}
		else
		{
			_localPosition = ScrollView.transform.localPosition;
		}
		ScrollView.transform.localPosition = _localPosition + new Vector3((float)Screen.width + 200f, 0f, 0f);
		_repositionFirstTime = true;
		ScrollView.RestrictWithinBounds(false);
		RegisterBuyButtonHandlers();
		RefreshAll();
		AddSuportPad();
		GetOffersInfo();
	}

	private void DestroyCurrentItems()
	{
		if (_shopContent == SHOP_KIND.DRAGONS)
		{
			DestroyDragons();
		}
		else if (_shopContent == SHOP_KIND.DRAGON_SKINS)
		{
			DestroyDragonsSkins();
		}
		else
		{
			DestroyItems();
		}
	}

	private void DestroyItems()
	{
		UnregisterBuyButtonHandlers();
		for (int i = 0; i < _shopItems.Count; i++)
		{
			NGUITools.Destroy(_shopItems[i].gameObject);
		}
		_shopItems.Clear();
	}

	private void DestroyDragons()
	{
		for (int i = 0; i < _dragons.Count; i++)
		{
			_dragons[i].EventTooltip -= HandleEventTooltip;
			NGUITools.Destroy(_dragons[i].gameObject);
		}
		_dragons.Clear();
		DestroyEmptyElements();
	}

	private void DestroyDragonsSkins()
	{
		for (int i = 0; i < _dragonsSkins.Count; i++)
		{
			_dragonsSkins[i].EventTooltip -= HandleEventTooltip;
			NGUITools.Destroy(_dragonsSkins[i].gameObject);
		}
		_dragonsSkins.Clear();
		DestroyEmptyElements();
	}

	private void DestroyEmptyElements()
	{
		for (int i = 0; i < _emptyElements.Count; i++)
		{
			NGUITools.Destroy(_emptyElements[i]);
		}
		_emptyElements.Clear();
	}

	private void PlayParticleEffect(GameObject sender)
	{
		if (sender != null)
		{
			GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.BUY_SMALL, sender.transform.position);
			if (gameObject != null)
			{
				gameObject.transform.parent = sender.transform;
				gameObject.transform.ChangeLayerAndChildrens(DLUIController.GUILayer5);
			}
		}
	}

	private void PlaySoundPurchase(PayMethod pm)
	{
		switch (pm)
		{
		case PayMethod.COINS:
			MasterAudio.PlaySoundAndForget("EFBuyCoins");
			break;
		case PayMethod.GEMS:
			MasterAudio.PlaySoundAndForget("EFBuyGems");
			break;
		}
	}

	private OfferData.TransactionType GetPopupTriggered(SHOP_KIND shopKind)
	{
		switch (shopKind)
		{
		case SHOP_KIND.DRAGONS:
			return OfferData.TransactionType.DRAGON;
		case SHOP_KIND.DRAGON_SKINS:
			return OfferData.TransactionType.SKIN;
		case SHOP_KIND.ITEMS:
			return OfferData.TransactionType.ITEMS;
		case SHOP_KIND.IAP_GOLD:
			return OfferData.TransactionType.IAP_GOLD;
		case SHOP_KIND.IAP_GEMS:
			return OfferData.TransactionType.IAP_GEMS;
		default:
			return OfferData.TransactionType.OTHER;
		}
	}

	private void OnBuyItemClicked(object sender, ItemBoughtArgs e)
	{
		if (e.PurchaseKind == SHOP_KIND.ITEMS)
		{
			BaseItem baseItem = GameData.Instance.ItemManager.FindById(e.ItemId);
			if (baseItem.CanBuyItem)
			{
				PlayParticleEffect(e.Item);
				baseItem.BuyItem();
				PlaySoundPurchase(baseItem.BuyUsing);
			}
			else if (baseItem.BuyUsing == PayMethod.COINS)
			{
				OpenNotEnoughCoinsPopup(GetPopupTriggered(e.PurchaseKind), baseItem.Price);
			}
			else if (baseItem.BuyUsing == PayMethod.GEMS && GameData.Instance.OfferManager.CheckNeedShowOffer(OfferData.TransactionType.ITEMS) && !shopOfferActive)
			{
				UIController.Instance.Push(POPUP_TYPE.FLASH_OFFER);
				PopupFlashOffer.Instance.GemsMissing = baseItem.Price - UserState.Instance.Gems;
				PopupFlashOffer.Instance.Trigger = OfferData.TransactionType.ITEMS;
			}
			else
			{
				OpenNotEnoughGemsPopup(GetPopupTriggered(e.PurchaseKind), baseItem.Price);
			}
			RefreshAll();
		}
		else
		{
			if (e.PurchaseKind != SHOP_KIND.IAP_GEMS && e.PurchaseKind != SHOP_KIND.IAP_GOLD)
			{
				return;
			}
			IAPData iAPDataById = GameData.Instance.GetIAPDataById(e.IAPIdentifier);
			if (iAPDataById.PayedPurchase)
			{
				UIController.Instance.LockBackButton();
				if (GameData.Instance.OfferManager.CanBeBought && GameData.Instance.GetIAPDataByInternalId(GameData.Instance.OfferManager.Offer.IDPackOffered).IapId == e.IAPIdentifier)
				{
					GameData.Instance.OfferManager.BuyOffer();
				}
				else
				{
					InAppPurchaseHelper.OnPurchaseProductButtonClicked(e.IAPIdentifier);
				}
			}
			else if (!UserState.Instance.CanBuyNotPaidIAP(iAPDataById, "shop gold", iAPDataById.Id.ToString()))
			{
				if (iAPDataById.CostResource.TypeResource == GameResourcesManager.ResourceType.GEMS)
				{
					OpenNotEnoughGemsPopup(GetPopupTriggered(e.PurchaseKind), iAPDataById.Gems);
				}
				else if (iAPDataById.CostResource.TypeResource == GameResourcesManager.ResourceType.GOLD)
				{
					OpenNotEnoughCoinsPopup(GetPopupTriggered(e.PurchaseKind), iAPDataById.Coins);
				}
			}
		}
	}

	public void EnableAllButtons(bool enable)
	{
		buyLoading.SetActive(!enable);
		if (enable)
		{
			UIController.Instance.UnLockBackButton();
			RefreshAll();
		}
		else
		{
			UIController.Instance.LockBackButton();
		}
	}

	private void EnableScrollView(bool enable)
	{
		ScrollView.enabled = enable;
	}

	private void EnableCloseButton(bool enable)
	{
		if (CloseButton != null)
		{
			CloseButton.isEnabled = enable;
			CloseButton.state = ((!enable) ? UIButtonColor.State.Disabled : UIButtonColor.State.Normal);
		}
	}

	private void RefreshShopItems()
	{
		foreach (ContainerShopItem shopItem in _shopItems)
		{
			shopItem.Refresh();
		}
	}

	private void RefreshUserResources()
	{
		TotalCoinsLabel.SetText(UserState.Instance.Coins.ToString());
		TotalGemsLabel.SetText(UserState.Instance.Gems.ToString());
	}

	public void RefreshAll()
	{
		RefreshShopItems();
		foreach (ContainerShopResourceItems shopCrystal in _shopCrystals)
		{
			shopCrystal.Refresh();
		}
		foreach (ContainerShopResourceItems shopPotion in _shopPotions)
		{
			shopPotion.Refresh();
		}
	}

	private void RegisterBuyButtonHandlers()
	{
		foreach (ContainerShopItem shopItem in _shopItems)
		{
			shopItem.BuyButtonClicked += OnBuyItemClicked;
		}
		foreach (ContainerShopResourceItems shopCrystal in _shopCrystals)
		{
			shopCrystal.BuyButtonClicked += OnBuyItemClicked;
		}
		foreach (ContainerShopResourceItems shopPotion in _shopPotions)
		{
			shopPotion.BuyButtonClicked += OnBuyItemClicked;
		}
	}

	private void UnregisterBuyButtonHandlers()
	{
		foreach (ContainerShopItem shopItem in _shopItems)
		{
			shopItem.BuyButtonClicked -= OnBuyItemClicked;
		}
		foreach (ContainerShopResourceItems shopCrystal in _shopCrystals)
		{
			shopCrystal.BuyButtonClicked -= OnBuyItemClicked;
		}
		foreach (ContainerShopResourceItems shopPotion in _shopPotions)
		{
			shopPotion.BuyButtonClicked -= OnBuyItemClicked;
		}
	}

	public void onclickPlay()
	{
	}

	private void SetShopItemsEnable(bool enabled)
	{
		foreach (ContainerShopItem shopItem in _shopItems)
		{
			shopItem.EnableButton(enabled);
		}
	}

	public void ClosePopupFlow()
	{
		OnClose();
	}

	public override void Close()
	{
		UnregisterBuyButtonHandlers();
		base.Close();
	}

	public void ShowGameItems()
	{
		if (_shopContent != SHOP_KIND.ITEMS)
		{
			SelectBoosters();
			DestroyCurrentItems();
			_shopContent = SHOP_KIND.ITEMS;
			CreateShopBoosters(GameData.Instance.ItemManager.ShopItems);
		}
	}

	public void ShowDragons()
	{
		if (_shopContent != SHOP_KIND.DRAGONS)
		{
			SelectDragons();
			DestroyCurrentItems();
			_shopContent = SHOP_KIND.DRAGONS;
			CreateDragons();
		}
	}

	public void ShowDragonsSkins()
	{
		if (_shopContent != SHOP_KIND.DRAGON_SKINS)
		{
			SelectDragonsSkins();
			DestroyCurrentItems();
			_shopContent = SHOP_KIND.DRAGON_SKINS;
			CreateDragonsSkins();
		}
	}

	public void ShowIAPGems()
	{
		if (_shopContent != SHOP_KIND.IAP_GEMS)
		{
			SelectGems();
			DestroyCurrentItems();
			_shopContent = SHOP_KIND.IAP_GEMS;
			CreateShopItems(GameData.Instance.GetIAPGems(), SHOP_KIND.IAP_GEMS);
		}
	}

	public void ShowIAPGold()
	{
		if (_shopContent != SHOP_KIND.IAP_GOLD)
		{
			SelectCoins();
			DestroyCurrentItems();
			_shopContent = SHOP_KIND.IAP_GOLD;
			CreateShopItems(GameData.Instance.GetIAPGold(), SHOP_KIND.IAP_GOLD);
		}
	}

	public void OnRecievedProducts(object sender, EventArgs args)
	{
		_IAPConfirmed = true;
	}

	private void EnableTabs(bool enable)
	{
		BoosterTabSprite.isEnabled = enable;
		GemsTabSprite.isEnabled = enable;
		CoinsTabSprite.isEnabled = enable;
		DragonsTabSprite.isEnabled = enable;
		DragonsSkinsTabSprite.isEnabled = enable;
	}

	private void ShowTabs(bool dragonTab, bool skinTab, bool itemTab, bool coinTab, bool gemTab)
	{
		BoosterTabSprite.gameObject.SetActive(itemTab);
		GemsTabSprite.gameObject.SetActive(gemTab);
		CoinsTabSprite.gameObject.SetActive(coinTab);
		DragonsTabSprite.gameObject.SetActive(dragonTab);
		DragonsSkinsTabSprite.gameObject.SetActive(skinTab);
	}

	private void EnableOnlyTabs(bool dragonTab, bool skinTab, bool itemTab, bool coinTab, bool gemTab)
	{
		BoosterTabSprite.isEnabled = itemTab;
		GemsTabSprite.isEnabled = gemTab;
		CoinsTabSprite.isEnabled = coinTab;
		DragonsTabSprite.isEnabled = dragonTab;
		DragonsSkinsTabSprite.isEnabled = skinTab;
	}

	private void RestoreDefaultTabsUI()
	{
		SetChildsToSelected(BoosterTabSprite.gameObject, false);
		SetChildsToSelected(GemsTabSprite.gameObject, false, gemOfferActive || flasOfferActive);
		SetChildsToSelected(CoinsTabSprite.gameObject, false, goldOfferActive);
		SetChildsToSelected(DragonsTabSprite.gameObject, false);
		SetChildsToSelected(DragonsSkinsTabSprite.gameObject, false);
	}

	public void OfferFinished()
	{
		SetChildsToSelected(CoinsTabSprite.gameObject, _shopContent == SHOP_KIND.IAP_GOLD, goldOfferActive);
		SetChildsToSelected(GemsTabSprite.gameObject, _shopContent == SHOP_KIND.IAP_GEMS, gemOfferActive || flasOfferActive);
	}

	private void SetChildsToSelected(GameObject obj, bool selected, bool hasOffer = false)
	{
		obj.GetComponent<UISprite>().enabled = selected;
		foreach (Transform item in obj.transform)
		{
			if (item.name == "Selected")
			{
				item.gameObject.SetActive(selected && !hasOffer);
			}
			else if (item.name == "NotSelected")
			{
				item.gameObject.SetActive(!selected && !hasOffer);
			}
			else if (item.name == "Selected Offer")
			{
				item.gameObject.SetActive(selected && hasOffer);
			}
			else if (item.name == "NotSelected Offer")
			{
				item.gameObject.SetActive(!selected && hasOffer);
			}
		}
	}

	private void SelectBoosters()
	{
		RestoreDefaultTabsUI();
		SetChildsToSelected(BoosterTabSprite.gameObject, true);
	}

	private void SelectCoins()
	{
		RestoreDefaultTabsUI();
		SetChildsToSelected(CoinsTabSprite.gameObject, true, goldOfferActive);
	}

	private void SelectGems()
	{
		RestoreDefaultTabsUI();
		SetChildsToSelected(GemsTabSprite.gameObject, true, gemOfferActive || flasOfferActive);
	}

	private void SelectDragons()
	{
		RestoreDefaultTabsUI();
		SetChildsToSelected(DragonsTabSprite.gameObject, true);
	}

	private void SelectDragonsSkins()
	{
		RestoreDefaultTabsUI();
		SetChildsToSelected(DragonsSkinsTabSprite.gameObject, true);
	}

	public override void OnBack()
	{
		NodemapScenesController.Instance.InitScreenUI.OnBack();
	}
}
