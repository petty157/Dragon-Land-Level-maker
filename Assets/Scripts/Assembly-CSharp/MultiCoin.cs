using UnityEngine;

public class MultiCoin : MonoBehaviour
{
	public GameObject insideCoin;

	public GameObject outsideCoin;

	private int _spawn = 10;

	private int _spawned;

	private static readonly float kTimeToSpawn = 0.2f;

	private float _time;

	private bool _startSpawn;

	private GameObject _startSpawned;

	private bool _end;

	private void Start()
	{
	}

	private void Update()
	{
		if (!_startSpawn || _end)
		{
			return;
		}
		_time += Time.deltaTime;
		if (_time >= kTimeToSpawn)
		{
			_time = 0f;
			_spawned++;
			Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("CoinSpawnBox", ResourcesFolderPathHelper.COINS)), _startSpawned.transform.position + Vector3.up * 0.5f, Quaternion.identity);
			if (_spawn == _spawned)
			{
				_end = true;
				Object.Destroy(base.gameObject);
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			insideCoin.SetActive(false);
			outsideCoin.SetActive(false);
			_startSpawned = other.gameObject;
		}
	}
}
