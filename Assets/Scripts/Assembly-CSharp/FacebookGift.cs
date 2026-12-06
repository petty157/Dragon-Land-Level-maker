using System.Text;

public class FacebookGift
{
	public int dragonId = -1;

	public int skinId = -1;

	public ResourceData r1;

	public ResourceData r2;

	public string skinName;

	public string r1Name;

	public string r2Name;

	public FacebookGift()
	{
		GlobalData globalByKey = GameData.Instance.GetGlobalByKey("facebook_gift_dragon_id");
		GlobalData globalByKey2 = GameData.Instance.GetGlobalByKey("facebook_gift_dragon_skin");
		GlobalData globalByKey3 = GameData.Instance.GetGlobalByKey("facebook_gift_resource_type_1", string.Empty);
		GlobalData globalByKey4 = GameData.Instance.GetGlobalByKey("facebook_gift_resource_amount_1", string.Empty);
		GlobalData globalByKey5 = GameData.Instance.GetGlobalByKey("facebook_gift_resource_type_2", string.Empty);
		GlobalData globalByKey6 = GameData.Instance.GetGlobalByKey("facebook_gift_resource_amount_2", string.Empty);
		if (globalByKey != null && globalByKey2 != null)
		{
			skinId = globalByKey2.AsInt;
			dragonId = globalByKey.AsInt;
			if (!string.IsNullOrEmpty(globalByKey3.Value) && !string.IsNullOrEmpty(globalByKey4.Value))
			{
				r1 = new ResourceData(globalByKey3.AsString, globalByKey4.AsInt);
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(r1.Value);
				stringBuilder.Append(" ");
				stringBuilder.Append(GameResourcesManager.GetResourceLocalized(r1));
				r1Name = stringBuilder.ToString();
			}
			if (!string.IsNullOrEmpty(globalByKey5.Value) && !string.IsNullOrEmpty(globalByKey6.Value))
			{
				r2 = new ResourceData(globalByKey5.AsString, globalByKey6.AsInt);
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append(r2.Value);
				stringBuilder2.Append(" ");
				stringBuilder2.Append(GameResourcesManager.GetResourceLocalized(r2));
				r2Name = stringBuilder2.ToString();
			}
			if (r1 == null && r2 != null)
			{
				r1 = r2;
				r2 = null;
				r1Name = r2Name;
				r2Name = null;
			}
			skinName = GameData.Instance.GetDragonSkinByDragonIdAndSkinId(dragonId, skinId).Name;
		}
	}

	public bool isValid()
	{
		return dragonId >= -1 && skinId >= -1;
	}

	public int gemsAmount()
	{
		if (r1 != null && r1.TypeResource == GameResourcesManager.ResourceType.GEMS)
		{
			return r1.Value;
		}
		if (r2 != null && r2.TypeResource == GameResourcesManager.ResourceType.GEMS)
		{
			return r2.Value;
		}
		return 0;
	}
}
