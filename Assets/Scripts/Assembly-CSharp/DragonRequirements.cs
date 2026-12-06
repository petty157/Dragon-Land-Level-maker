using System;

public class DragonRequirements
{
	public enum Requirement
	{
		NONE = 0,
		DRAGON = 1,
		LIFE = 2,
		JUMP_DMG = 3,
		ATTACK_DMG = 4,
		ARMOR = 5,
		SKILL = 6,
		COUNT = 7
	}

	public Requirement StatRequirement { get; private set; }

	public float Value { get; private set; }

	public int IdDragon { get; private set; }

	public bool Mandatory { get; private set; }

	public LevelData.PlayableSkill SkillBasedLevel { get; private set; }

	public DragonRequirements(Requirement req, float value, bool mand, int idDragon, string skill)
	{
		StatRequirement = req;
		Value = value;
		Mandatory = mand;
		IdDragon = idDragon;
		SkillBasedLevel = ((!Enum.IsDefined(typeof(LevelData.PlayableSkill), skill)) ? LevelData.PlayableSkill.NONE : ((LevelData.PlayableSkill)(int)Enum.Parse(typeof(LevelData.PlayableSkill), skill)));
	}

	public void SetRequirement(Requirement req, float value)
	{
		StatRequirement = req;
		Value = value;
	}

	public bool IsStatRequirement()
	{
		return StatRequirement != Requirement.NONE;
	}

	public bool IsSkillRequirement()
	{
		return SkillBasedLevel != LevelData.PlayableSkill.NONE;
	}

	public bool IsStatRequirementMandatory()
	{
		return IsStatRequirement() && Mandatory;
	}

	public bool IsDragonRequirement()
	{
		return IdDragon != -1;
	}
}
