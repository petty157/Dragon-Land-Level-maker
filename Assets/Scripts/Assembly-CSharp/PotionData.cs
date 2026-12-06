using System.Collections.Generic;

public class PotionData
{
	private List<PotionItem> listPotions;

	public List<PotionItem> ListPotions
	{
		get
		{
			return listPotions;
		}
	}

	public PotionData(List<PotionItem> aList)
	{
		listPotions = aList;
	}

	public PotionItem GetPotionByID(int id)
	{
		for (int i = 0; i < listPotions.Count; i++)
		{
			if (listPotions[i].ID == id)
			{
				return listPotions[i];
			}
		}
		return null;
	}
}
