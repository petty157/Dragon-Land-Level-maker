using UnityEngine;

public class ContainerDragonBookSkinToolTip : MonoBehaviour
{
	public UILabel SkinDescription;

	public UILabel goldStatDescription;

	[HideInInspector]
	public int dragonId;

	[HideInInspector]
	public int skinId;

	private void OnEnable()
	{
		SkinsDragon dragonSkinByDragonIdAndSkinId = GameData.Instance.GetDragonSkinByDragonIdAndSkinId(dragonId, skinId);
		if (dragonSkinByDragonIdAndSkinId.BonusType == DragonBonusEffects.GOLD)
		{
			SkinDescription.SetKey("tid_tooltip_goldBonus");
		}
		goldStatDescription.SetText("+" + string.Format("{0:###}", dragonSkinByDragonIdAndSkinId.GetSkinBonus()) + "%");
	}
}
