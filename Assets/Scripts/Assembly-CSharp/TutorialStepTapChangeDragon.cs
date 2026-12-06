using System;
using UnityEngine;

public class TutorialStepTapChangeDragon : TutorialStep
{
	private int _alternativeTutorialBuyDragonStep = -1;

	private int _skipTutorialDragon = -1;

	private bool _skiTutorial;

	public TutorialStepTapChangeDragon(TutorialStepData step)
		: base(step)
	{
		string parameters = step.Parameters;
		ServiceLocator.Instance.AllowSync(false);
		if (!parameters.Contains("-"))
		{
			string[] array = parameters.Split(',');
			_levelToTriggered = array[0].ToInt();
			_typeTutorial = (TutorialManager.TypeTutorial)(int)Enum.Parse(typeof(TutorialManager.TypeTutorial), array[1]);
			if (array.Length > 2)
			{
				_alternativeTutorialBuyDragonStep = array[2].ToInt();
			}
			if (array.Length > 3)
			{
				_skipTutorialDragon = array[3].ToInt();
				_skiTutorial = true;
			}
		}
	}

	public override void OnBegin()
	{
		if (TutorialManager.Instance.skipTutorialChangeDragon && (_stepData.TypeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH || _stepData.TypeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH_SECOND))
		{
			if (_callbackEndTutorialEvent != null)
			{
				_callbackEndTutorialEvent();
				_callbackEndTutorialEvent = null;
			}
			TutorialManager.Instance.skipTutorialChangeDragon = false;
			TutorialManager.Instance.CreateScreenBlocked();
		}
		else
		{
			_tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
			string word = ServiceLocator.Instance.LocalizationManager.GetWord(_stepData.TextInfo);
			_tutorialScreen.transform.position += Vector3.right * TutorialManager.Instance.GetOffsetFromUI();
			_tutorialScreen.ReloadInfoScene(_stepData, true, word, _stepData.NameElementToPoint, _stepData.AppearMentor, 1f, true);
		}
	}

	public override bool CanSkipTutorial()
	{
		return false;
	}

	private void OnFinishStep()
	{
		if (!(_tutorialScreen == null))
		{
			_tutorialScreen.RestorePreviousStateLayers();
			TutorialManager.Instance.DestroyTutorialScreen(false);
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
			_tutorialScreen = null;
		}
	}

	public override void OnThrowEvent()
	{
		int idDragon = 0;
		idDragon = ((!OverrideDragonHelper.NeedOverrideDragon(UserState.Instance.CurrentLevel, ref idDragon)) ? UserState.Instance.CurrentDragonID : idDragon);
		if ((_stepData.TypeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH || _stepData.TypeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH_SECOND) && _alternativeTutorialBuyDragonStep == UserState.Instance.EpisodeMaxLevelReached && idDragon == 1)
		{
			OnFinishStep();
			return;
		}
		_skiTutorial = false;
		OnEnd();
	}

	public override void OnLevelCompleteEvent()
	{
		OnEnd();
	}

	public override void OnEnd()
	{
		if (_tutorialScreen != null)
		{
			_tutorialScreen.RestorePreviousStateLayers();
			TutorialManager.Instance.DestroyTutorialScreen();
		}
		finish();
		int stepID = ((!_skiTutorial) ? _stepData.NextStepId : _skipTutorialDragon);
		TutorialManager.Instance.InitTutorial(stepID, _callbackEndTutorialEvent);
	}
}
