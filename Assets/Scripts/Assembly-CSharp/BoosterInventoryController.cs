using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BoosterInventoryController : MonoBehaviour
{
	public UISprite Arrow;

	public GameObject Inventory;

	private bool open;

	public UIGrid BoosterGrid;

	public GameObject BoosterObj;

	private bool recommActive;

	private ItemData recommendedItemData;

	private float timeToOpen = 0.1f;

	public void Reset()
	{
		recommActive = GameData.Instance.GetGlobalByKey("booster_suggestion_active").AsBool;
		ForceClosed();
		BoosterObj.transform.localScale = new Vector3(0f, 0f, 1f);
		recommendedItemData = null;
	}

	public void HideRecommendedBooster(ItemData id)
	{
		if (recommendedItemData != null && recommendedItemData.Id == id.Id)
		{
			TweenScale tweenScale = TweenScale.Begin(BoosterObj, timeToOpen, new Vector3(0f, 0f, 1f));
			tweenScale.from = Vector3.one;
			recommendedItemData = null;
		}
	}

	public void SetRecommendedBooster(ItemData id)
	{
		if (!recommActive)
		{
			return;
		}
		if (!TutorialManager.Instance.IsTutorialActive())
		{
			TutorialManager.Instance.CheckIsLoadTutorials(false, TutorialManager.Tutorials.RECOMMENDED_LIFE);
		}
		ItemUserState itemUserStateById = UserState.Instance.GetItemUserStateById(id.Id);
		if (itemUserStateById != null && itemUserStateById.Count > 0)
		{
			if (BoosterObj.transform.localScale.x != 0f && recommendedItemData != null && recommendedItemData.Id != id.Id)
			{
				TweenScale tweenScale = TweenScale.Begin(BoosterObj, timeToOpen, new Vector3(0f, 0f, 1f));
				tweenScale.from = Vector3.one;
				recommendedItemData = id;
				tweenScale.SetOnFinished(OnFinishScaleDown);
			}
			else if (BoosterObj.transform.localScale.x == 0f)
			{
				recommendedItemData = id;
				OnFinishScaleDown();
			}
		}
		else
		{
			HideRecommendedBooster(id);
		}
	}

	private void ReloadBoosters()
	{
		List<ItemData> source = new List<ItemData>(GameData.Instance.GetItems());
		source = source.OrderBy((ItemData x) => x.Order).ToList();
		List<Transform> childList = BoosterGrid.GetChildList();
		for (int num = 0; num < childList.Count; num++)
		{
			childList[num].parent = null;
			Object.Destroy(childList[num].gameObject);
		}
		for (int num2 = 0; num2 < source.Count; num2++)
		{
			ItemUserState itemUserStateById = UserState.Instance.GetItemUserStateById(source[num2].Id);
			if (source[num2].ShowOnStorage || (itemUserStateById != null && itemUserStateById.Count > 0 && source[num2].ItemCategory == PowerUpCategory.PREMIUM))
			{
				GameObject gameObject = NGUITools.AddChild(BoosterGrid.gameObject, BoosterObj);
				gameObject.transform.localScale = Vector3.one;
				gameObject.name = "Booster " + source[num2].Id;
				GameObject anchor = null;
				gameObject.GetComponent<BoosterCellController>().Init(source[num2], this);
				gameObject.GetComponent<UIWidget>().SetAnchor(anchor);
				gameObject.GetComponent<UIWidget>().UpdateAnchors();
				gameObject.GetComponentInChildren<UIButton>().gameObject.SetActive(true);
				BoosterGrid.Reposition();
			}
			BoosterGrid.Reposition();
		}
		AddSupportPad();
	}

	private void AddSupportPad()
	{
		if (!ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
		{
			return;
		}
		int childCount = BoosterGrid.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = BoosterGrid.transform.GetChild(i);
			if (i == 0)
			{
				UIButton componentInChildren = child.transform.GetComponentInChildren<UIButton>();
				string next = ((childCount <= 1) ? string.Empty : BoosterGrid.transform.GetChild(i + 1).gameObject.GetComponentInChildren<UIButton>().name);
				ProxyPadController.Instance.PadNavigation.LoadElementInScrollView(componentInChildren, next, string.Empty, false, true);
			}
			else if (i == childCount - 1)
			{
				UIButton componentInChildren2 = child.transform.GetComponentInChildren<UIButton>();
				string previous = ((childCount <= 1) ? string.Empty : BoosterGrid.transform.GetChild(i - 1).gameObject.GetComponentInChildren<UIButton>().name);
				ProxyPadController.Instance.PadNavigation.LoadElementInScrollView(componentInChildren2, string.Empty, previous, false, false);
			}
			else
			{
				UIButton componentInChildren3 = child.transform.GetComponentInChildren<UIButton>();
				string previous2 = BoosterGrid.transform.GetChild(i - 1).gameObject.GetComponentInChildren<UIButton>().name;
				string next2 = BoosterGrid.transform.GetChild(i + 1).gameObject.GetComponentInChildren<UIButton>().name;
				ProxyPadController.Instance.PadNavigation.LoadElementInScrollView(componentInChildren3, next2, previous2, false, false);
			}
		}
	}

	private void OnFinishScaleDown()
	{
		BoosterObj.GetComponent<BoosterCellController>().Init(recommendedItemData, null);
		TweenScale.Begin(BoosterObj, timeToOpen, Vector3.one).from = new Vector3(0f, 0f, 1f);
	}

	public void ForceClosed()
	{
		Inventory.transform.localScale = new Vector3(0f, 0f, 1f);
		Arrow.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
		open = false;
	}

	private void Open()
	{
		ReloadBoosters();
		TutorialManager.Instance.ThrowEvent();
		TweenScale.Begin(Inventory, timeToOpen, Vector3.one).from = new Vector3(0f, 0f, 1f);
		Arrow.transform.localRotation = Quaternion.Euler(0f, 0f, -90f);
	}

	private void Close()
	{
		TutorialManager.Instance.ThrowEvent();
		TweenScale.Begin(Inventory, timeToOpen, new Vector3(0f, 0f, 1f)).from = Vector3.one;
		Arrow.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
	}

	public void OnClick()
	{
		if (!open)
		{
			if (ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
			{
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
				ProxyPadController.Instance.PadControlManager.UnregisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.MENU, GUIMain.Instance.PressMenu);
				ProxyPadController.Instance.PadControlManager.RegisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.MENU, OnClick);
			}
			Open();
		}
		else
		{
			if (ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
			{
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
				ProxyPadController.Instance.PadNavigation.DisableFocus();
				ProxyPadController.Instance.PadNavigation.LooseFocus();
				ProxyPadController.Instance.PadControlManager.UnregisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.MENU, OnClick);
				ProxyPadController.Instance.PadControlManager.UnregisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.MENU);
			}
			Close();
		}
		open = !open;
	}

	private void OnDestroy()
	{
		ProxyPadController.Instance.PadControlManager.UnregisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.MENU, OnClick);
		ProxyPadController.Instance.PadControlManager.UnregisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.MENU);
	}
}
