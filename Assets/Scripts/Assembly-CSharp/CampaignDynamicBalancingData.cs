public class CampaignDynamicBalancingData
{
	public bool Enabled { get; private set; }

	public ResourceData Resource { get; private set; }

	public float NormalReplacementValue { get; private set; }

	public float InDangerReplacementValue { get; private set; }

	public int MinNodeToEnableFeature { get; private set; }

	public CampaignDynamicBalancingData(bool enabled, ResourceData resource, float normalReplacementValue, float inDangerReplacementValue, int minNodeToEnableFeature)
	{
		Enabled = enabled;
		Resource = resource;
		NormalReplacementValue = normalReplacementValue;
		InDangerReplacementValue = inDangerReplacementValue;
		MinNodeToEnableFeature = minNodeToEnableFeature;
	}
}
