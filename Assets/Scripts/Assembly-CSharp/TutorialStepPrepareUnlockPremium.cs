using UnityEngine;

public class TutorialStepPrepareUnlockPremium : TutorialStep
{
	private string _maxEpisodeByUnlock = "episode_5";

	public TutorialStepPrepareUnlockPremium(TutorialStepData step)
		: base(step)
	{
		string parameters = step.Parameters;
		if (!parameters.Contains("-"))
		{
			string[] array = parameters.Split(',');
			_maxEpisodeByUnlock = array[0];
		}
	}

	public override void OnBegin()
	{
		CampaignPhaseData episodePremiumToUnlock = TutorialManager.Instance.GetEpisodePremiumToUnlock();
		string name = _stepData.NameElementToPoint + episodePremiumToUnlock.Order;
		GameObject gameObject = GameObject.Find(name);
		if (gameObject != null)
		{
			UICenterOnChild componentInParentRecursive = PrototypeHelper.GetComponentInParentRecursive<UICenterOnChild>(gameObject.transform);
			if (componentInParentRecursive != null)
			{
				componentInParentRecursive.CenterOnDragonLandMenu(gameObject.transform);
			}
			OnEnd();
		}
		else
		{
			TutorialManager.Instance.CancelTutorial();
		}
	}

	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		bool flag = typeTutorial == _stepData.TypeTutorial;
		bool flag2 = !TutorialManager.Instance.IsTutorialActive();
		CampaignPhaseData campaign = GameData.Instance.GetCampaign(UserState.Instance.GetMaxAvailableCampaignIdForMode(GAMEMODE.EPISODE));
		CampaignPhaseData campaign2 = GameData.Instance.GetCampaign(_maxEpisodeByUnlock);
		bool flag3 = campaign2 != null && campaign != null && campaign.Order <= campaign2.Order;
		return flag && flag2 && flag3;
	}

	public override bool CanSkipTutorial()
	{
		return CheckSkipTutorialUnlockPremium();
	}

	private bool CheckSkipTutorialUnlockPremium()
	{
		CampaignPhaseData campaign = GameData.Instance.GetCampaign(UserState.Instance.GetMaxAvailableCampaignIdForMode(GAMEMODE.EPISODE));
		CampaignPhaseData campaign2 = GameData.Instance.GetCampaign(_maxEpisodeByUnlock);
		return campaign != null && campaign2 != null && _stepData != null && _stepData.TypeTutorial == TutorialManager.Tutorials.UNLOCK_PREMIUM_EPISODE && _stepData.RootTutorial == _stepData.TutorialId && campaign2.Order < campaign.Order;
	}

	public override void OnEnd()
	{
		finish();
		TutorialManager.Instance.InitTutorial(_stepData.NextStepId, _callbackEndTutorialEvent);
	}
}
