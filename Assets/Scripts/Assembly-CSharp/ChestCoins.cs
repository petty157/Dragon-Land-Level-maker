using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class ChestCoins : MonoBehaviour
{
	public int NumberOfCoins = 10;

	public bool FollowPlayer;

	public float RewardRadius = 4f;

	private float TimeToOpen = 1f;

	private bool _openning;

	private float _timeCount;

	private bool _throwingCoins;

	private Transform tapa;

	private Vector3 ClosedRotation;

	private Vector3 OpenRotation;

	private int _coinsThrown;

	private float TimeBetweenCoins = 0.25f;

	private float _timeBetweenCoinsCount;

	private GameObject _openChestEmitter;

	private void Start()
	{
		tapa = base.transform.Find("prp_chest_lid_01");
		ClosedRotation = tapa.transform.rotation.eulerAngles;
		ClosedRotation.x = -90f;
		OpenRotation = ClosedRotation;
		OpenRotation.x = 0f;
		_throwingCoins = false;
		_coinsThrown = 0;
		_timeBetweenCoinsCount = 0f;
	}

	private void Update()
	{
		if (_openning && _timeCount < TimeToOpen)
		{
			_timeCount += Time.deltaTime;
			Vector3 euler = Vector3.Lerp(ClosedRotation, OpenRotation, _timeCount / TimeToOpen);
			tapa.rotation = Quaternion.Euler(euler);
			if (_timeCount >= TimeToOpen)
			{
				_throwingCoins = true;
			}
		}
		if (!_throwingCoins || _coinsThrown >= NumberOfCoins)
		{
			return;
		}
		_timeBetweenCoinsCount += Time.deltaTime;
		if (_timeBetweenCoinsCount >= TimeBetweenCoins)
		{
			_timeBetweenCoinsCount -= TimeBetweenCoins;
			GameObject gameObject = CherryPrefab.Spawn(base.transform.position + Vector3.up * 1f, false, null);
			if (FollowPlayer)
			{
				gameObject.GetComponent<CherryPrefab>().FollowTarget = true;
			}
			else
			{
				ChestItemThrowPhysics chestItemThrowPhysics = gameObject.gameObject.AddComponent<ChestItemThrowPhysics>();
				chestItemThrowPhysics.RewardRadius = RewardRadius;
			}
			_coinsThrown++;
		}
	}

	private void OpenChest()
	{
		_timeCount = 0f;
		_openning = true;
		_openChestEmitter = Object.Instantiate(ResourcesEx.Load("chestSpark")) as GameObject;
		_openChestEmitter.gameObject.transform.parent = base.transform;
		_openChestEmitter.transform.localPosition = Vector3.up / 2f;
		MasterAudio.PlaySoundAndForget("LVLOpenChest");
		StartCoroutine(StopEmittingParticles());
	}

	private IEnumerator StopEmittingParticles()
	{
		yield return new WaitForSeconds(2f);
		_openChestEmitter.GetComponent<ParticleEmitter>().emit = false;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && !_openning)
		{
			other.GetComponent<DragonCharacterController>().GetCollisionController().HitEnemy(null);
			OpenChest();
		}
	}
}
