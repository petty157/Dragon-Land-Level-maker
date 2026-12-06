using System.Collections.Generic;

public class GamePlayExperienceData
{
	private Dictionary<GAMEPLAY_ITEM, int> dicItems;

	public Dictionary<GAMEPLAY_ITEM, int> DicItems
	{
		get
		{
			return dicItems;
		}
	}

	public GamePlayExperienceData(Dictionary<GAMEPLAY_ITEM, int> dic)
	{
		dicItems = dic;
	}
}
