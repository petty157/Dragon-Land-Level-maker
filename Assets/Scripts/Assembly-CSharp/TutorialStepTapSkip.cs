using System;
using UnityEngine;

public class TutorialStepTapSkip : TutorialStep
{
	private int _alternativeTutorialBuyDragonStep = -1;

	private int _tutorialWaitInStep = -1;

	private int _minLevelDragonCap = 5;

	public TutorialStepTapSkip(TutorialStepData step)
		: base(step)
	{
		string parameters = step.Parameters;
		if (!parameters.Contains("-"))
		{
			string[] array = parameters.Split(',');
			_levelToTriggered = array[0].ToInt();
			_minLevelDragonCap = array[0].ToInt();
			_typeTutorial = (TutorialManager.TypeTutorial)(int)Enum.Parse(typeof(TutorialManager.TypeTutorial), array[1]);
			if (array.Length > 2)
			{
				_alternativeTutorialBuyDragonStep = array[2].ToInt();
				_tutorialWaitInStep = array[2].ToInt();
			}
		}
	}

	public override void OnBegin()
	{
		if (TriggerByUnlockPremiumEpisode(_stepData.TypeTutorial) || TriggerByChangeEpisode(_stepData.TypeTutorial) || TriggerByEvolve(_stepData.TypeTutorial))
		{
			ServiceLocator.Instance.AllowSync(false);
		}
		if (_stepData.TypeTutorial == TutorialManager.Tutorials.DRAGON_BUY && !UnityEngine.Object.FindObjectOfType<GUIUnlockEPISODE>() && _stepData.TutorialId == _stepData.RootTutorial)
		{
			TutorialManager.Instance.InitTutorial(_alternativeTutorialBuyDragonStep, _callbackEndTutorialEvent);
			return;
		}
		_tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		_tutorialScreen.ReloadInfoScene(_stepData, false, SwitchInfoMentor(), _stepData.NameElementToPoint, _stepData.AppearMentor, 1f, true);
	}

	public override bool CanBeTrigged(TutorialManager.Tutorials typeTutorial)
	{
		bool flag = TriggerByBooster(typeTutorial) || TriggerByFirstSession(typeTutorial) || TriggerByDragonUpdate(typeTutorial) || TriggerByBuyDragon(typeTutorial) || TriggerByChangeDragonToEarth(typeTutorial) || TriggerByChangeDragonToFire(typeTutorial) || TriggerByChangeDragonToEarthSecond(typeTutorial) || TriggerByChangeDragonToFireSecond(typeTutorial) || TriggerByFastTrackInGame(typeTutorial) || TriggerByUnlockPremiumEpisode(typeTutorial) || TriggerByEvolve(typeTutorial);
		bool flag2 = typeTutorial == _stepData.TypeTutorial;
		bool flag3 = !TutorialManager.Instance.IsTutorialActive();
		return flag && flag2 && flag3;
	}

	private bool TriggerByEvolve(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.EVOLVE && UserState.Instance.CheckDragonFirstDragonCap(_minLevelDragonCap, SharedDataDragon.Instance.dragonToUpgrade);
	}

	private bool TriggerByRecommended(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.RECOMMENDED_LIFE;
	}

	private bool TriggerByBooster(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.BOOSTER_CHEST;
	}

	private bool TriggerByFirstSession(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.FIRST_SESSION;
	}

	private bool TriggerByDragonUpdate(TutorialManager.Tutorials typeTutorial)
	{
		if (!IsTutorialUpgrade(typeTutorial))
		{
			return false;
		}
		if (!IsCorrectLevelUpgrade())
		{
			return false;
		}
		if (!IsDragonRequirementLow())
		{
			return false;
		}
		return true;
	}

	private bool TriggerByFastTrackInGame(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.FAST_TRACK_INGAME;
	}

	private bool TriggerByUnlockPremiumEpisode(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.UNLOCK_PREMIUM_EPISODE;
	}

	private bool TriggerByChangeEpisode(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.CHANGE_EPISODE;
	}

	private bool IsTutorialUpgrade(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.DRAGON_UPGRADE;
	}

	private bool IsCorrectLevelUpgrade()
	{
		return _levelToTriggered == TutorialManager.Instance.NodeOpened && _levelToTriggered == UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, GameData.Instance.GetGlobalByKey("first_session_tutorial").Value);
	}

	private bool IsDragonRequirementLow()
	{
		return TutorialManager.Instance.NodeOpened > 0 && GameData.Instance.GetLevelById(TutorialManager.Instance.NodeOpened) != null && !PrototypeHelper.DoesDragonComplishRequirement(UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID), GameData.Instance.GetLevelById(TutorialManager.Instance.NodeOpened).DragonRequirements);
	}

	private bool TriggerByBuyDragon(TutorialManager.Tutorials typeTutorial)
	{
		if (typeTutorial != TutorialManager.Tutorials.DRAGON_BUY)
		{
			return false;
		}
		GUIUnlockEPISODE gUIUnlockEPISODE = UnityEngine.Object.FindObjectOfType<GUIUnlockEPISODE>();
		bool flag = (bool)gUIUnlockEPISODE && gUIUnlockEPISODE.GetCurrentCampaign().DragonUnlocked == 1;
		return _levelToTriggered == UserState.Instance.EpisodeMaxLevelReached || flag;
	}

	private bool TriggerByChangeDragonToEarth(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH && _levelToTriggered == UserState.Instance.EpisodeMaxLevelReached && GameController.instance != null;
	}

	private bool TriggerByChangeDragonToFire(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_FIRE && _levelToTriggered == UserState.Instance.EpisodeMaxLevelReached && GameController.instance != null;
	}

	private bool TriggerByChangeDragonToFireSecond(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_FIRE_SECOND && _levelToTriggered == UserState.Instance.EpisodeMaxLevelReached && GameController.instance != null;
	}

	private bool TriggerByChangeDragonToEarthSecond(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH_SECOND && _levelToTriggered == UserState.Instance.EpisodeMaxLevelReached && GameController.instance != null;
	}

	public override bool CanSkipTutorial()
	{
		return CheckSkipTutorialFirstSession() || CheckSkipTutorialEvolve();
	}

	private bool CheckSkipTutorialEvolve()
	{
		return _stepData.TypeTutorial == TutorialManager.Tutorials.EVOLVE && _stepData.RootTutorial == _stepData.TutorialId && UserState.Instance.SkipDragonEvolve(_minLevelDragonCap);
	}

	private bool CheckSkipTutorialFirstSession()
	{
		return _stepData.TypeTutorial == TutorialManager.Tutorials.FIRST_SESSION && _stepData.RootTutorial == _stepData.TutorialId && GameData.Instance.GetGlobalByKey("first_level_tutorial").Value.ToInt() < UserState.Instance.GetMaxLevelForCampaign(GAMEMODE.EPISODE, GameData.Instance.GetGlobalByKey("first_session_tutorial").Value);
	}

	public override void OnThrowEvent()
	{
		if ((_stepData.TypeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH || _stepData.TypeTutorial == TutorialManager.Tutorials.CHANGE_DRAGON_IN_GAME_EARTH_SECOND) && _tutorialWaitInStep == _stepData.TutorialId)
		{
			OnFinishStep();
		}
		else
		{
			OnEnd();
		}
	}

	private void OnFinishStep()
	{
		_tutorialScreen.RestorePreviousStateLayers();
		TutorialManager.Instance.DestroyTutorialScreen(false);
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController()._ignoreMovement = false;
		_tutorialScreen = null;
	}

	public override void OnLevelCompleteEvent()
	{
		OnEnd();
	}

	public override void OnEnd()
	{
		if (_stepData.TypeTutorial == TutorialManager.Tutorials.RECOMMENDED_LIFE)
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetCollisionController().InfiniteInmune(false);
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInputInAction = false;
			GameController.instance.JoystickControllerRef.ActivateCurrentJoystick();
		}
		if ((bool)_tutorialScreen)
		{
			_tutorialScreen.RestorePreviousStateLayers();
			TutorialManager.Instance.DestroyTutorialScreen();
			ProxyPadController.Instance.PadNavigation.UnlockPress();
			ProxyPadController.Instance.PadNavigation.UnlockMovement();
		}
		finish();
		TutorialManager.Instance.InitTutorial(_stepData.NextStepId, _callbackEndTutorialEvent);
	}

	protected string SwitchInfoMentor()
	{
		string text = ServiceLocator.Instance.LocalizationManager.GetWord(_stepData.TextInfo);
		string empty = string.Empty;
		switch (_stepData.TutorialId)
		{
		case 1:
		case 3:
		{
			empty = ServiceLocator.Instance.LocalizationManager.GetWord(GameData.Instance.GetDragonById(UserState.Instance.CurrentDragonID).Name);
			int dragonLevel = UserState.Instance.GetDragonLevel(UserState.Instance.CurrentDragonID);
			text = text.Replace("{0}", empty);
			text = text.Replace("{1}", dragonLevel.ToString());
			break;
		}
		case 22:
		{
			double num = 0.0;
			string text2 = PrototypeHelper.FormatTimeHourMinSec((float)num);
			string[] array = text2.Split(':');
			text = text.Replace("@", array[0].ToInt().ToString());
			break;
		}
		case 35:
		case 38:
		case 39:
		case 40:
		case 51:
		case 57:
			empty = ServiceLocator.Instance.LocalizationManager.GetWord(GameData.Instance.GetDragonById(UserState.Instance.CurrentDragonID).Name);
			text = text.Replace("{0}", empty);
			break;
		case 76:
		case 78:
		case 95:
		case 97:
			empty = ServiceLocator.Instance.LocalizationManager.GetWord(GameData.Instance.GetDragonById(0).Name);
			text = text.Replace("{0}", empty);
			break;
		case 14:
		case 81:
		case 90:
			empty = ServiceLocator.Instance.LocalizationManager.GetWord(GameData.Instance.GetDragonById(1).Name);
			text = text.Replace("{0}", empty);
			break;
		case 70:
		case 88:
			if (TutorialManager.Instance.skipTutorialChangeDragon)
			{
				text = text + "\n" + ServiceLocator.Instance.LocalizationManager.GetWord("tid_tutorial_wall");
				break;
			}
			text = text + "\n" + ServiceLocator.Instance.LocalizationManager.GetWord("tid_tutorial_climb_equip");
			empty = ServiceLocator.Instance.LocalizationManager.GetWord(GameData.Instance.GetDragonById(1).Name);
			text = text.Replace("{0}", empty);
			break;
		case 73:
			TutorialManager.Instance.CreateScreenBlocked();
			break;
		}
		return text;
	}
}
