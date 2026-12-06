public class TutorialStepTapSkipParticleEvolve : TutorialStepTapSkipParticle
{
	public TutorialStepTapSkipParticleEvolve(TutorialStepData step)
		: base(step)
	{
	}

	protected override ResourceData[] GetResources()
	{
		int costByDragon = GameData.Instance.GetCostByDragon(SharedDataDragon.Instance.dragonToUpgrade);
		ResourceData[] array = new ResourceData[1];
		ResourceData resourceData = new ResourceData("c", costByDragon);
		array[0] = resourceData;
		return array;
	}
}
