using System;
using UnityEngine;

public class ThowMultipleCoins : MonoBehaviour
{
	private static readonly float kTimeToSpawn = 0.05f;

	private static readonly float kRadius = 1.5f;

	private static readonly float kHeight = 1f;

	private static readonly float kScaleFactor = 0.75f;

	public int MaxCoinsToThrow = 10;

	public ProxyPlayer Target;

	private float _time;

	private int _spawned;

	private bool _end;

	private void Start()
	{
	}

	private void Update()
	{
		if (_end)
		{
			return;
		}
		_time += Time.deltaTime;
		if (_time >= kTimeToSpawn)
		{
			_time = 0f;
			_spawned++;
			Vector3 position = Target.GetDragon().transform.position + Vector3.up * kHeight;
			float num = UnityEngine.Random.Range(0f, 359f);
			num = (float)Math.PI / 180f * num;
			float num2 = Mathf.Cos(num);
			float num3 = Mathf.Sin(num);
			position.x += kRadius * num2;
			position.z += kRadius * num3;
			GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("CoinSpawnMultipleCoin", ResourcesFolderPathHelper.COINS)), position, Quaternion.identity) as GameObject;
			gameObject.transform.localScale *= kScaleFactor;
			CoinEffectMultipleSpawn component = gameObject.GetComponent<CoinEffectMultipleSpawn>();
			if ((bool)component)
			{
				component.Target = Target;
			}
			if (MaxCoinsToThrow == _spawned)
			{
				_end = true;
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}
}
