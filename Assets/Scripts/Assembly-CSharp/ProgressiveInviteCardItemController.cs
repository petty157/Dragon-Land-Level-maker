using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class ProgressiveInviteCardItemController : MonoBehaviour
{
	public class BlueBackgroundConfig
	{
		public enum PathStyle
		{
			None = 0,
			Solid = 1,
			Faded = 2
		}

		public PathStyle left;

		public PathStyle right;
	}

	private class ClaimAnimationObjects
	{
		public List<GameObject> toShow;

		public List<GameObject> toHide;

		public ClaimAnimationObjects()
		{
			toShow = new List<GameObject>();
			toHide = new List<GameObject>();
		}

		public void Clear()
		{
			toShow.Clear();
			toHide.Clear();
		}
	}

	public UISprite resourceSprite;

	public GameObject amountContainer;

	public ContainerDragonBookSkin dragonSkinController;

	public UISprite skinMask;

	public UISprite claimedNodeBg;

	public UISprite claimedNodePathRigth;

	public UISprite claimedNodePathLeft;

	public UISprite claimedNodePathDown;

	public UISprite claimedTick;

	public UISprite blueNodePathRight;

	public UISprite blueNodePathRighGradient;

	public UISprite blueNodePathLeft;

	public UISprite blueNodePathLeftGradient;

	public UISprite blueNodeBg;

	public TweenScale rewardTweenScale;

	private ProgressiveInviteManager.Node _node;

	private ProgressiveInviteCardItemController _previous;

	private ClaimAnimationObjects _claimAnimationObjects;

	private bool isDragon
	{
		get
		{
			return _node.isDragon;
		}
	}

	private bool isSkin
	{
		get
		{
			return _node.isSkin;
		}
	}

	private bool isSingleReward
	{
		get
		{
			return _node.isSingleReward;
		}
	}

	public bool isClaimed
	{
		get
		{
			return _node.claimed;
		}
	}

	public void Init(ProgressiveInviteManager.Node node, ProgressiveInviteCardItemController previous, BlueBackgroundConfig blueStyle = null)
	{
		_previous = previous;
		_node = node;
		UISprite uISprite = ((!isClaimed) ? null : getPathSprite());
		resourceSprite.gameObject.SetActive(!isClaimed && !isDragon && !isSkin);
		amountContainer.gameObject.SetActive(!isClaimed && !isSingleReward);
		skinMask.gameObject.SetActive(isSkin);
		dragonSkinController.gameObject.SetActive(!isClaimed && (isDragon || isSkin));
		skinMask.gameObject.SetActive(!isClaimed && isSkin);
		claimedNodeBg.gameObject.SetActive(isClaimed);
		claimedNodePathRigth.gameObject.SetActive(isClaimed && uISprite == claimedNodePathRigth);
		claimedNodePathLeft.gameObject.SetActive(isClaimed && uISprite == claimedNodePathLeft);
		claimedNodePathDown.gameObject.SetActive(isClaimed && uISprite == claimedNodePathDown);
		claimedTick.gameObject.SetActive(isClaimed);
		blueNodeBg.gameObject.SetActive(blueStyle != null);
		blueNodePathRight.gameObject.SetActive(blueStyle != null && blueStyle.right == BlueBackgroundConfig.PathStyle.Solid);
		blueNodePathLeft.gameObject.SetActive(blueStyle != null && blueStyle.left == BlueBackgroundConfig.PathStyle.Solid);
		blueNodePathRighGradient.gameObject.SetActive(blueStyle != null && blueStyle.right == BlueBackgroundConfig.PathStyle.Faded);
		blueNodePathLeftGradient.gameObject.SetActive(blueStyle != null && blueStyle.left == BlueBackgroundConfig.PathStyle.Faded);
		UpdateReward();
		if (!isClaimed && (_previous == null || _previous.isClaimed))
		{
			EnableScaleRewardAnimation();
		}
	}

	private void UpdateReward()
	{
		if (isDragon || isSkin)
		{
			SkinsDragon dragonSkinsByUniqueSkinId = GameData.Instance.GetDragonSkinsByUniqueSkinId(_node.reward.Type);
			dragonSkinController.SetSkinDragon(dragonSkinsByUniqueSkinId);
		}
		else
		{
			resourceSprite.spriteName = GameResourcesManager.GetIconResource(_node.reward);
			amountContainer.GetComponentInChildren<UILabel>().SetText(_node.reward.Value.ToString());
		}
	}

	private UISprite getPathSprite()
	{
		if (_previous == null)
		{
			return null;
		}
		Vector3 vector = _previous.transform.position - base.transform.position;
		if (Mathf.Abs(vector.x) > Mathf.Abs(vector.y))
		{
			if (vector.x > 0f)
			{
				return claimedNodePathRigth;
			}
			return claimedNodePathLeft;
		}
		return claimedNodePathDown;
	}

	public IEnumerator PlayClaimAnimation(EventDelegate.Callback callback)
	{
		if (_claimAnimationObjects == null)
		{
			_claimAnimationObjects = new ClaimAnimationObjects();
		}
		if (isDragon || isSkin)
		{
			_claimAnimationObjects.toHide.Add(dragonSkinController.gameObject);
			if (isSkin)
			{
				_claimAnimationObjects.toHide.Add(skinMask.gameObject);
			}
		}
		else
		{
			_claimAnimationObjects.toHide.Add(resourceSprite.gameObject);
			_claimAnimationObjects.toHide.Add(amountContainer);
		}
		_claimAnimationObjects.toShow.Add(claimedNodeBg.gameObject);
		UISprite pathSprite = getPathSprite();
		if ((bool)pathSprite)
		{
			_claimAnimationObjects.toShow.Add(pathSprite.gameObject);
		}
		_claimAnimationObjects.toShow.Add(claimedTick.gameObject);
		for (int i = 0; i < _claimAnimationObjects.toShow.Count; i++)
		{
			_claimAnimationObjects.toShow[i].SetActive(true);
			TweenAlpha tween = TweenAlpha.Begin(_claimAnimationObjects.toShow[i], 0.5f, 1f);
			tween.from = 0f;
		}
		for (int j = 0; j < _claimAnimationObjects.toHide.Count; j++)
		{
			TweenAlpha tween2 = TweenAlpha.Begin(_claimAnimationObjects.toHide[j], 0.25f, 0f);
			tween2.from = 1f;
		}
		TweenScale tween3 = TweenScale.Begin(claimedTick.gameObject, 0.5f, claimedTick.transform.localScale);
		tween3.method = UITweener.Method.EaseIn;
		tween3.from = claimedTick.transform.localScale * 1.3f;
		yield return new WaitForSeconds(0.5f);
		MasterAudio.PlaySoundAndForget("UIUnlockBoss");
		DLPrefabHelper.InstantiatePanelFeedRewardExtended(base.gameObject, _node.reward);
		if (callback != null)
		{
			callback();
		}
		_claimAnimationObjects.Clear();
	}

	public void EnableScaleRewardAnimation()
	{
		rewardTweenScale.enabled = true;
	}
}
