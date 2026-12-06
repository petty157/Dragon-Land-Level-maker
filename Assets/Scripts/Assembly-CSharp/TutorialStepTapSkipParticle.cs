public class TutorialStepTapSkipParticle : TutorialStepTapSkip
{
	public TutorialStepTapSkipParticle(TutorialStepData step)
		: base(step)
	{
	}

	public override void OnBegin()
	{
		_tutorialScreen = TutorialManager.Instance.GetTutorialScreen();
		_tutorialScreen.ReloadInfoScene(_stepData, false, SwitchInfoMentor(), _stepData.NameElementToPoint, _stepData.AppearMentor, 1f, true);
		GenerateParticle();
	}

	protected virtual ResourceData[] GetResources()
	{
		return null;
	}

	public void GenerateParticle()
	{
		ResourceData[] resources = GetResources();
		if (resources == null)
		{
			return;
		}
		for (int i = 0; i < resources.Length; i++)
		{
			if (resources[i].TypeResource == GameResourcesManager.ResourceType.GEMS)
			{
				UserState.Instance.AddGems(resources[i].Value, false, false, "Tutorial", string.Empty);
			}
			else if (resources[i].TypeResource == GameResourcesManager.ResourceType.GOLD)
			{
				UserState.Instance.AddCoins(resources[i].Value, false, false, "Tutorial", string.Empty);
			}
		}
		_tutorialScreen.ShowParticlesResources(resources);
	}

	private bool TriggerByEvolve(TutorialManager.Tutorials typeTutorial)
	{
		return typeTutorial == TutorialManager.Tutorials.EVOLVE;
	}

	private bool CanSkipTutorialEvolve()
	{
		return true;
	}

	public override bool CanSkipTutorial()
	{
		return CanSkipTutorialEvolve();
	}

	public override void OnThrowEvent()
	{
		_tutorialScreen.StopCoroutineParticle();
		OnEnd();
	}

	public override void OnEnd()
	{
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
}
