using System.Collections.Generic;
using UnityEngine;

public class NodemapBossTip : MonoBehaviour
{
	public UIWidget ContainerFound;

	public UILabel ContainerFoundCrystalsLabel;

	public UIWidget ContainerNotFound;

	public UILabel ContainerNotFoundCrystalsLabel;

	private int _crystalsRest;

	public void Initialize(int levelID)
	{
		LevelData levelById = GameData.Instance.GetLevelById(levelID);
		Dictionary<GameResourcesManager.ResourceType, int> allPickedSpawnResourcesByEpisode = UserState.Instance.GetAllPickedSpawnResourcesByEpisode();
		int num = allPickedSpawnResourcesByEpisode[GameResourcesManager.ResourceType.RED_CRYSTAL];
		int num2 = 0;
		CampaignPhaseData campaign = GameData.Instance.GetCampaign(GAMEMODE.EPISODE, levelById.CampaignId);
		if (campaign != null)
		{
			num2 = campaign.DefeatBossCrystals;
		}
		_crystalsRest = num2 - num;
		ContainerFound.gameObject.SetActive(CanDefeatBoss());
		ContainerNotFound.gameObject.SetActive(!CanDefeatBoss());
		if (CanDefeatBoss())
		{
			ContainerFoundCrystalsLabel.SetKey("tid_powerup_remaining_uses", false, num2.ToString(), num2.ToString());
		}
		else
		{
			ContainerNotFoundCrystalsLabel.SetKey("tid_powerup_remaining_uses", false, num.ToString(), num2.ToString());
		}
	}

	private bool CanDefeatBoss()
	{
		return _crystalsRest <= 0;
	}
}
