using System.Collections.Generic;
using UnityEngine;

public class PopUpWelComeBackPack : ViewController
{
	public UIGrid grid;

	private List<ResourceData> _rewards;

	private List<GameObject> _rewardsGO = new List<GameObject>();

	public static PopUpWelComeBackPack Create()
	{
		GameObject original = Resources.Load("Popups/PopUpWelComeBackPack") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopUpWelComeBackPack component = gameObject.GetComponent<PopUpWelComeBackPack>();
		component.Init();
		return component;
	}

	public override void Init()
	{
		base.Init();
		ShowRewards();
	}

	private void ShowRewards()
	{
		_rewards = ServiceLocator.Instance.HttpManager.SPLogin.GenericData.WelcomeBackRewards;
		for (int i = 0; i < _rewards.Count; i++)
		{
			if (_rewards[i] == null)
			{
				continue;
			}
			GameObject gameObject = NGUITools.AddChild(grid.gameObject, Resources.Load("RewardCellContainer") as GameObject);
			if (gameObject != null)
			{
				gameObject.transform.ChangeLayerAndChildrens(grid.gameObject.layer);
				RewardCellContainer component = gameObject.GetComponent<RewardCellContainer>();
				if (component != null)
				{
					component.Init(_rewards[i], 0f, Color.black, new Vector3(225f, 225f, 225f), string.Empty, true);
				}
				_rewardsGO.Add(gameObject);
			}
		}
		grid.Reposition();
	}

	private void CollectRewards()
	{
		for (int i = 0; i < _rewards.Count; i++)
		{
			if (_rewards[i] != null)
			{
				UserState.Instance.AddResource(_rewards[i], "Welcome_back", string.Empty, false);
			}
		}
		EventTrackerHelper.WelcomeBack(_rewards, ServiceLocator.Instance.HttpManager.SPLogin.GenericData.LastConnection);
		UserState.Instance.SaveState(true);
	}

	public override void OnClose()
	{
		CollectRewards();
		ServiceLocator.Instance.HttpManager.WelcomeBackPackNeeded = false;
		base.OnClose();
	}

	private void OnDestroy()
	{
		for (int i = 0; i < _rewardsGO.Count; i++)
		{
			if (_rewardsGO[i] != null)
			{
				Object.Destroy(_rewardsGO[i]);
			}
		}
		_rewardsGO.Clear();
	}
}
