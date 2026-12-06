using System.Collections.Generic;

public class GachaRewardsListData
{
	private List<GachaRewardListData> _gachaFreeRewardsList = new List<GachaRewardListData>();

	public GachaRewardsListData(List<GachaRewardListData> freeGacha)
	{
		_gachaFreeRewardsList = freeGacha;
	}

	public List<GachaRewardListData> GetFreeGachaRewards()
	{
		return _gachaFreeRewardsList;
	}
}
