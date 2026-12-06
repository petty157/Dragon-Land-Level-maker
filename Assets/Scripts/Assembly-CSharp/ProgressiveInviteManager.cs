using System.Collections.Generic;
using SocialPoint.Attributes;

public class ProgressiveInviteManager
{
	public class Node
	{
		public int requiredAmount = 1;

		public ResourceData reward;

		public bool claimed;

		public Node previous;

		public Node next;

		public bool isDragon
		{
			get
			{
				return reward.TypeResource == GameResourcesManager.ResourceType.DRAGON;
			}
		}

		public bool isSkin
		{
			get
			{
				return reward.TypeResource == GameResourcesManager.ResourceType.SKIN;
			}
		}

		public bool isSingleReward
		{
			get
			{
				return isDragon || isSkin || reward.Value == 1;
			}
		}
	}

	private List<Node> _nodes;

	public readonly int FriendRequiredLevelToClaim = -1;

	public readonly float RewardAlternativePercentageValue = 1f;

	private int claimedFriendsThisSession;

	private readonly int _claimedFriendsFromLogin;

	public bool PendingToClaimCardNodes;

	public List<Node> Nodes
	{
		get
		{
			return _nodes;
		}
	}

	public Node CurrentNode
	{
		get
		{
			return _nodes[ClaimedFriends];
		}
	}

	public int ClaimedFriends
	{
		get
		{
			return claimedFriendsThisSession + _claimedFriendsFromLogin;
		}
	}

	public ProgressiveInviteManager(AttrDic data, int claimedFriendsFromLogin)
	{
		_claimedFriendsFromLogin = claimedFriendsFromLogin;
		AttrList asList = data["rewards"].AsList;
		AttrList asList2 = data["parameters"].AsList;
		_nodes = new List<Node>();
		Node node = null;
		IEnumerator<Attr> enumerator = asList.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrDic asDic = enumerator.Current.AsDic;
			Node node2 = new Node
			{
				requiredAmount = asDic["required_amount"].AsValue.ToInt(),
				reward = new ResourceData(asDic["reward"].AsDic),
				claimed = (_nodes.Count < ClaimedFriends)
			};
			if (node != null)
			{
				node.next = node2;
				node2.previous = node;
			}
			_nodes.Add(node2);
			node = node2;
		}
		enumerator.Dispose();
		enumerator = asList2.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AttrDic asDic2 = enumerator.Current.AsDic;
			string text = asDic2["key"].ToString();
			AttrValue asValue = asDic2["value"].AsValue;
			if (text == "min_level_completed_required")
			{
				FriendRequiredLevelToClaim = asValue.ToInt();
			}
			else if (text == "reward_alternative_percentage_value")
			{
				RewardAlternativePercentageValue = asValue.ToFloat();
			}
		}
		enumerator.Dispose();
	}

	public void OnUserStateLoaded(UserState ustate)
	{
		UpdateNodeRewards();
	}

	private void UpdateNodeRewards()
	{
		GameData instance = GameData.Instance;
		UserState instance2 = UserState.Instance;
		for (int i = 0; i < _nodes.Count; i++)
		{
			Node node = _nodes[i];
			if (node.isDragon || node.isSkin)
			{
				int type = node.reward.Type;
				SkinsDragon dragonSkinsByUniqueSkinId = instance.GetDragonSkinsByUniqueSkinId(type);
				DragonData dragonById = instance.GetDragonById(dragonSkinsByUniqueSkinId.DragonID);
				CostDragon costDragon = null;
				if (node.isDragon && instance2.OwnsDragon(dragonById))
				{
					costDragon = dragonById.Cost;
				}
				else if (node.isSkin && instance2.HasSkinOwned(dragonById, dragonSkinsByUniqueSkinId.SkinID))
				{
					costDragon = dragonSkinsByUniqueSkinId.Cost;
				}
				if (costDragon != null)
				{
					GameResourcesManager.ResourceType typeResource = ((costDragon.CostType == CostDragon.UseToBuy.GEMS) ? GameResourcesManager.ResourceType.GEMS : GameResourcesManager.ResourceType.GOLD);
					int quantity = (int)((float)costDragon.Quantity * RewardAlternativePercentageValue);
					node.reward = new ResourceData(typeResource, quantity);
				}
			}
		}
	}

	public bool Enabled()
	{
		return GameData.Instance.GetViralityGlobalByKey("progressive_invite_enabled", "true").AsBool;
	}

	public void ClaimFriend()
	{
		Node node = _nodes[ClaimedFriends];
		ResourceData reward = node.reward;
		UserState.Instance.AddResource(reward, "ProgressiveInvite", string.Empty);
		bool flag = reward.TypeResource == GameResourcesManager.ResourceType.SKIN || reward.TypeResource == GameResourcesManager.ResourceType.DRAGON;
		EventTrackerHelper.ProgressiveFriendClaimed(ClaimedFriends, reward.TypeResource, (!flag) ? reward.Value : reward.Type);
		node.claimed = true;
		claimedFriendsThisSession++;
	}
}
