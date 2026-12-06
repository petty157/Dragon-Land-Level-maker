using System.Collections.Generic;
using UnityEngine;

public class SafePositionDragon : MonoBehaviour
{
	private const float kMaxTimeRespawnPlayer = 1f;

	private DragonCharacterController _dcc;

	private Vector3 _safePosition = Vector3.zero;

	private Quaternion _safeRotation = Quaternion.identity;

	private List<UnSafeZone> _unsafeZones = new List<UnSafeZone>();

	private List<SafeZoneOverride> _safeZone = new List<SafeZoneOverride>();

	private float _deltaTimeRespawnPlayer;

	public bool IsInWater { get; set; }

	private void Start()
	{
		_dcc = GetComponent<DragonCharacterController>();
		if (_dcc == null)
		{
			Object.Destroy(this);
			return;
		}
		GameObject gameObject = GameObject.Find("SpawnPlayer");
		if ((bool)gameObject)
		{
			_safePosition = gameObject.transform.position;
			_safeRotation = GameObject.Find("SpawnPlayer").transform.rotation;
		}
		if ((bool)IGameController.IGCInstance && IGameController.IGCInstance.RestartController.LastSafePosition != Vector3.zero)
		{
			_safePosition = IGameController.IGCInstance.RestartController.LastSafePosition;
			_safeRotation = IGameController.IGCInstance.RestartController.LastSafeRotation;
		}
	}

	public void ClearUnsafeZones()
	{
		_unsafeZones.Clear();
	}

	public void AddUnsafeZone(UnSafeZone zone)
	{
		if (!_unsafeZones.Contains(zone))
		{
			_unsafeZones.Add(zone);
		}
	}

	public void AddSafeZone(SafeZoneOverride zone)
	{
		if (!_safeZone.Contains(zone))
		{
			_safeZone.Add(zone);
		}
	}

	public bool DragonIsInsideSafeZone(bool checkBoundingBox)
	{
		for (int i = 0; i < _unsafeZones.Count; i++)
		{
			if (_unsafeZones[i].DragonIsInside || (checkBoundingBox && _unsafeZones[i].GetComponent<Collider>().bounds.Contains(base.transform.position)))
			{
				return false;
			}
		}
		return true;
	}

	private void Update()
	{
		if (_dcc != null && PhysicsHelper.IsCollisionTerrain(_dcc.transform) && !PhysicsHelper.IsCollisionWater(_dcc.transform, 1f))
		{
			_deltaTimeRespawnPlayer += Time.deltaTime;
			if (_deltaTimeRespawnPlayer >= 1f && DragonIsInsideSafeZone(false) && (IGameController.IGCInstance == null || IGameController.IGCInstance.RestartController == null || !IGameController.IGCInstance.RestartController.ForceZoneUnsafeBySecretRoom))
			{
				_safeRotation = _dcc.transform.rotation;
				_safePosition = _dcc.transform.position;
				_deltaTimeRespawnPlayer = 0f;
			}
		}
	}

	public void RestorePositionDead(Vector3 positionRestored, Quaternion rotationRestored)
	{
		_safeRotation = rotationRestored;
		_safePosition = positionRestored;
	}

	public bool GetMinDistanceSafepositions(ref Vector3 position)
	{
		float num = 1E+10f;
		bool result = false;
		for (int i = 0; i < _safeZone.Count; i++)
		{
			float num2 = Vector3.Distance(base.transform.position, _safeZone[i].transform.position);
			if (num2 < num)
			{
				num = num2;
				result = true;
				position = _safeZone[i].transform.position;
			}
		}
		return result;
	}

	public Vector3 GetSafePosition()
	{
		return _safePosition;
	}

	public Quaternion GetSafeRotation()
	{
		return _safeRotation;
	}
}
