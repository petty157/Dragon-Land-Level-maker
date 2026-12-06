using System;
using System.Collections.Generic;
using UnityEngine;

public class ContainerShopResourceItems : MonoBehaviour
{
	public SHOP_KIND ItemKind;

	public UISprite ItemSprite;

	public UISprite ItemSpriteIAP;

	public UILabel ItemNameLabel;

	public UILabel PriceLabel;

	public UIWidget NumItemsUserOwnsContainer;

	public UILabel NumItemsUserOwnsLabel;

	public UIButton BuyButton;

	public Color defaultColor = Color.white;

	public Color disabledColor = Color.grey;

	private GameObject _item;

	private bool _active = true;

	private ShopItemData _iapData;

	private List<UIWidget> _childWidgets = new List<UIWidget>();

	private PotionItem _potionItem;

	public UISprite backGrass;

	public UISprite frontGrass;

	public UISprite shadow;

	public UILabel freePercentLabel;

	public UILabel amountLabel;

	public UISprite SpriteCrystal;

	public event EventHandler<ItemBoughtArgs> BuyButtonClicked;

	public ContainerShopResourceItems Init(ShopItemData iapData)
	{
		_iapData = iapData;
		_childWidgets = new List<UIWidget>(BuyButton.gameObject.GetComponentsInChildren<UIWidget>());
		CreateShopItem();
		Refresh();
		return this;
	}

	public ContainerShopResourceItems Init(PotionItem potionItem)
	{
		_potionItem = potionItem;
		_childWidgets = new List<UIWidget>(BuyButton.gameObject.GetComponentsInChildren<UIWidget>());
		Refresh();
		return this;
	}

	public void CreateShopItem()
	{
		if (_iapData != null)
		{
			backGrass.enabled = true;
			frontGrass.enabled = true;
			shadow.enabled = true;
			_item = UnityEngine.Object.Instantiate(ResourcesEx.Load(GameResourcesManager.GetUIPrefab(_iapData.Type))) as GameObject;
			_item.transform.parent = ItemSprite.transform;
			_item.transform.localScale = Vector3.one * 120f;
			_item.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel2"));
			SpriteCrystal.spriteName = GameResourcesManager.GetIconResource(_iapData.Type);
			ItemSpriteIAP.spriteName = string.Empty;
			ItemSpriteIAP.gameObject.SetActive(false);
		}
		else if (_potionItem != null)
		{
			_item = UnityEngine.Object.Instantiate(ResourcesEx.Load(_potionItem.PrefabGUI)) as GameObject;
			_item.transform.parent = ItemSprite.transform;
			_item.transform.localScale = Vector3.one * 110f;
			_item.transform.localRotation = Quaternion.Euler(-10f, 25f, -5f);
			_item.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel2"));
			ItemSpriteIAP.gameObject.SetActive(false);
		}
		Refresh();
	}

	private void LateUpdate()
	{
		if ((bool)_item)
		{
			Vector3 position = ItemSprite.transform.position;
			_item.transform.position = position;
		}
	}

	public void Refresh()
	{
		if (_iapData != null)
		{
			if (_iapData.Type == GameResourcesManager.ResourceType.RED_CRYSTAL)
			{
				NumItemsUserOwnsLabel.SetText(PrototypeHelper.FormatValueWithPoints(UserState.Instance.RedCrystals));
			}
			else if (_iapData.Type == GameResourcesManager.ResourceType.LIVES)
			{
				NumItemsUserOwnsLabel.SetText(PrototypeHelper.FormatValueWithPoints(UserState.Instance.Lives));
			}
			else if (_iapData.Type == GameResourcesManager.ResourceType.KEY)
			{
				NumItemsUserOwnsLabel.SetText(PrototypeHelper.FormatValueWithPoints(UserState.Instance.Keys));
			}
			PriceLabel.SetText(PrototypeHelper.FormatValueWithPoints(_iapData.Gems));
			ItemNameLabel.SetKey(_iapData.Name);
			amountLabel.SetText("x" + PrototypeHelper.FormatValueWithPoints(_iapData.Amount));
			EnableButton(true);
		}
	}

	public void EnableButton(bool isEnabled)
	{
		foreach (UIWidget childWidget in _childWidgets)
		{
			childWidget.color = ((!isEnabled) ? disabledColor : defaultColor);
		}
		if ((bool)BuyButton)
		{
			BuyButton.isEnabled = isEnabled;
			BuyButton.state = ((!isEnabled) ? UIButtonColor.State.Disabled : UIButtonColor.State.Normal);
		}
	}

	public void OnBuyButtonClicked()
	{
		if (_active && this.BuyButtonClicked != null)
		{
			if (_iapData != null)
			{
				this.BuyButtonClicked(this, new ItemBoughtArgs(ItemKind, _iapData.Id, string.Empty, _item));
			}
			else if (_potionItem != null)
			{
				this.BuyButtonClicked(this, new ItemBoughtArgs(SHOP_KIND.EXP_POTIONS, _potionItem.ID, string.Empty, _item));
			}
		}
	}

	private void OnDestroy()
	{
		if ((bool)_item)
		{
			UnityEngine.Object.DestroyImmediate(_item);
		}
	}
}
