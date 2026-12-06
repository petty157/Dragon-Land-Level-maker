using System.Collections.Generic;
using SocialPoint.Attributes;
using SocialPoint.Utils;

public class DragonUserState
{
	public const int kMaxTierStars = 8;

	private const string DragonsIdAttrKey = "Id";

	private const string DragonsLevelAttrKey = "Level";

	private const string DragonsBoostLevelAttrKey = "Boost";

	private const string DragonsSelectedSkinAttrKey = "SelectedSkin";

	private const string DragonsOwnedSkinAttrKey = "OwnedSkins";

	private const string DragonsUpgradeTimeAttrKey = "TimeToFinishEvolution";

	private const string DragonsEvolvingAttrKey = "Evolving";

	private const string DragonsExperienceAttrKey = "Experience";

	private const string DragonEvolutionTierKey = "DragonEvolutionTier";

	private DragonData _dragonDataRef;

	public int Id { get; private set; }

	public int Experience { get; private set; }

	public int BoostLevel { get; private set; }

	public int SelectedSkin { get; private set; }

	public List<int> OwnedSkins { get; private set; }

	public int LevelLegacy { get; private set; }

	public int CapEvolution { get; private set; }

	public bool Evolving { get; set; }

	public int TimeToFinishEvolution { get; set; }

	public int Level
	{
		get
		{
			return GameData.Instance.DragonLevelExperience.GetDragonLevel(Id, Experience);
		}
	}

	public DragonData DragonDataRef
	{
		get
		{
			if (_dragonDataRef == null && GameData.Instance != null)
			{
				_dragonDataRef = GameData.Instance.GetDragonById(Id);
			}
			return _dragonDataRef;
		}
	}

	public bool MaxLevel
	{
		get
		{
			if (DragonDataRef == null) return false;
			return Level == DragonDataRef.MaxLevel || (GameData.Instance != null && GameData.Instance.MaxTierDragonEvolution(DragonDataRef.Id));
		}
	}

	public bool MaxLevelDragon
	{
		get
		{
			if (DragonDataRef == null) return false;
			return Level == DragonDataRef.MaxLevel;
		}
	}

	public DragonUserState(int id)
		: this(id, 0, 0, new List<int> { 0 }, 0)
	{
	}

	public DragonUserState(int id, int experience, int selectedSkin, List<int> ownedSkins, int boostLevel)
	{
		Id = id;
		Experience = experience;
		SelectedSkin = selectedSkin;
		OwnedSkins = ownedSkins;
		BoostLevel = boostLevel;
		TimeToFinishEvolution = DragonCapData.DefaultEvolutionTime;
		Evolving = false;
	}

	public DragonUserState(AttrDic node)
	{
		Id = node["Id"].AsValue.ToInt();
		SelectedSkin = node["SelectedSkin"].AsValue.ToInt();
		OwnedSkins = AttrHelper.ParseListInt(node["OwnedSkins"].AsList);
		Experience = node["Experience"].AsValue.ToInt();
		BoostLevel = 0;
		if (node["Boost"] != null)
		{
			BoostLevel = node["Boost"].AsValue.ToInt();
		}
		LevelLegacy = node["Level"].AsValue.ToInt();
		CapEvolution = node["DragonEvolutionTier"].AsValue.ToInt();
		TimeToFinishEvolution = node["TimeToFinishEvolution"].AsValue.ToInt();
		Evolving = node["Evolving"].AsValue.ToBool();
	}

	public Attr Serialize()
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("Id", Id);
		attrDic.SetValue("SelectedSkin", SelectedSkin);
		attrDic.Set("OwnedSkins", AttrHelper.Serialize(OwnedSkins));
		attrDic.SetValue("Experience", Experience);
		attrDic.SetValue("Boost", BoostLevel);
		attrDic.SetValue("DragonEvolutionTier", CapEvolution);
		attrDic.SetValue("TimeToFinishEvolution", TimeToFinishEvolution);
		attrDic.SetValue("Evolving", Evolving);
		return attrDic;
	}

	public void UpdateEvolutionTime()
	{
		if (TimeToFinishEvolution > 0)
		{
			TimeToFinishEvolution -= (int)TimeUtils.GetTimestampDouble(TimeUtils.Now);
		}
	}

	public void SetLevel(int level)
	{
	}

	public void IncreaseDragonLevel()
	{
	}

	public void IncreaseDragonEvolution()
	{
		CapEvolution++;
		Evolving = false;
		TimeToFinishEvolution = DragonCapData.DefaultEvolutionTime;
	}

	public void ForceIncreaseDragonEvolution(int tier)
	{
		CapEvolution = tier;
	}

	public void SelectSkin(int skinId)
	{
		SelectedSkin = skinId;
	}

	public void AddExperience(int exp)
	{
		Experience += exp;
	}

	public void AddExperienceForLevel(DragonUserState dragon, int level)
	{
		int expNeededForLevel = GameData.Instance.DragonLevelExperience.GetExpNeededForLevel(dragon, level);
		Experience += expNeededForLevel;
	}

	public void IncreaseStat()
	{
		BoostLevel++;
	}

	public int GetNextLevelExperience()
	{
		return GameData.Instance.DragonLevelExperience.GetExpNeededForLevel(Level);
	}

	public int GetCurrentLevelExperience()
	{
		return GameData.Instance.DragonLevelExperience.GetActualLevelExperience(DragonDataRef.Id);
	}

	public float GetStat(STATS_DRAGON dragonStat)
	{
		return DragonDataRef.GetBaseLevelStat(dragonStat, Level);
	}

	public float GetMaxStat(STATS_DRAGON dragonStat)
	{
		return GetStat(dragonStat, BoostLevel);
	}

	public float GetStat(STATS_DRAGON dragonStat, int extraLevel)
	{
		return DragonDataRef.GetBaseLevelStat(dragonStat, Level) + _dragonDataRef.GetUpgradeStat(dragonStat, extraLevel, Level);
	}

	public float MaxHealth()
	{
		return GetMaxStat(STATS_DRAGON.HEALTH);
	}

	public float AttackDamage()
	{
		return GetMaxStat(STATS_DRAGON.ATTACK_DMG);
	}

	public float StatGold()
	{
		float baseBonus = DragonDataRef.StatGold.BaseBonus;
		float bonusToApply = DragonDataRef.StatGold.BonusToApply;
		float num = (float)Level / DragonDataRef.StatGold.EveryLevels;
		float num2 = bonusToApply * num;
		return baseBonus + num2;
	}

	public float StatAttackNumber()
	{
		float baseBonus = DragonDataRef.StatAttackNumber.BaseBonus;
		float bonusToApply = DragonDataRef.StatAttackNumber.BonusToApply;
		float num = (float)Level / DragonDataRef.StatAttackNumber.EveryLevels;
		float num2 = bonusToApply * num;
		return baseBonus + num2;
	}

	public float StatBoosterDuration()
	{
		float baseBonus = DragonDataRef.StatBoosterDuration.BaseBonus;
		float bonusToApply = DragonDataRef.StatBoosterDuration.BonusToApply;
		float num = (float)Level / DragonDataRef.StatBoosterDuration.EveryLevels;
		float num2 = bonusToApply * num;
		if (MultiplayerGameController.instance != null)
		{
			num2 *= DragonDataRef.StatBoosterDuration.MPFactor;
		}
		return baseBonus + num2;
	}

	public float StatSpeed()
	{
		return DragonDataRef.CalcSpeedForDragon(Level);
	}

	public float GetStatGoldPercentPerLevelToShow()
	{
		return DragonDataRef.StatGold.BonusToApply * 100f;
	}

	public float GetStatAttackNumberValuePerLevelToShow()
	{
		return DragonDataRef.StatAttackNumber.BonusToApply;
	}

	public float GetStatBoosterDurationPercentPerLevelToShow()
	{
		return DragonDataRef.StatBoosterDuration.BonusToApply * 100f;
	}

	public float GetStatSpeedPercentPerLevelToShow()
	{
		return DragonDataRef.StatSpeed.BonusToApply * 100f;
	}

	public float GetStatGoldPercentToShow()
	{
		return DragonDataRef.StatGold.BaseBonus * 100f + DragonDataRef.StatGold.BonusToApply * ((float)Level / DragonDataRef.StatGold.EveryLevels) * 100f;
	}

	public float GetStatAttackNumberValueToShow()
	{
		return DragonDataRef.StatAttackNumber.BaseBonus + DragonDataRef.StatAttackNumber.BonusToApply * ((float)Level / DragonDataRef.StatAttackNumber.EveryLevels);
	}

	public float GetStatBoosterDurationPercentToShow()
	{
		return DragonDataRef.StatBoosterDuration.BonusToApply * ((float)Level / DragonDataRef.StatBoosterDuration.EveryLevels) * 100f;
	}

	public float GetStatSpeedPercentToShow()
	{
		return DragonDataRef.StatSpeed.BonusToApply * ((float)Level / DragonDataRef.StatSpeed.EveryLevels) * 100f;
	}

	public float GetMaxStatGoldPercentToShow()
	{
		return DragonDataRef.StatGold.BaseBonus * 100f + DragonDataRef.StatGold.BonusToApply * ((float)DragonDataRef.MaxLevel / DragonDataRef.StatGold.EveryLevels) * 100f;
	}

	public float GetMaxStatAttackNumberValueToShow()
	{
		return DragonDataRef.StatAttackNumber.BaseBonus + DragonDataRef.StatAttackNumber.BonusToApply * ((float)DragonDataRef.MaxLevel / DragonDataRef.StatAttackNumber.EveryLevels);
	}

	public float GetMaxStatBoosterDurationPercentToShow()
	{
		return DragonDataRef.StatBoosterDuration.BonusToApply * ((float)DragonDataRef.MaxLevel / DragonDataRef.StatBoosterDuration.EveryLevels) * 100f;
	}

	public float GetMaxStatSpeedPercentToShow()
	{
		return DragonDataRef.StatSpeed.BonusToApply * ((float)DragonDataRef.MaxLevel / DragonDataRef.StatSpeed.EveryLevels) * 100f;
	}
}
