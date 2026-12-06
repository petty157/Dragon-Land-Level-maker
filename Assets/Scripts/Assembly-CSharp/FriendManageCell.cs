using UnityEngine;

public class FriendManageCell : MonoBehaviour
{
	private string id;

	public UIWidget background;

	public UILabel nameLabel;

	public GameObject facebookObj;

	public GameObject addButton;

	public GameObject removeButton;

	private PopupAddFriend paf;

	public void Init(string aid, bool inFacebook, FriendCellType aType, PopupAddFriend apaf)
	{
		id = aid;
		paf = apaf;
		DLFriend dLFriend = GameData.Instance.GetDLFriendsData().GetFriend(aid);
		if (dLFriend == null)
		{
			dLFriend = GameData.Instance.GetDLFriendsData().GetAvailableFriend(aid);
		}
		if (dLFriend != null)
		{
			nameLabel.SetText(dLFriend.Name);
		}
		addButton.SetActive(aType == FriendCellType.ADD);
		removeButton.SetActive(aType == FriendCellType.REMOVE);
		facebookObj.SetActive(inFacebook && aType != FriendCellType.FACEBOOK);
		GetComponent<SPScrollItemView>().verifyVisibilityDel = VerifyVisibility;
	}

	public void Init(UserState.SocialFriend ff)
	{
		paf = null;
		nameLabel.SetText(ff.name);
		addButton.SetActive(false);
		removeButton.SetActive(false);
		facebookObj.SetActive(false);
		GetComponent<SPScrollItemView>().verifyVisibilityDel = VerifyVisibility;
	}

	public void Add()
	{
		DLFriend availableFriend = GameData.Instance.GetDLFriendsData().GetAvailableFriend(id);
		GameData.Instance.GetDLFriendsData().AddFriend(availableFriend.ID, availableFriend.Name, availableFriend.State, true, availableFriend.IsBot);
		paf.UpdateTable();
	}

	public void Remove()
	{
		GameData.Instance.GetDLFriendsData().RemoveFriend(id);
	}

	public bool VerifyVisibility()
	{
		return GetComponent<SPScrollItemView>().panel.IsVisible(background);
	}
}
