public class TutorialStepTapSkipParticleUnlockPremium : TutorialStepTapSkipParticle
{
	public TutorialStepTapSkipParticleUnlockPremium(TutorialStepData step)
		: base(step)
	{
	}

	protected override ResourceData[] GetResources()
	{
		return TutorialManager.Instance.GetEpisodePremiumToUnlock().CostPremiumEpisodes;
	}
}
