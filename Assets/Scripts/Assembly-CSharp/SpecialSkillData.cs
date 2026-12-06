public class SpecialSkillData
{
	public int Id { get; private set; }

	public string Name { get; private set; }

	public int MaxEnergy { get; private set; }

	public int RefillRateSec { get; private set; }

	public int EnergyCost { get; private set; }

	public float Damage { get; private set; }

	public float StunTime { get; private set; }

	public string IconName { get; private set; }

	public SpecialSkillData(int id, string name, int maxEnergy, int refillRateSec, int energyCost, float damage, float stunTime, string iconName)
	{
		Id = id;
		Name = name;
		MaxEnergy = maxEnergy;
		RefillRateSec = refillRateSec;
		EnergyCost = energyCost;
		Damage = damage;
		StunTime = stunTime;
		IconName = iconName;
	}
}
