using System.Collections.Generic;
using SocialPoint.Attributes;
using UnityEngine;

public class PosReward
{
	private const string RewardKey = "reward";

	private const string MinKey = "min";

	private const string MaxKey = "max";

	public List<ResourceData> rewards = new List<ResourceData>();

	public int From { get; private set; }

	public int To { get; private set; }

	public PosReward()
	{
	}

	public PosReward(AttrDic node)
	{
		From = node["min"].AsValue.ToInt();
		To = node["max"].AsValue.ToInt();
		AttrDic asDic = node["reward"].AsDic;
		if (asDic.Keys.Count > 0)
		{
			ResourceData resourceData = new ResourceData(asDic);
			if (resourceData != null)
			{
				rewards.Add(resourceData);
			}
		}
		else
		{
			Debug.LogError("Missing reward in multiplayer tournament");
		}
	}
}
