using System.Collections.Generic;

public class DragonData
{
	public const int InvalidId = -1;

	public const int DefaultDragonId = 0;

	private int _id;

	private string _name;

	private string _campaignId;

	private bool _available;

	private int _shopOrder;

	private string _bundle;

	private string _prefabName;

	private string _prefabMultiplayerName;

	private string _prefabGUIName;

	private string _imageName;

	private float _specialAttackDuration;

	private float _specialAttackCooldown;

	private CostDragon _cost;

	private int _maxLevel;

	private int _skill;

	private int _startLevel;

	private string _skillMultiplayer;

	private int _skinSelected;

	private PassiveStats _baseStats;

	private PassiveStats _levelStats;

	private PassiveStats _upgradeStats;

	private StatDragon _statGold;

	private StatDragon _statAttackNumber;

	private StatDragon _statBoosterDuration;

	private StatDragon _statSpeed;

	private bool _comingSoon;

	private string _specialAttackName;

	private string _specialAttackIcon;

	private string _specialAttackDescription;

	private float _scale2D;

	private int _specialSkillId;

	private DragonTier _tier;

	private bool _isPremium;

	public int Id
	{
		get
		{
			return _id;
		}
	}

	public string Name
	{
		get
		{
			return _name;
		}
	}

	public string CampaignId
	{
		get
		{
			return _campaignId;
		}
	}

	public bool Available
	{
		get
		{
			return _available;
		}
	}

	public int ShopOrder
	{
		get
		{
			return _shopOrder;
		}
	}

	public string Bundle
	{
		get
		{
			return _bundle;
		}
	}

	public string PrefabName
	{
		get
		{
			return _prefabName;
		}
	}

	public string PrefabMultiplayerName
	{
		get
		{
			return _prefabMultiplayerName;
		}
	}

	public string PrefabGUIName
	{
		get
		{
			return _prefabGUIName;
		}
	}

	public string ImageName
	{
		get
		{
			return _imageName;
		}
	}

	public float SpecialAttackDuration
	{
		get
		{
			return _specialAttackDuration;
		}
	}

	public float SpecialAttackCooldown
	{
		get
		{
			return _specialAttackCooldown;
		}
	}

	public CostDragon Cost
	{
		get
		{
			return _cost;
		}
	}

	public int MaxLevel
	{
		get
		{
			return _maxLevel;
		}
	}

	public int StartLevel
	{
		get
		{
			return _startLevel;
		}
	}

	public int Skill
	{
		get
		{
			return _skill;
		}
	}

	public int SkinSelected
	{
		get
		{
			return _skinSelected;
		}
	}

	public PassiveStats BaseStats
	{
		get
		{
			return _baseStats;
		}
	}

	public PassiveStats LevelStats
	{
		get
		{
			return _levelStats;
		}
	}

	public PassiveStats UpgradeStats
	{
		get
		{
			return _upgradeStats;
		}
	}

	public StatDragon StatGold
	{
		get
		{
			return _statGold;
		}
	}

	public StatDragon StatAttackNumber
	{
		get
		{
			return _statAttackNumber;
		}
	}

	public StatDragon StatBoosterDuration
	{
		get
		{
			return _statBoosterDuration;
		}
	}

	public StatDragon StatSpeed
	{
		get
		{
			return _statSpeed;
		}
	}

	public bool ComingSoonDragon
	{
		get
		{
			return _comingSoon;
		}
	}

	public string SpecialAttackName
	{
		get
		{
			return _specialAttackName;
		}
	}

	public string SpecialAttackIcon
	{
		get
		{
			return _specialAttackIcon;
		}
	}

	public string SpecialAttackDescription
	{
		get
		{
			return _specialAttackDescription;
		}
	}

	public float Scale2D
	{
		get
		{
			return _scale2D;
		}
	}

	public int SpecialSkillId
	{
		get
		{
			return _specialSkillId;
		}
	}

	public DragonTier Tier
	{
		get
		{
			return _tier;
		}
	}

	public bool IsPremium
	{
		get
		{
			return _isPremium;
		}
	}

	public DragonData(int id, string name, string campaignId, bool available, int shopOrder, string bundle, string prefabName, string prefabMultiplayerName, string prefabGUIName, string imageName, float specialAttackDuration, float specialAttackCooldown, List<int> elements, CostDragon costD, int maxLevel, int startLevel, int skill, string skillMultiplayer, int skinSelected, StatDragon statGold, StatDragon statAttackNumber, StatDragon statBoosterDuration, StatDragon statSpeed, bool comingSoon, string specialAttackName, string specialAttackIcon, string specialAttackDescription, float scale2D, int specialSkillId, PassiveStats baseStats, PassiveStats byLevelStats, PassiveStats byUpgradeStats, int tier, bool isPremium)
	{
		_id = id;
		_name = name;
		_campaignId = campaignId;
		_shopOrder = shopOrder;
		_available = available;
		_bundle = bundle;
		_prefabName = prefabName;
		_prefabMultiplayerName = prefabMultiplayerName;
		_prefabGUIName = prefabGUIName;
		_imageName = imageName;
		_specialAttackDuration = specialAttackDuration;
		_specialAttackCooldown = specialAttackCooldown;
		_cost = costD;
		_maxLevel = maxLevel;
		_startLevel = startLevel;
		if (_startLevel > _maxLevel)
		{
			_startLevel = _maxLevel;
		}
		_skill = skill;
		_skillMultiplayer = skillMultiplayer;
		_statGold = statGold;
		_statAttackNumber = statAttackNumber;
		_statBoosterDuration = statBoosterDuration;
		_statSpeed = statSpeed;
		_comingSoon = comingSoon;
		_skinSelected = skinSelected;
		_specialAttackName = specialAttackName;
		_specialAttackIcon = specialAttackIcon;
		_specialAttackDescription = specialAttackDescription;
		_scale2D = scale2D;
		_specialSkillId = specialSkillId;
		_baseStats = baseStats;
		_levelStats = byLevelStats;
		_upgradeStats = byUpgradeStats;
		_tier = (DragonTier)tier;
		_isPremium = isPremium;
	}

	public bool HasSkill()
	{
		return Skill > 0;
	}

	public bool HasNetworkBooster()
	{
		return _skillMultiplayer != string.Empty && NetworkPowerUp.GetBoosterByString(_skillMultiplayer) != NetworkBoosterType.NONE;
	}

	public NetworkBoosterType GetNetworkBooster()
	{
		return NetworkPowerUp.GetBoosterByString(_skillMultiplayer);
	}

	public string GetStatIcon(int stat)
	{
		switch (stat)
		{
		case 0:
			return "gem";
		case 1:
			return "stat_attack_number";
		case 2:
			return "stat_booster_time";
		case 3:
			return "stat_speed";
		default:
			return string.Empty;
		}
	}

	public float CalcSpeedForDragon(int level)
	{
		float baseBonus = StatSpeed.BaseBonus;
		float bonusToApply = StatSpeed.BonusToApply;
		float num = (float)level / StatSpeed.EveryLevels;
		float num2 = bonusToApply * num;
		if (MultiplayerGameController.instance != null)
		{
			num2 *= StatSpeed.MPFactor;
		}
		return baseBonus + baseBonus * num2;
	}

	public float CalcExtraBoosterTime(int level)
	{
		float baseBonus = StatBoosterDuration.BaseBonus;
		float bonusToApply = StatBoosterDuration.BonusToApply;
		float num = (float)level / StatSpeed.EveryLevels;
		float num2 = bonusToApply * num;
		if (MultiplayerGameController.instance != null)
		{
			num2 *= StatSpeed.MPFactor;
		}
		return baseBonus + baseBonus * num2;
	}

	public bool HasNotReachMaxLevel(int actualLevel)
	{
		return actualLevel < MaxLevel;
	}

	public float GetStatGoldPercentToShow()
	{
		return StatGold.BonusToApply * (1f / StatGold.EveryLevels) * 100f;
	}

	public float GetStatAttackNumberValueToShow()
	{
		return StatAttackNumber.BaseBonus + StatAttackNumber.BonusToApply * (1f / StatAttackNumber.EveryLevels);
	}

	public float GetStatBoosterDurationPercentToShow()
	{
		return StatBoosterDuration.BonusToApply * (1f / StatBoosterDuration.EveryLevels) * 100f;
	}

	public float GetStatSpeedPercentToShow()
	{
		return StatSpeed.BonusToApply * (1f / StatSpeed.EveryLevels) * 100f;
	}

	public float GetBaseLevelStat(STATS_DRAGON dragonStat, int level)
	{
		if (dragonStat == STATS_DRAGON.HEALTH)
		{
			return BaseStats.Health + (float)(level - 1) * LevelStats.Health;
		}
		return BaseStats.AttackDMG + (float)(level - 1) * LevelStats.AttackDMG;
	}

	public float GetUpgradeStat(STATS_DRAGON dragonStat, int extraLevel, int level)
	{
		float percent = GameData.Instance.DragonBoostCost.GetBoostInfo(extraLevel - 1).Percent;
		float num = 0f;
		if (dragonStat == STATS_DRAGON.HEALTH)
		{
			return percent * GetBaseLevelStat(STATS_DRAGON.HEALTH, level);
		}
		return percent * GetBaseLevelStat(STATS_DRAGON.ATTACK_DMG, level);
	}
}
