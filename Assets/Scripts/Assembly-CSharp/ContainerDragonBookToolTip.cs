using UnityEngine;

public class ContainerDragonBookToolTip : MonoBehaviour
{
	public UITexture skillIcon;

	public UILabel skillDescription;

	public UISprite specialAttackIcon;

	public UILabel specialAttackDescription;

	public UILabel lifeLabel;

	public UILabel attackDMGLabel;

	public GameObject AttackSpriteGO;

	public GameObject skillSpriteGO;

	public UILabel StartLevelInfo;

	[HideInInspector]
	public int dragonId;

	private DragonData _dragonData;

	private void OnEnable()
	{
		_dragonData = GameData.Instance.GetDragonById(dragonId);
		ShowSkill();
		ShowSpecialAttack();
		lifeLabel.SetText(((int)_dragonData.GetBaseLevelStat(STATS_DRAGON.HEALTH, _dragonData.StartLevel)).ToString());
		attackDMGLabel.SetText(((int)_dragonData.GetBaseLevelStat(STATS_DRAGON.ATTACK_DMG, _dragonData.StartLevel)).ToString());
		StartLevelInfo.SetKey("tid_dragon_shop_start_with", false, _dragonData.StartLevel.ToString());
	}

	private void ShowSkill()
	{
		skillIcon.mainTexture = Resources.Load("SpecialSkills/" + GameData.Instance.GetSpecialSkillByDragonId(_dragonData.Id).IconName) as Texture;
		skillDescription.SetKey("tid_dragon_skill_name_" + GameData.Instance.GetSpecialSkillByDragonId(_dragonData.Id).Name);
	}

	private void ShowSpecialAttack()
	{
		if (_dragonData != null)
		{
			specialAttackIcon.spriteName = _dragonData.SpecialAttackIcon;
			specialAttackDescription.SetKey(_dragonData.SpecialAttackName);
		}
		else
		{
			specialAttackIcon.spriteName = string.Empty;
			specialAttackDescription.Clear();
		}
	}
}
