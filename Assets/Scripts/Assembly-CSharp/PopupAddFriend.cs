using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PopupAddFriend : ViewController
{
	public UIInput inputText;

	public UIScrollView scrollView;

	public SPScrollView spscv;

	public GameObject cellPrefab;

	public GameObject loading;

	public static PopupAddFriend Create()
	{
		GameObject original = Resources.Load("Popups/PopupAddFriend") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopupAddFriend component = gameObject.GetComponent<PopupAddFriend>();
		component.Init();
		return component;
	}

	public override void Init()
	{
		base.Init();
		loading.SetActive(false);
		spscv.popDel = UpdateInfoForCell;
		spscv.itemPrefab = cellPrefab;
		inputText.defaultText = ServiceLocator.Instance.LocalizationManager.GetWord("tid_add_friends_search");
	}

	public void UpdateInfoForCell(Transform item, int dataIndex)
	{
		if (dataIndex < GameData.Instance.GetDLFriendsData().GetAvailableFriends().Count)
		{
			DLFriend dLFriend = GameData.Instance.GetDLFriendsData().GetAvailableFriends()[dataIndex];
			item.GetComponent<FriendManageCell>().Init(dLFriend.ID, false, FriendCellType.ADD, this);
		}
	}

	public void UpdateTable()
	{
		CommandCallback();
	}

	public void OnSearchFriendSelected()
	{
		OnSubmitName();
	}

	public void CommandCallback()
	{
		loading.SetActive(false);
		ArrayList arrayList = new ArrayList();
		List<DLFriend> availableFriends = GameData.Instance.GetDLFriendsData().GetAvailableFriends();
		for (int i = 0; i < availableFriends.Count; i++)
		{
			arrayList.Add(availableFriends[i]);
		}
		spscv.InitTableView(arrayList);
		scrollView.ResetPosition();
	}

	public void OnSubmitName()
	{
		if (inputText.value == string.Empty)
		{
			inputText.value = null;
			inputText.RemoveFocus();
		}
		else
		{
			loading.SetActive(true);
			inputText.defaultText = inputText.value;
			inputText.RemoveFocus();
		}
	}
}
