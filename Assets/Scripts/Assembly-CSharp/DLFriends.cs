using System.Collections.Generic;
using UnityEngine;

public class DLFriends
{
	private Dictionary<string, DLFriend> friendsDic = new Dictionary<string, DLFriend>();

	private Dictionary<string, DLFriend> availableFakeDic = new Dictionary<string, DLFriend>();

	public void InitFake()
	{
		friendsDic.Clear();
		FakeFriends();
		for (int i = 100; i < 150; i++)
		{
			FRIEND_STATE astate = ((Random.Range(0, 3) != 0) ? FRIEND_STATE.DISCONNECTED : FRIEND_STATE.CONNECTED);
			availableFakeDic.Add(i.ToString(), new DLFriend(i.ToString(), NamesPool.GetRandomName(), astate, true));
		}
	}

	public void FakeFriends()
	{
		for (int i = 0; i < 10; i++)
		{
			FRIEND_STATE astate = ((i >= 5) ? FRIEND_STATE.DISCONNECTED : FRIEND_STATE.CONNECTED);
			friendsDic.Add(i.ToString(), new DLFriend(i.ToString(), NamesPool.GetRandomName(), astate, true));
		}
	}

	public DLFriend GetFriend(string id)
	{
		if (friendsDic.ContainsKey(id))
		{
			return friendsDic[id];
		}
		return null;
	}

	public string GetFriendByName(string name)
	{
		foreach (KeyValuePair<string, DLFriend> item in friendsDic)
		{
			if (NameIsEqual(name, item.Value.Name))
			{
				return item.Value.ID;
			}
		}
		return null;
	}

	private bool NameIsEqual(string name, string fullName)
	{
		char[] array = name.ToCharArray();
		char[] array2 = fullName.ToCharArray();
		if (array2.Length < array.Length)
		{
			return false;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != array2[i])
			{
				if (i == array2.Length)
				{
					return true;
				}
				if (array2[i] == ' ' && array2[i + 1] == '(')
				{
					return true;
				}
				return false;
			}
		}
		return true;
	}

	public DLFriend GetAvailableFriendByName(string name)
	{
		foreach (KeyValuePair<string, DLFriend> item in availableFakeDic)
		{
			if (item.Value.Name.Equals(name))
			{
				return item.Value;
			}
		}
		return null;
	}

	public void CleanFriends()
	{
		friendsDic.Clear();
	}

	public void CleanAvailableFriends()
	{
		availableFakeDic.Clear();
	}

	public void AddAvailableFriend(string id, string name)
	{
		DLFriend value = new DLFriend(id, name, FRIEND_STATE.CONNECTED);
		availableFakeDic.Add(id, value);
	}

	public DLFriend GetAvailableFriend(string id)
	{
		if (availableFakeDic.ContainsKey(id))
		{
			return availableFakeDic[id];
		}
		return null;
	}

	public List<DLFriend> GetFriends()
	{
		List<DLFriend> list = new List<DLFriend>(friendsDic.Values);
		list.Sort(SortByState);
		return list;
	}

	public List<DLFriend> GetAvailableFriends()
	{
		return new List<DLFriend>(availableFakeDic.Values);
	}

	public void AddFriend(string aid, string aName, FRIEND_STATE aState, bool sendCommand = false, bool isBot = false)
	{
		DLFriend dLFriend = new DLFriend(aid, aName, aState, isBot);
		if (isBot || !sendCommand)
		{
			friendsDic.Add(dLFriend.ID, dLFriend);
		}
		if (sendCommand && !isBot)
		{
			List<long> list = new List<long>();
			list.Add(long.Parse(aid));
			CommandHelper.SendFriendRequestCommand(list, HttpConnectionManager.Instance.UserId);
		}
		if (availableFakeDic.ContainsKey(aid))
		{
			availableFakeDic.Remove(aid);
		}
	}

	public void RemoveFriend(string aid)
	{
		if (friendsDic.ContainsKey(aid))
		{
			if (!friendsDic[aid].IsBot)
			{
				CommandHelper.SendRemoveFriendCommand(aid);
			}
			friendsDic.Remove(aid);
		}
	}

	private static int SortByState(DLFriend o1, DLFriend o2)
	{
		if (o1.State > o2.State)
		{
			return 1;
		}
		if (o1.State < o2.State)
		{
			return -1;
		}
		return 0;
	}
}
