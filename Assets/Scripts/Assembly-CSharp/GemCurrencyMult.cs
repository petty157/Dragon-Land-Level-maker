public static class GemCurrencyMult
{
	public static int GetMultiplier()
	{
		int num = (int)GameData.Instance.GetGlobalSettingsByKey("gem_currency_gain_multiplier");
		if (num < 1)
		{
			num = 1;
		}
		return num;
	}

	public static int ScaleGemAmount(int amount)
	{
		return amount * GetMultiplier();
	}

	public static int DisplayValue(ResourceData rd)
	{
		return (rd != null) ? ((rd.TypeResource == GameResourcesManager.ResourceType.GEMS) ? (rd.Value * GetMultiplier()) : rd.Value) : 0;
	}

	public static int ApplyTemp(ResourceData rd)
	{
		if (rd != null)
		{
			if (rd.TypeResource == GameResourcesManager.ResourceType.GEMS)
			{
				int value = rd.Value;
				if (GetMultiplier() != 1)
				{
					rd.Value = value * GetMultiplier();
					return value;
				}
			}
			return rd.Value;
		}
		return 0;
	}

	public static void Restore(ResourceData rd, int orig)
	{
		if (rd != null && rd.TypeResource == GameResourcesManager.ResourceType.GEMS)
		{
			rd.Value = orig;
		}
	}
}
