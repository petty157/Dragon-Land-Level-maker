using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemSpawner : ISpawnerElement
{
	private ProxyPlayer _owner;

	public int Coins { get; set; }

	public List<GameObject> Drops { get; set; }

	public void ThrowRewards(ProxyPlayer owner, float gap)
	{
		_owner = owner;
		Use = SpawnerUse.USE_STATIC_SPAWN;
		StartCoroutine(ThrowRewardsGap(gap));
	}

	private IEnumerator ThrowRewardsGap(float gapTime)
	{
		if (_owner != null)
		{
			for (int i = 0; i < Coins; i++)
			{
				SpawnCoin(_owner.GetDragon().gameObject);
				yield return new WaitForSeconds(gapTime);
			}
		}
		if (SpawnObject != GameResourcesManager.ResourceType.GOLD)
		{
			Spawn();
			yield return new WaitForSeconds(gapTime);
		}
		Object.Destroy(base.gameObject);
	}
}
