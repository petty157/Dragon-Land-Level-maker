using System;
using System.Collections.Generic;
using UnityEngine;

public class ContainerStorageItem : MonoBehaviour
{
	public UISprite ItemSprite;

	public UILabel ItemNameLabel;

	public UILabel PriceLabel;

	public UILabel NumItemsUserOwnsLabel;

	public UIButton BuyButton;

	public UISprite GemSprite;

	public UISprite RecommendedSprite;

	public UISprite Arrow;

	public UIWidget ArrowPoint;

	private GameObject _item;

	private ItemData _itemData;

	[HideInInspector]
	public Vector3 OriginalButtonPosition;

	private List<UIWidget> _childWidgets = new List<UIWidget>();

	public event EventHandler<ItemUsedArgs> UseItemButtonClicked;

	public ContainerStorageItem Init(int itemUserStateId)
	{
		base.transform.name = "CointainerStorageItem" + itemUserStateId;
		UIButton buyButton = BuyButton;
		buyButton.name = buyButton.name + itemUserStateId + string.Empty;
		_itemData = GameData.Instance.GetItemById(itemUserStateId);
		_childWidgets = new List<UIWidget>(BuyButton.gameObject.GetComponentsInChildren<UIWidget>());
		ItemSprite.spriteName = string.Empty;
		_item = UnityEngine.Object.Instantiate(ResourcesEx.Load(_itemData.PrefabName)) as GameObject;
		_item.transform.parent = base.transform;
		_item.transform.localScale = Vector3.one * 110f;
		_item.transform.localRotation = Quaternion.Euler(-10f, 25f, -5f);
		_item.transform.ChangeLayerAndChildrens(DLUIController.GUILayer5);
		InitializeBooster component = _item.GetComponent<InitializeBooster>();
		component.SetUse(InitializeBooster.BoosterUse.GUI);
		OriginalButtonPosition = BuyButton.transform.localPosition;
		return this;
	}

	public GameObject GetItem()
	{
		return _item;
	}

	public void EnableButton(bool isEnabled)
	{
		foreach (UIWidget childWidget in _childWidgets)
		{
			childWidget.color = ((!isEnabled) ? BuyButton.disabledColor : BuyButton.defaultColor);
		}
		BuyButton.isEnabled = isEnabled;
		BuyButton.state = ((!isEnabled) ? UIButtonColor.State.Disabled : UIButtonColor.State.Normal);
	}

	public void EnableRecommended()
	{
		RecommendedSprite.gameObject.SetActive(true);
	}

	public void ChangeColorToYellow()
	{
		UISprite component = PriceLabel.transform.parent.GetComponent<UISprite>();
		component.spriteName = "bt-yellow";
		PriceLabel.transform.parent.parent.GetComponent<UIButton>().normalSprite = "bt-yellow";
	}

	public void ChangeToBuy()
	{
		GemSprite.gameObject.SetActive(true);
		UISprite component = PriceLabel.transform.parent.GetComponent<UISprite>();
		component.spriteName = "bt-yellow";
		PriceLabel.transform.parent.parent.GetComponent<UIButton>().normalSprite = "bt-yellow";
		PriceLabel.SetText(_itemData.PriceGems.ToString());
		NumItemsUserOwnsLabel.gradientTop = Color.red;
		NumItemsUserOwnsLabel.gradientBottom = Color.red;
	}

	public void ReloadSelect()
	{
		PriceLabel.SetKey("Use");
	}

	public void OnUseButtonClicked()
	{
		if (this.UseItemButtonClicked != null)
		{
			this.UseItemButtonClicked(this, new ItemUsedArgs(_itemData));
		}
	}

	private void LateUpdate()
	{
		if ((bool)_item)
		{
			Vector3 position = ItemSprite.transform.position;
			_item.transform.position = position;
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
