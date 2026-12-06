using UnityEngine;

public class ExperienceCellController : MonoBehaviour
{
	public TYPE_EXP_CELL cellType;

	public UILabel label;

	private int GetExperience()
	{
		if (cellType == TYPE_EXP_CELL.COIN)
		{
			return EndLevelInfo.Instance.GamePlayeExperienceController.GetObjectExp(GAMEPLAY_ITEM.COIN);
		}
		if (cellType == TYPE_EXP_CELL.CRYSTALS)
		{
			return EndLevelInfo.Instance.GamePlayeExperienceController.GetObjectExp(GAMEPLAY_ITEM.BLUE_CRYSTAL) + EndLevelInfo.Instance.GamePlayeExperienceController.GetObjectExp(GAMEPLAY_ITEM.RED_CRYSTAL) + EndLevelInfo.Instance.GamePlayeExperienceController.GetObjectExp(GAMEPLAY_ITEM.LIVE) + EndLevelInfo.Instance.GamePlayeExperienceController.GetObjectExp(GAMEPLAY_ITEM.KEY) + EndLevelInfo.Instance.GamePlayeExperienceController.GetObjectExp(GAMEPLAY_ITEM.POTION) + EndLevelInfo.Instance.GamePlayeExperienceController.GetObjectExp(GAMEPLAY_ITEM.GEM);
		}
		if (cellType == TYPE_EXP_CELL.ENEMIES)
		{
			return EndLevelInfo.Instance.GamePlayeExperienceController.GetObjectExp(GAMEPLAY_ITEM.ENEMY_TIER_1) + EndLevelInfo.Instance.GamePlayeExperienceController.GetObjectExp(GAMEPLAY_ITEM.ENEMY_TIER_2) + EndLevelInfo.Instance.GamePlayeExperienceController.GetObjectExp(GAMEPLAY_ITEM.BIG_DADDY);
		}
		if (cellType == TYPE_EXP_CELL.BOX)
		{
			return EndLevelInfo.Instance.GamePlayeExperienceController.GetObjectExp(GAMEPLAY_ITEM.BOX);
		}
		if (cellType == TYPE_EXP_CELL.BOOSTER)
		{
			return EndLevelInfo.Instance.GamePlayeExperienceController.GetObjectExp(GAMEPLAY_ITEM.BOOSTER_USE) + EndLevelInfo.Instance.GamePlayeExperienceController.GetObjectExp(GAMEPLAY_ITEM.BOOSTER_COLLECT);
		}
		if (cellType == TYPE_EXP_CELL.BOSS)
		{
			return EndLevelInfo.Instance.GamePlayeExperienceController.GetObjectExp(GAMEPLAY_ITEM.BOSS);
		}
		if (cellType == TYPE_EXP_CELL.TOTAL)
		{
			return EndLevelInfo.Instance.GamePlayeExperienceController.GetAllExp();
		}
		return 0;
	}

	public void Start()
	{
		int experience = GetExperience();
		label.SetText(PrototypeHelper.FormatValueWithPoints(experience));
	}
}
