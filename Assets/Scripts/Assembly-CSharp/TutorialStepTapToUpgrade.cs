using UnityEngine;

public class TutorialStepTapToUpgrade : TutorialStep
{
	private int _maxTaps;

	private int _currentTaps;

	public TutorialStepTapToUpgrade(TutorialStepData step)
		: base(step)
	{
	}

	public override void OnBegin()
	{
		_tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(_stepData.TextInfo);
		string word2 = ServiceLocator.Instance.LocalizationManager.GetWord(GameData.Instance.GetDragonById(UserState.Instance.CurrentDragonID).Name);
		word = word.Replace("{0}", word2);
		if (_stepData.TypeTutorial == TutorialManager.Tutorials.DRAGON_UPGRADE)
		{
			AddResources();
		}
		_tutorialScreen.ReloadInfoScene(_stepData, true, word, _stepData.NameElementToPoint, _stepData.AppearMentor, 1f, true);
	}

	private void AddResources()
	{
		DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID);
		int currentLevelExperience = dragonOwnedById.GetCurrentLevelExperience();
		int nextLevelExperience = dragonOwnedById.GetNextLevelExperience();
		int num = dragonOwnedById.GetNextLevelExperience() / 2;
		_maxTaps = Mathf.CeilToInt((float)(nextLevelExperience - currentLevelExperience) / (float)num);
		UserState.Instance.AddCoins(_maxTaps * num, false, false, "Tutorial", "Dragon_Upgrade");
	}

	private void UpdateDragonUpgradeStep()
	{
		_currentTaps++;
		if (_currentTaps == _maxTaps)
		{
			OnEnd();
		}
		else
		{
			_tutorialScreen.FlipArrow();
		}
	}

	public override void OnThrowEvent()
	{
		if (_stepData.TypeTutorial == TutorialManager.Tutorials.DRAGON_UPGRADE)
		{
			UpdateDragonUpgradeStep();
		}
		else
		{
			OnEnd();
		}
	}

	public override void OnEnd()
	{
		_tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen();
		finish();
		TutorialManager.Instance.InitTutorial(_stepData.NextStepId, _callbackEndTutorialEvent);
	}
}
