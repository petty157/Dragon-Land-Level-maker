using UnityEngine;

public class BoosterCellController : MonoBehaviour
{
	private ItemData _iData;

	private ItemUserState _item;

	private BoosterInventoryController _bic;

	public UITexture BoosterTexture;

	public UILabel amountLabel;

	public UILabel noItemLabel;

	public UISprite noItemSprite;

	private bool hasItem;

	private bool goToShop;

	private void Start()
	{
		goToShop = GameData.Instance.GetGlobalByKey("booster_to_shop_active").AsBool;
	}

	public void Init(ItemData id, BoosterInventoryController bic)
	{
		_iData = id;
		_item = UserState.Instance.GetItemUserStateById(_iData.Id);
		_bic = bic;
		UIButton componentInChildren = GetComponentInChildren<UIButton>();
		if (componentInChildren != null)
		{
			componentInChildren.name = "Booster container button " + _iData.Id;
		}
		hasItem = _item != null && _item.Count > 0;
		noItemLabel.gameObject.SetActive(!hasItem);
		noItemSprite.gameObject.SetActive(!hasItem);
		amountLabel.gameObject.SetActive(hasItem);
		if (hasItem)
		{
			amountLabel.SetText(_item.Count.ToString());
		}
		BoosterTexture.mainTexture = Resources.Load(GetIconName()) as Texture;
	}

	public string GetIconName()
	{
		return GameResourcesManager.GetBoosterIconResourceByType(_iData.ItemType);
	}

	public void OnClick()
	{
		if (GameData.Instance.GetGlobalSettingsByKeyBool("remove_boosters_bosses_levels", false) && NodeMapHelper.IsBossNode(GAMEMODE.EPISODE, UserState.Instance.CurrentLevel) && !TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.RECOMMENDED_LIFE))
		{
			CreateLabel("tid_not_use_boosters_bosses");
		}
		else if (hasItem || TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.BOOSTER_STORAGE))
		{
			if (TutorialManager.Instance.GetTypeTutorial() != TutorialManager.Tutorials.RECOMMENDED_LIFE)
			{
				TutorialManager.Instance.CheckSkipTutorial(TutorialManager.Tutorials.BOOSTER_STORAGE);
			}
			GameController.instance.PlayerUsedItem(_iData);
			TutorialManager.Instance.ThrowEvent();
			Init(_iData, _bic);
			if (_bic != null)
			{
				_bic.OnClick();
			}
		}
		else if (goToShop)
		{
			CreateLabel("tid_boosters_go_to_shop");
		}
	}

	private void CreateLabel(string tidMessage)
	{
		GameController.instance.AddExperience(GAMEPLAY_ITEM.BOOSTER_COLLECT);
		GameObject gameObject = Object.Instantiate(Resources.Load("PanelBooster")) as GameObject;
		gameObject.transform.parent = GameController.instance.GuiManager.containerAppearCollectedGem.transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.localRotation = Quaternion.identity;
		UILabel component = gameObject.GetComponent<UILabel>();
		if (component != null)
		{
			component.SetKey(tidMessage, false, _iData.Name);
		}
	}
}
