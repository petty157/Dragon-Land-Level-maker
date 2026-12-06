using UnityEngine;

public class CollectableItemSpawnPoint : MonoBehaviour
{
	public int spawnPoint;

	public GameObject visualization;

	private int _collectableItemId;

	private void Start()
	{
		if ((bool)visualization)
		{
			visualization.SetActive(false);
		}
		CollectableItemsLevelData collectableItemPerSpawnPoint = GameData.Instance.GetCollectableItemPerSpawnPoint(UserState.Instance.CurrentLevel, spawnPoint);
		if (collectableItemPerSpawnPoint != null)
		{
			CollectableItemData collectableItemById = GameData.Instance.GetCollectableItemById(collectableItemPerSpawnPoint.CollectableItemId);
			GameObject gameObject = (GameObject)Object.Instantiate(Resources.Load(collectableItemById.Prefab), base.transform.position, Quaternion.identity);
			CollectableItem component = gameObject.GetComponent<CollectableItem>();
			component.Initialize(collectableItemById.Id, spawnPoint);
			if (base.transform.parent != null)
			{
				component.transform.parent = base.transform.parent;
			}
			Shadow shadow = gameObject.AddComponent<Shadow>();
			shadow.Scale = 0.45f;
			shadow.OnReload();
		}
		else
		{
			Object.Destroy(base.gameObject);
		}
	}
}
