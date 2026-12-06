using UnityEngine;

public class MultiplayerFriendManageCell : MonoBehaviour
{
	private string id;

	public GameObject objBackground;

	public UIWidget background;

	public UILabel nameLabel;

	public GameObject addButton;

	public GameObject removeButton;

	private PopupAddFriend paf;

	public void Init(string aid, MultiplayerFriendCellType aType, bool show, PopupAddFriend apaf)
	{
		id = aid;
		paf = apaf;
		DLFriend availableFriend = GameData.Instance.GetDLFriendsData().GetAvailableFriend(aid);
		if (availableFriend != null)
		{
			nameLabel.SetText(availableFriend.Name);
		}
		addButton.SetActive(aType == MultiplayerFriendCellType.ADD);
		removeButton.SetActive(aType == MultiplayerFriendCellType.REMOVE);
		objBackground.SetActive(show);
		GetComponent<SPScrollItemView>().verifyVisibilityDel = VerifyVisibility;
	}

	public void Add()
	{
		DLFriend availableFriend = GameData.Instance.GetDLFriendsData().GetAvailableFriend(id);
		GameData.Instance.GetDLFriendsData().AddFriend(availableFriend.ID, availableFriend.Name, availableFriend.State, true, availableFriend.IsBot);
		paf.UpdateTable();
	}

	public bool VerifyVisibility()
	{
		return GetComponent<SPScrollItemView>().panel.IsVisible(background);
	}
}
