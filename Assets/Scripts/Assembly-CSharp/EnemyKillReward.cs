using UnityEngine;

public class EnemyKillReward : MonoBehaviour
{
	public int ItemId = -1;

	public GameResourcesManager.ResourceType SpawnObject = GameResourcesManager.ResourceType.NONE;

	public PowerUpType boosterType;

	public PotionType potionType;

	protected SpawnResourceData _resourceData;

	public int Coins;

	private IEnemy _enemy;

	private void Awake()
	{
		if (GameData.Instance.GameMode == GAMEMODE.MICRO_SERIES)
		{
			Coins = 0;
		}
	}

	public void Start()
	{
		_enemy = base.gameObject.GetComponent<IEnemy>();
	}

	public void ThrowRewards()
	{
		if (!(_enemy != null))
		{
			return;
		}
		GameObject gameObject = Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("ItemSpawner", ResourcesFolderPathHelper.COLLECTABLES)), base.transform.position, Quaternion.identity) as GameObject;
		if (gameObject != null)
		{
			ItemSpawner component = gameObject.GetComponent<ItemSpawner>();
			if (component != null)
			{
				component.Coins = Coins;
				component.ItemId = ItemId;
				component.SpawnObject = SpawnObject;
				component.boosterType = boosterType;
				component.potionType = potionType;
				component.ThrowRewards(_enemy.GetKiller(), 0.1f);
			}
		}
	}
}
