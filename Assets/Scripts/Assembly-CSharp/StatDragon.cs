public class StatDragon
{
	private DragonBonusEffects _type;

	private float _base;

	private float _bonus;

	private float _every;

	private float _mpFactor = 1f;

	public DragonBonusEffects StatType
	{
		get
		{
			return _type;
		}
	}

	public float BaseBonus
	{
		get
		{
			return _base;
		}
	}

	public float BonusToApply
	{
		get
		{
			return _bonus;
		}
	}

	public float EveryLevels
	{
		get
		{
			return _every;
		}
	}

	public float MPFactor
	{
		get
		{
			return _mpFactor;
		}
	}

	public StatDragon(DragonBonusEffects typeStat)
		: this(typeStat, 0f, 0f, 0f)
	{
	}

	public StatDragon(DragonBonusEffects typeStat, float baseStat, float bonusStat, float everyStat)
	{
		_type = typeStat;
		_base = baseStat;
		_bonus = bonusStat;
		_every = everyStat;
	}

	public StatDragon(DragonBonusEffects typeStat, float baseStat, float bonusStat, float everyStat, float mpFactor)
	{
		_type = typeStat;
		_base = baseStat;
		_bonus = bonusStat;
		_every = everyStat;
		_mpFactor = mpFactor;
	}
}
