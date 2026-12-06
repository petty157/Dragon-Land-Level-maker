using UnityEngine;

public class KillEnemyFunnel : MonoBehaviour
{
	public string FunnelId = "10109";

	private void OnDestroy()
	{
		EventTrackerHelper.Funnel("GameEvent", FunnelId);
	}
}
