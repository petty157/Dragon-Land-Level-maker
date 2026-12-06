using UnityEngine;

public class FogParams : MonoBehaviour
{
	public float FogColorRed;

	public float FogColorGreen;

	public float FogColorBlue;

	public FogMode Mode;

	public float LinearStartDistance;

	public float LinearEndDistance;

	public float ExponentialDensity;

	public void ApplyFogSettings()
	{
		RenderSettings.fog = true;
		RenderSettings.fogColor = new Color(FogColorRed, FogColorGreen, FogColorBlue);
		RenderSettings.fogMode = Mode;
		if (Mode == FogMode.Linear)
		{
			RenderSettings.fogStartDistance = LinearStartDistance;
			RenderSettings.fogEndDistance = LinearEndDistance;
		}
		else
		{
			RenderSettings.fogDensity = ExponentialDensity;
		}
	}
}
