using UnityEngine;

public class DailyBonusContainer : MonoBehaviour
{
	public UILabel LabelDay;

	public UILabel LabelResourceGem;

	public UISprite SpriteResourceGem;

	public UISprite SpriteTick;

	public UISprite SpriteResource;

	public UILabel LabelNext;

	public void Init(DailybonusData dailyBonusData)
	{
		bool flag = dailyBonusData.Reward.TypeResource == GameResourcesManager.ResourceType.GEMS;
		LabelDay.SetKey("tid_dailybonus_day_format2", true, dailyBonusData.Day.ToString());
		LabelDay.color = ((!dailyBonusData.Processed && !dailyBonusData.IsCurrent) ? ColorHelper.kDLColorGrey : ColorHelper.kDLColorDarkGrey);
		if (flag)
		{
			LabelResourceGem.SetText("x" + PrototypeHelper.FormatValueWithPoints(dailyBonusData.Reward.Value));
		}
		LabelResourceGem.gameObject.SetActive(flag);
		SpriteResourceGem.gameObject.SetActive(flag);
		SpriteResource.gameObject.SetActive(!flag);
		SpriteTick.gameObject.SetActive(dailyBonusData.IsCurrent);
		SpriteResource.spriteName = GameResourcesManager.GetIconResource(dailyBonusData.Reward);
		LabelNext.gameObject.SetActive(dailyBonusData.IsNext);
	}
}
