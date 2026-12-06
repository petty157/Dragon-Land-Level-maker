using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class PopUpDailyBonus : ViewController
{
	private const int FiveRewardsPopupWidth = 730;

	private const float FiveRewardsGridWidth = 190f;

	private const int SevenRewardsPopupWidth = 800;

	private const float SevenRewardsGridWidth = 160f;

	private const float kTimeToClose = 1f;

	private const int kNumberOfRewardsToChangeWidth = 5;

	public UISprite baseTexture;

	public UIGrid grid;

	public UISprite SpriteCurrentReward;

	public UILabel LabelCurrentReward;

	public UITexture TextureRewardType;

	public UILabel LabelCurrentDay;

	private List<GameObject> _rewardsGO = new List<GameObject>();

	private List<DailybonusData> _dailyBonusRewards;

	private DailybonusData _currentReward;

	public static PopUpDailyBonus Create()
	{
		GameObject original = Resources.Load("Popups/PopUpDailyBonus") as GameObject;
		GameObject gameObject = Object.Instantiate(original);
		PopUpDailyBonus component = gameObject.GetComponent<PopUpDailyBonus>();
		component.Init();
		return component;
	}

	public override void Init()
	{
		base.Init();
		UIController.Instance.RegisterBackButtonToSpecialUse(CollectReward);
		_dailyBonusRewards = ServiceLocator.Instance.HttpManager.DailyRewards;
		ShowCorrectPopupWidth();
		ShowListOfRewards();
		ShowCurrentReward();
	}

	private void ShowCorrectPopupWidth()
	{
		if (_dailyBonusRewards.Count <= 5)
		{
			baseTexture.width = 730;
			grid.cellWidth = 190f;
		}
		else
		{
			baseTexture.width = 800;
			grid.cellWidth = 160f;
		}
	}

	private void ShowListOfRewards()
	{
		for (int i = 0; i < _dailyBonusRewards.Count; i++)
		{
			GameObject gameObject = NGUITools.AddChild(grid.gameObject, Resources.Load("DailyBonusContainer") as GameObject);
			if (gameObject != null)
			{
				gameObject.transform.ChangeLayerAndChildrens(grid.gameObject.layer);
				DailyBonusContainer component = gameObject.GetComponent<DailyBonusContainer>();
				if (component != null)
				{
					component.Init(_dailyBonusRewards[i]);
				}
				_rewardsGO.Add(gameObject);
			}
			if (_dailyBonusRewards[i].IsCurrent)
			{
				_currentReward = _dailyBonusRewards[i];
			}
		}
		grid.Reposition();
	}

	private void ShowCurrentReward()
	{
		LabelCurrentReward.SetKey("tid_powerup_uses", false, PrototypeHelper.FormatValueWithPoints(_currentReward.Reward.Value));
		LabelCurrentDay.SetKey("tid_dailybonus_day_format1", true, _currentReward.Day.ToString());
		SpriteCurrentReward.spriteName = GameResourcesManager.GetIconResource(_currentReward.Reward);
		switch (_currentReward.Reward.TypeResource)
		{
		case GameResourcesManager.ResourceType.GOLD:
			TextureRewardType.mainTexture = Resources.Load("IAP/iap_gold_icon_3") as Texture;
			break;
		case GameResourcesManager.ResourceType.GEMS:
			TextureRewardType.mainTexture = Resources.Load("IAP/iap_gems_icon_3") as Texture;
			break;
		}
	}

	public void CollectReward()
	{
		UIController.Instance.ShowTopBlockScreen();
		EventTrackerHelper.DailyBonusPopupClose("DailyBonus", _currentReward.Day, _currentReward.Reward.Value, _currentReward.Reward.TypeResource.ToString());
		CommandHelper.ProcessingDailyRewardCommand(_currentReward.Uuid);
		UserState.Instance.AddResource(_currentReward.Reward, "DailyBonus", string.Empty, true, true);
		StartCoroutine(ShowCollectEffects());
	}

	private IEnumerator ShowCollectEffects()
	{
		MasterAudio.PlaySoundAndForget("UIUnlockBoss");
		DLPrefabHelper.InstantiatePanelFeedRewardExtended(LabelCurrentReward.gameObject, _currentReward.Reward);
		yield return new WaitForSeconds(1f);
		UIController.Instance.RegisterBackButtonToUIController();
		UIController.Instance.HideTopBlockScreen();
		OnClose();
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
