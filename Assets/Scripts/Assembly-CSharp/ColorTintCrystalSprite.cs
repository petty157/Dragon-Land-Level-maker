using UnityEngine;

public class ColorTintCrystalSprite : MonoBehaviour
{
	public UISprite Sprite;

	public bool ReloadOnEnable = true;

	private void OnEnable()
	{
		if (ReloadOnEnable)
		{
			CampaignPhaseData currentCampaign = GameData.Instance.GetCurrentCampaign();
			SetTintColor(currentCampaign);
		}
	}

	public void TintCrystal(string episode)
	{
		CampaignPhaseData episode2 = GameData.Instance.GetEpisode(episode);
		SetTintColor(episode2);
	}

	private void SetTintColor(CampaignPhaseData campaign)
	{
		if (campaign != null && Sprite != null)
		{
			Sprite.color = campaign.CrystalColor;
		}
	}
}
