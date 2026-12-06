using System.Collections.Generic;
using UnityEngine;

public class KickingBombParameters : MonoBehaviour
{
	public GameObject ParentCoins;

	public GameObject Target;

	public GameObject InitPoint;

	public float TimeMovement = 2f;

	public bool NeedsRespawn;

	public float RespawnDelay;

	public float BlastRadius = 3f;

	public float Height = 5f;

	public float AngleCurve;

	public float VisionAngle = 60f;

	public int NumRespawned = -1;

	public int NumberGizmos = 3;

	public string KickingBombPrefab = "Kicking_Bomb";

	private int _currentRespawn;

	private float _delta;

	private EnemyKickingBomb _enemyKickingBomb;

	private bool _playerIsInsideVolume;

	[HideInInspector]
	public bool Simulate;

	public List<EnemyKickingBomb> _kickbombsInUse = new List<EnemyKickingBomb>();

	public List<EnemyKickingBomb> _kickbombRecycled = new List<EnemyKickingBomb>();

	private void Start()
	{
		InitKickBomb();
	}

	private void RemoveKickBombUsed(EnemyKickingBomb kick)
	{
		kick.gameObject.SetActive(false);
		_kickbombsInUse.Remove(kick);
		_kickbombRecycled.Add(kick);
	}

	public void SetPlayerIsInside(bool playerIsInside)
	{
		_playerIsInsideVolume = playerIsInside;
	}

	private void InitKickBomb()
	{
		if (_kickbombRecycled.Count > 0)
		{
			_enemyKickingBomb = _kickbombRecycled[0];
			_enemyKickingBomb.gameObject.SetActive(true);
			_kickbombRecycled.Remove(_enemyKickingBomb);
		}
		else
		{
			if (KickingBombPrefab == string.Empty)
			{
				KickingBombPrefab = "Kicking_Bomb";
			}
			KickingBombPrefab = ResourcesFolderPathHelper.GetFullPath(KickingBombPrefab, ResourcesFolderPathHelper.ENEMY);
			Object obj = Resources.Load(KickingBombPrefab);
			if (obj == null)
			{
				return;
			}
			GameObject gameObject = Object.Instantiate(obj, InitPoint.transform.position, InitPoint.transform.rotation) as GameObject;
			_enemyKickingBomb = gameObject.GetComponent<EnemyKickingBomb>();
		}
		_kickbombsInUse.Add(_enemyKickingBomb);
		CherryPrefab[] coins = null;
		if (ParentCoins != null)
		{
			coins = ParentCoins.GetComponentsInChildren<CherryPrefab>();
		}
		_enemyKickingBomb.Init(TimeMovement, Height, AngleCurve, BlastRadius, Target.transform.position, InitPoint.transform.position, VisionAngle, coins, RemoveKickBombUsed);
	}

	private bool CanRespawn()
	{
		return NumRespawned < 0 || _currentRespawn < NumRespawned;
	}

	private void Update()
	{
		if (NeedsRespawn && CanRespawn() && (!_enemyKickingBomb || _enemyKickingBomb.IsKicked) && (bool)Target)
		{
			_delta += Time.deltaTime;
			if (_delta >= RespawnDelay && !_playerIsInsideVolume)
			{
				_currentRespawn++;
				_delta = 0f;
				InitKickBomb();
			}
		}
	}
}
