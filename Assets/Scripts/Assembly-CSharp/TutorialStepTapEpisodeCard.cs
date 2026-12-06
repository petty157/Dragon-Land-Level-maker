using System;
using UnityEngine;

public class TutorialStepTapEpisodeCard : TutorialStep
{
	private bool _canPressButton;

	public TutorialStepTapEpisodeCard(TutorialStepData step)
		: base(step)
	{
		string parameters = step.Parameters;
		if (!parameters.Contains("-"))
		{
			string[] array = parameters.Split(',');
			_levelToTriggered = array[0].ToInt();
			_typeTutorial = (TutorialManager.TypeTutorial)(int)Enum.Parse(typeof(TutorialManager.TypeTutorial), array[1]);
		}
	}

	public override void OnBegin()
	{
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(_stepData.TextInfo);
		_tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		_tutorialScreen.ReloadInfoScene(_stepData, true, word, _stepData.NameElementToPoint, _stepData.AppearMentor, 1f, true);
		_tutorialScreen.ChangesInContainer(_stepData, false);
		_canPressButton = true;
		if (_stepData.TypeTutorial == TutorialManager.Tutorials.FIRST_SESSION)
		{
			_tutorialScreen.HideMentor();
			_tutorialScreen.ForcePositionTextInWidget();
			_tutorialScreen.ChangeDepthArrow(400);
		}
	}

	public override bool CanPressButton()
	{
		return _canPressButton;
	}

	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		return false;
	}

	public override bool CanSkipTutorial()
	{
		return false;
	}

	public override void OnThrowEvent()
	{
		OnEnd();
	}

	public override void OnEnd()
	{
		if (_stepData.TypeTutorial != TutorialManager.Tutorials.FIRST_SESSION)
		{
			_tutorialScreen.RestorePreviousStateLayers();
			TutorialManager.Instance.DestroyTutorialScreen();
			_tutorialScreen.ChangesInContainer(_stepData, true);
		}
		else
		{
			GameData.Instance.GameMode = GAMEMODE.EPISODE;
			GameData.Instance.SelectLevelContainerForCurrentGameMode(GameData.Instance.GetGlobalByKey("first_session_tutorial").Value);
#if UNITY_ANDROID || UNITY_IOS
			Handheld.PlayFullScreenMovie("DLTutorial_android.mp4", Color.black, FullScreenMovieControlMode.CancelOnInput);
#endif
			TutorialManager.Instance.HideMentor();
		}
		finish();
		TutorialManager.Instance.InitTutorial(_stepData.NextStepId, _callbackEndTutorialEvent);
	}
}
