using System;
using UnityEngine;
using Object = UnityEngine.Object;

public static class DL_RankingFx
{
	public static void Fix(FullScreenRanking ranking)
	{
		if (ranking == null) return;
		try
		{
			Transform cloned = ranking.transform.Find("__DL_DailyRankFX");
			if (cloned != null)
			{
				Object.Destroy(cloned.gameObject);
			}

			ParticleSystemRenderer[] renderers = ranking.gameObject.GetComponentsInChildren<ParticleSystemRenderer>(true);
			for (int i = 0; i < renderers.Length; i++)
			{
				ParticleSystemRenderer r = renderers[i];
				if (r == null) continue;

				if (r.gameObject.name.IndexOf("UpParticles", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					if (r.sharedMaterial == null)
					{
						r.enabled = false;
					}
					else
					{
						r.enabled = true;
						r.sortingOrder = 0;
					}
				}
				else if (r.gameObject.name.IndexOf("Glow", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					r.enabled = true;
					r.sortingOrder = 0;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("DL_RankingFx.Fix: " + ex.Message);
		}
	}
}
