using System.Collections.Generic;
using UnityEngine;

public class PopupProgressiveInviteController : ViewController
{
	private const string TidInvitePopupFacebookLevelRequirement = "tid_invite_popup_facebook_level_requirement";

	public UITexture happyDragonBodyUITexture;

	public UITexture happyDragonLeftHandUITexture;

	public UITexture happyDragonRightHandUITexture;

	public Transform[] rewardPlaceholders;

	public GameObject ProgressiveInviteContainer;

	public GameObject ProgressiveInviteItemPrefab;

	private List<ProgressiveInviteCardItemController> progressiveInviteItemControllers;

	public GameObject requirementFacebook;

	public GameObject requirementLevel;

	public static PopupProgressiveInviteController Create()
	{
		GameObject original = Resources.Load("Popups/PopupProgressiveInvite") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopupProgressiveInviteController component = gameObject.GetComponent<PopupProgressiveInviteController>();
		component.Init();
		return component;
	}

	public override void Init()
	{
		base.Init();
		GameData instance = GameData.Instance;
		ProgressiveInviteManager progressiveInviteManager = instance.ProgressiveInviteManager;
		int num = rewardPlaceholders.Length;
		int num2 = Mathf.Clamp(progressiveInviteManager.ClaimedFriends - 2, 0, progressiveInviteManager.Nodes.Count - num);
		int num3 = num2 + num - 1;
		ProgressiveInviteCardItemController previous = null;
		progressiveInviteItemControllers = new List<ProgressiveInviteCardItemController>();
		int i = num2;
		int num4 = 0;
		for (; i <= num3; i++)
		{
			GameObject gameObject = NGUITools.AddChild(ProgressiveInviteContainer, ProgressiveInviteItemPrefab);
			gameObject.transform.localPosition = rewardPlaceholders[num4].localPosition;
			ProgressiveInviteCardItemController component = gameObject.GetComponent<ProgressiveInviteCardItemController>();
			progressiveInviteItemControllers.Add(component);
			ProgressiveInviteCardItemController.BlueBackgroundConfig blueBackgroundConfig = new ProgressiveInviteCardItemController.BlueBackgroundConfig();
			blueBackgroundConfig.left = ProgressiveInviteCardItemController.BlueBackgroundConfig.PathStyle.Solid;
			blueBackgroundConfig.right = ProgressiveInviteCardItemController.BlueBackgroundConfig.PathStyle.None;
			if (i == num2)
			{
				blueBackgroundConfig.left = ((i != 0) ? ProgressiveInviteCardItemController.BlueBackgroundConfig.PathStyle.Faded : ProgressiveInviteCardItemController.BlueBackgroundConfig.PathStyle.None);
			}
			else if (i == num3)
			{
				blueBackgroundConfig.right = ((i != progressiveInviteManager.Nodes.Count - 1) ? ProgressiveInviteCardItemController.BlueBackgroundConfig.PathStyle.Faded : ProgressiveInviteCardItemController.BlueBackgroundConfig.PathStyle.None);
			}
			component.Init(progressiveInviteManager.Nodes[i], previous, blueBackgroundConfig);
			previous = component;
			gameObject.transform.localScale *= 1.5f;
			num4++;
		}
		int friendRequiredLevelToClaim = instance.ProgressiveInviteManager.FriendRequiredLevelToClaim;
		if (friendRequiredLevelToClaim > 0)
		{
			LevelData levelById = instance.LevelsEpisodes.GetLevelById(friendRequiredLevelToClaim);
			requirementLevel.GetComponentInChildren<UILabel>().SetKey("tid_invite_popup_facebook_level_requirement", false, levelById.lvlworld.ToString(), levelById.NodeId.ToString());
		}
		else
		{
			requirementFacebook.transform.position = (requirementFacebook.transform.position + requirementLevel.transform.position) * 0.5f;
			requirementLevel.SetRecursiveActive(false);
		}
	}

	public override void OnClose()
	{
		SharedDataDragon.Instance.OpenPopupAfterEvent(false);
		base.OnClose();
	}

	public void OnInvite()
	{
		if (ServiceLocator.Instance.HttpManager.FacebookIsConnected())
		{
			DoInvite();
		}
		else
		{
			NodemapScenesController.Instance.commonElementsObj.settings.connectToFacebook(DoInvite);
		}
	}

	public void DoInvite()
	{
		FacebookInviteHelper.Instance.Invite("ProgressiveInvite", OnInviteResult, base.transform.position);
	}

	private void OnInviteResult(bool success, int amount)
	{
		if (success)
		{
			OnClose();
		}
	}
}
