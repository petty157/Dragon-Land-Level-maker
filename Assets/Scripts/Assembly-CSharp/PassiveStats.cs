public class PassiveStats
{
	public float Health { get; private set; }

	public float AttackDMG { get; private set; }

	public PassiveStats(float health, float attackDMG)
	{
		Health = health;
		AttackDMG = attackDMG;
	}

	public float GetStat(STATS_DRAGON stat)
	{
		float result = 0f;
		switch (stat)
		{
		case STATS_DRAGON.HEALTH:
			result = Health;
			break;
		case STATS_DRAGON.ATTACK_DMG:
			result = AttackDMG;
			break;
		}
		return result;
	}
}
