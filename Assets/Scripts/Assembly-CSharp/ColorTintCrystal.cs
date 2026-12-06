using UnityEngine;

public class ColorTintCrystal : MonoBehaviour
{
	public MeshRenderer RenderMesh;

	private void Start()
	{
		CampaignPhaseData currentCampaign = GameData.Instance.GetCurrentCampaign();
		SetTintColor(currentCampaign);
	}

	public void TintCrystal(string episodeCampaign)
	{
		CampaignPhaseData campaign = GameData.Instance.GetCampaign(episodeCampaign);
		SetTintColor(campaign);
	}

	private void SetTintColor(CampaignPhaseData campaign)
	{
		if (campaign != null && RenderMesh != null)
		{
			RenderMesh.material.SetColor("_RimColor", campaign.CrystalColor);
			RenderMesh.material.SetColor("_Color", campaign.CrystalColor);
		}
	}
}
