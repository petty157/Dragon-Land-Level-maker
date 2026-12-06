public class TutorialStepTapAnyEpisodeCard : TutorialStepTapButtonScrollView
{
	public TutorialStepTapAnyEpisodeCard(TutorialStepData step)
		: base(step)
	{
	}

	protected override void PrepareElementToPoint()
	{
		CampaignPhaseData episodePremiumToUnlock = TutorialManager.Instance.GetEpisodePremiumToUnlock();
		_nameElementToPoint = _stepData.NameElementToPoint + episodePremiumToUnlock.Order;
		_elementToPoint = null;
	}
}
