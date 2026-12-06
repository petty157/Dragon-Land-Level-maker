using UnityEngine;

public class BoxParameters : MonoBehaviour
{
	public BoxDestruction typeDestruction;

	public int numHitsMax = 1;

	public GameResourcesManager.ResourceType SpawnObject;

	public GameResourcesManager.ResourceType EndSpawnObject;

	public PowerUpType boosterType = PowerUpType.NONE;

	public PotionType potionType = PotionType.NONE;

	public int ItemId = -1;

	public void OnDrawGizmos()
	{
	}
}
