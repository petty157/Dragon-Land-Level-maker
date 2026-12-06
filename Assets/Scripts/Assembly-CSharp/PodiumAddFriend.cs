using System.Collections.Generic;
using UnityEngine;

public class PodiumAddFriend : MonoBehaviour
{
	private Color yellowColor = new Color(1f, 0.99607843f, 3f / 85f);

	public UILabel playerLabel;

	public UILabel levelLabel;

	public UISprite buttonAddFriend;

	public UISprite spriteFriend;

	public long playerID;

	public int levelPlayer;

	public string playerName;

	public UIButton buttonAdd;

	private bool askedFriend;

	private bool CheckIfUserIsAFriend()
	{
		DLFriend friend = GameData.Instance.GetDLFriendsData().GetFriend(playerID.ToString());
		return friend != null;
	}

	public void Init()
	{
		playerLabel.SetText(playerName);
		levelLabel.SetText(levelPlayer.ToString());
		if (CheckIfUserIsAFriend() || askedFriend)
		{
			spriteFriend.gameObject.SetActive(true);
			buttonAddFriend.gameObject.SetActive(false);
			buttonAdd.gameObject.SetActive(false);
		}
		else
		{
			spriteFriend.gameObject.SetActive(false);
			buttonAddFriend.gameObject.SetActive(true);
			buttonAdd.gameObject.SetActive(true);
		}
	}

	public void SetInfoAndColor(int id, bool user)
	{
		playerLabel.color = ((!user) ? Color.white : yellowColor);
		playerLabel.SetText(NetworkGameInfo.Instance.NameByID[id]);
	}

	public void OnButtonClick()
	{
		buttonAdd.gameObject.SetActive(false);
		if (playerID > 0)
		{
			List<long> list = new List<long>();
			list.Add(playerID);
			CommandHelper.SendFriendRequestCommand(list, HttpConnectionManager.Instance.UserId);
		}
		askedFriend = true;
		spriteFriend.gameObject.SetActive(true);
		buttonAddFriend.gameObject.SetActive(false);
	}
}
