using System.Collections.Generic;
using UnityEngine;

public class PopUpGachaRewardList : ViewController
{
	public GameObject baseReward;

	public UIGrid tableBase;

	public UILabel subTitle;

	public static PopUpGachaRewardList Create()
	{
		GameObject original = Resources.Load("Popups/PopUpGachaRewardList") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopUpGachaRewardList component = gameObject.GetComponent<PopUpGachaRewardList>();
		component.Init();
		return component;
	}

	public void SetRewardType()
	{
		CreateRewards(GameData.Instance.GetGachaRewardList());
		subTitle.SetKey("tid_rewards_list_sub", false, GameData.Instance.GetGlobalGachaByKey("free_gacha_reward_number").AsString);
	}

	private void CreateRewards(List<GachaRewardListData> rewards)
	{
		foreach (GachaRewardListData reward in rewards)
		{
			GameObject gameObject = NGUITools.AddChild(tableBase.gameObject, baseReward);
			if (gameObject != null)
			{
				RewardListItem component = gameObject.GetComponent<RewardListItem>();
				if (component != null)
				{
					component.SetValues(reward.Icon, reward.Amount, reward.Resource);
					gameObject.SetActive(true);
				}
			}
		}
		tableBase.Reposition();
	}
}
