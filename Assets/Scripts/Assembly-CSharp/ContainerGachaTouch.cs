using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ContainerGachaTouch : MonoBehaviour
{
	public UILabel CongratzLabel;

	public Transform SpawnPosition;

	public Transform[] DummyPositions1Rewards;

	public Transform[] DummyPositions2Rewards;

	public Transform[] DummyPositions3Rewards;

	public GameObject ClaimButton;

	public GameObject ClaimButtonCenter;

	public GameObject ClaimAndDoubleButton;

	public UIFlare FlareWindow;

	public UISprite BlackCourtain;

	public GameObject VideoAdsLoadingObj;

	public PopUpEffectGacha PopupGachaBase;

	private Transform[] _rewardsTransform;

	private List<RewardCellContainer> rewardsList = new List<RewardCellContainer>();

	public bool RewardsAreGiven { get; set; }

	public void StartGivingRewards()
	{
		ServiceLocator.Instance.VideoAdMgr.RegisterOnAdFinished(DoubleGachaPrizes);
		HideAllClaimButtons();
		EnableCourtain(true);
		GetRewardsTransform();
		CongratzLabel.SetKey("tid_free_wishing_well", true);
	}

	private void GetRewardsTransform()
	{
		int rewardNum = 3;
		if (GameData.Instance != null)
		{
			GlobalData node = GameData.Instance.GetGlobalGachaByKey("free_gacha_reward_number");
			if (node != null && node.AsInt > 0)
			{
				rewardNum = node.AsInt;
			}
		}
		switch (rewardNum)
		{
		case 1:
			_rewardsTransform = DummyPositions1Rewards;
			break;
		case 2:
			_rewardsTransform = DummyPositions2Rewards;
			break;
		case 3:
		default:
			_rewardsTransform = DummyPositions3Rewards;
			break;
		}
		if (_rewardsTransform == null || _rewardsTransform.Length == 0)
		{
			_rewardsTransform = DummyPositions3Rewards ?? DummyPositions2Rewards ?? DummyPositions1Rewards;
		}
	}

	public void OnVideoAdPressed()
	{
		if (ServiceLocator.Instance.VideoAdMgr.IsRewardedVideoAvailable())
		{
			ShowVideoAd();
		}
		else
		{
			ShowPrepareVideoAd();
		}
	}

	public void OnClaimRewards()
	{
		PopupGachaBase.FinishGivingGifts();
	}

	private void DoubleGachaPrizes(bool result)
	{
		if (result)
		{
			EnableButtons(true);
			PopupGachaBase.DoubleGachaUserState();
			StartCoroutine(DoubleRewardTimed());
		}
		else
		{
			EnableButtons();
		}
	}

	private IEnumerator DoubleRewardTimed()
	{
		for (int i = 0; i < rewardsList.Count; i++)
		{
			yield return new WaitForSeconds(0.2f);
			rewardsList[i].DoubleReward();
		}
	}

	private void ShowVideoAd()
	{
		ServiceLocator.Instance.VideoAdMgr.ShowGachaDoubleRewardVideoResource("FGachaDouble");
		UnlockElement(true);
	}

	private void ShowPrepareVideoAd()
	{
		UnlockElement(false);
		ServiceLocator.Instance.VideoAdMgr.RequestRewardedVideo();
		ServiceLocator.Instance.VideoAdMgr.RegisterOnAdAvailable(ShowVideoAd);
	}

	public void updateColliders(bool enable, Transform t = null)
	{
		if (t == null)
		{
			t = base.transform;
		}
		BoxCollider component = t.gameObject.GetComponent<BoxCollider>();
		if (component != null)
		{
			component.enabled = enable;
		}
		for (int i = 0; i < t.childCount; i++)
		{
			updateColliders(enable, t.GetChild(i));
		}
	}

	private void UnlockElement(bool enabled)
	{
		updateColliders(enabled, ClaimAndDoubleButton.transform);
		VideoAdsLoadingObj.SetActive(!enabled);
	}

	public void HideAllClaimButtons()
	{
		UnlockElement(true);
		ClaimButton.SetActive(false);
		ClaimAndDoubleButton.SetActive(false);
		ClaimButtonCenter.SetActive(false);
	}

	private bool CanDoublePrizeEnabled()
	{
		return GameData.Instance.GetGlobalGachaByKey("can_double_prize", "false").AsBool;
	}

	public void EnableButtons(bool forceClaim = false)
	{
		UnlockElement(true);
		UIController.Instance.UnLockBackButton();
		if (!forceClaim && CanDoublePrizeEnabled() && ServiceLocator.Instance.VideoAdMgr.IsVideoGachaDoubleRewardAvaliable())
		{
			ClaimButton.SetActive(true);
			ClaimAndDoubleButton.SetActive(true);
			ClaimButtonCenter.SetActive(false);
		}
		else
		{
			ClaimButton.SetActive(false);
			ClaimAndDoubleButton.SetActive(false);
			ClaimButtonCenter.SetActive(true);
		}
	}

	public void SpawnResources(ResourceData rewardData, int i, float timeToMove)
	{
		if (_rewardsTransform == null || i < 0 || i >= _rewardsTransform.Length || _rewardsTransform[i] == null)
		{
			// Do not stall GiftEffects → FinishClaim if a reward slot is missing.
			if (PopupGachaBase != null)
			{
				PopupGachaBase.ContinueShowingRewards();
			}
			return;
		}
		GameObject cellPrefab = Resources.Load("RewardCellContainer") as GameObject;
		DL_GachaAuditLog.OnResourceLoad("RewardCellContainer", cellPrefab != null);
		if (cellPrefab == null)
		{
			if (PopupGachaBase != null)
			{
				PopupGachaBase.ContinueShowingRewards();
			}
			return;
		}
		GameObject gameObject = NGUITools.AddChild(_rewardsTransform[i].gameObject, cellPrefab);
		if (gameObject != null)
		{
			gameObject.transform.ChangeLayerAndChildrens(_rewardsTransform[i].gameObject.layer);
			RewardCellContainer component = gameObject.GetComponent<RewardCellContainer>();
			if (component != null)
			{
				rewardsList.Add(component);
				FlareWindow.Show(0.1f);
				component.Init(rewardData, timeToMove, Color.white, new Vector3(225f, 225f, 225f), "EFGatchaPrize", false, OnFinishMovingReward);
				return;
			}
		}
		if (PopupGachaBase != null)
		{
			PopupGachaBase.ContinueShowingRewards();
		}
	}

	public void OnFinishMovingReward()
	{
		if (this != null)
		{
			PopupGachaBase.ContinueShowingRewards();
		}
	}

	public void ClosePopup()
	{
		EnableCourtain(false);
		HideAllClaimButtons();
		ProxyPadController.Instance.PadNavigation.UnLoadPopUp();
		ServiceLocator.Instance.VideoAdMgr.UnRegisterOnAdFinished(DoubleGachaPrizes);
		ServiceLocator.Instance.VideoAdMgr.UnregisterOnAdAvailable(ShowVideoAd);
		DestroyRewards();
	}

	private void EnableCourtain(bool enabled)
	{
		TweenAlpha.Begin(BlackCourtain.gameObject, 0.25f, (!enabled) ? 0f : 0.5f);
	}

	private void DestroyRewards()
	{
		for (int i = 0; i < rewardsList.Count; i++)
		{
			if (rewardsList[i] != null)
			{
				Object.Destroy(rewardsList[i].gameObject);
			}
		}
		rewardsList.Clear();
	}
}
