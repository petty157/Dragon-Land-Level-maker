using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class SpawnObjectsWithMovement : MonoBehaviour
{
	[Serializable]
	public class SpawnObjectWithTime
	{
		public GameObject spawner;

		public float delaySpawn = 2f;

		public float timeMovement = 2f;

		public Transform startPoint;

		[HideInInspector]
		public Transform endPoint;

		public bool ApplyRotation;
	}

	[Serializable]
	public class ObjectToDestroy
	{
		public bool allObjectsToDestroy = true;

		public int numObjToDestroy = 1;

		public List<GameObject> objectsToDestroy = new List<GameObject>();
	}

	[Serializable]
	public class TravelCamera
	{
		public float TimeTravelCamera = 2f;

		public Transform EndPositionTravelCamera;
	}

	public enum TypeTriggerSpawn
	{
		ACTIVATION = 0,
		DESTRUCTION = 1
	}

	private bool _firstEnter;

	public bool DisableInputs = true;

	public ObjectToDestroy ObjectsToDestroy;

	public List<SpawnObjectWithTime> objectsToSpawn = new List<SpawnObjectWithTime>();

	public TravelCamera travelCamera;

	public bool CinematicMode;

	public bool ApplyShake = true;

	private TypeTriggerSpawn _typeTriggerSpawn;

	private int _numObjectsDestroyed;

	private int _numObjectsSpawned;

	private float _timeShake;

	private float _timeReturnCamera;

	private PlaySoundResult _soundResult;

	private ResetPlayer _sea;

	private void Start()
	{
		_sea = UnityEngine.Object.FindObjectOfType<ResetPlayer>();
		if (ObjectsToDestroy != null && ObjectsToDestroy.objectsToDestroy.Count > 0)
		{
			_typeTriggerSpawn = TypeTriggerSpawn.DESTRUCTION;
		}
		for (int i = 0; i < objectsToSpawn.Count; i++)
		{
			GameObject spawner = objectsToSpawn[i].spawner;
			Transform startPoint = objectsToSpawn[i].startPoint;
			if (!spawner || !startPoint)
			{
				continue;
			}
			Transform transform = spawner.transform;
			if ((bool)transform)
			{
				GameObject gameObject = new GameObject();
				gameObject.name = "EndPositionClone";
				gameObject.transform.position = transform.position;
				gameObject.transform.rotation = transform.rotation;
				objectsToSpawn[i].endPoint = gameObject.transform;
			}
			if (!spawner.activeSelf)
			{
				UnityEngine.Object.Destroy(spawner);
				continue;
			}
			for (int j = 0; j < spawner.transform.childCount; j++)
			{
				Transform child = spawner.transform.GetChild(j);
				IEnemy component = child.GetComponent<IEnemy>();
				if ((bool)component)
				{
					component.CanAffectWater = false;
				}
			}
			spawner.transform.position = startPoint.position;
		}
	}

	private void Update()
	{
		if (_typeTriggerSpawn != TypeTriggerSpawn.DESTRUCTION || _firstEnter)
		{
			return;
		}
		for (int i = 0; i < ObjectsToDestroy.objectsToDestroy.Count; i++)
		{
			if (!ObjectsToDestroy.objectsToDestroy[i])
			{
				ObjectsToDestroy.objectsToDestroy.RemoveAt(i);
				_numObjectsDestroyed++;
			}
		}
		if (IsDestroyed())
		{
			_firstEnter = true;
			CheckTravel();
			if ((bool)_sea && (bool)_sea.GetComponent<Collider>())
			{
				_sea.GetComponent<Collider>().enabled = false;
			}
			if (DisableInputs)
			{
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
			}
		}
	}

	private bool IsDestroyed()
	{
		if (ObjectsToDestroy.allObjectsToDestroy && ObjectsToDestroy.objectsToDestroy.Count == 0)
		{
			return true;
		}
		if (!ObjectsToDestroy.allObjectsToDestroy && ObjectsToDestroy.numObjToDestroy <= _numObjectsDestroyed)
		{
			return true;
		}
		return false;
	}

	private void OnTriggerEnter(Collider other)
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		if (other.gameObject == dragon.gameObject && !_firstEnter && _typeTriggerSpawn == TypeTriggerSpawn.ACTIVATION)
		{
			_firstEnter = true;
			SharedDataDragon.Instance.CanOpenPopUpPause = false;
			if ((bool)_sea && (bool)_sea.GetComponent<Collider>())
			{
				_sea.GetComponent<Collider>().enabled = false;
			}
			if (DisableInputs)
			{
				dragon.GetInputController().IgnoreInput = true;
				UnityEngine.Object.FindObjectOfType<CircleButtonController>().ResetButtons();
			}
			CheckTravel();
		}
	}

	private void FinishMovement()
	{
		_numObjectsSpawned++;
		if (_numObjectsSpawned >= objectsToSpawn.Count)
		{
			if (CinematicMode)
			{
				SharedDataDragon.Instance.CanOpenPopUpPause = true;
				GameController.instance.GuiMain.DisableKinematic();
				GameController.instance.JoystickControllerRef.transform.parent.gameObject.SetActive(true);
			}
			MasterAudio.PlaySoundAndForget("GPStopMovementIsland");
			if (_soundResult != null && _soundResult.ActingVariation.IsPlaying)
			{
				_soundResult.ActingVariation.Stop();
			}
			EnableDragon();
		}
	}

	private void EnableDragon()
	{
		if ((bool)_sea && (bool)_sea.GetComponent<Collider>())
		{
			_sea.GetComponent<Collider>().enabled = true;
		}
		if (DisableInputs)
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
		}
	}

	private void SendFunnels()
	{
		int episodeMaxLevelReached = UserState.Instance.EpisodeMaxLevelReached;
		if (episodeMaxLevelReached == 2)
		{
			if (base.transform.name.Contains("2"))
			{
				EventTrackerHelper.Funnel("GameEvent", EventsIds.EventSecondTerrainCinematic);
			}
			else
			{
				EventTrackerHelper.Funnel("GameEvent", EventsIds.EventFirstTerrainCinematic);
			}
		}
	}

	private void CheckTravel()
	{
		if (GameData.Instance.GameMode == GAMEMODE.EPISODE)
		{
			SendFunnels();
		}
		if (CinematicMode)
		{
			GameController.instance.GuiMain.EnableKinematic();
			GameController.instance.JoystickControllerRef.transform.parent.gameObject.SetActive(false);
		}
		Spawn();
		if (ApplyShake)
		{
			Camera main = Camera.main;
			iTween.ShakePosition(main.gameObject, iTween.Hash("amount", Vector3.one * 0.05f, "time", _timeShake * 0.9f));
		}
		if (travelCamera != null && travelCamera.EndPositionTravelCamera != null)
		{
			Vector3 eulerAngles = travelCamera.EndPositionTravelCamera.rotation.eulerAngles;
			eulerAngles.z = 0f;
			travelCamera.EndPositionTravelCamera.rotation = Quaternion.Euler(eulerAngles);
			TravelCam();
		}
	}

	private void TravelCam()
	{
		Camera main = Camera.main;
		CameraTravelSpawner cameraTravelSpawner = main.gameObject.AddComponent<CameraTravelSpawner>();
		if ((bool)cameraTravelSpawner)
		{
			cameraTravelSpawner.TimeMovement = travelCamera.TimeTravelCamera;
			cameraTravelSpawner.EndPoint = travelCamera.EndPositionTravelCamera.position;
			cameraTravelSpawner.EndRotation = travelCamera.EndPositionTravelCamera.rotation;
			cameraTravelSpawner.TimeWaiting = Mathf.Max(0f, _timeReturnCamera - travelCamera.TimeTravelCamera * 2f);
		}
	}

	private void Spawn()
	{
		_soundResult = MasterAudio.PlaySound3DAtTransform("GPAppearIsland");
		float num = 0f;
		bool flag = true;
		for (int i = 0; i < objectsToSpawn.Count; i++)
		{
			SpawnObjectWithTime spawnObjectWithTime = objectsToSpawn[i];
			if (spawnObjectWithTime.spawner != null)
			{
				MovementAfterSpawnObject movementAfterSpawnObject = spawnObjectWithTime.spawner.AddComponent<MovementAfterSpawnObject>();
				movementAfterSpawnObject.delaySpawn = spawnObjectWithTime.delaySpawn;
				movementAfterSpawnObject.timeMovement = spawnObjectWithTime.timeMovement;
				movementAfterSpawnObject.ApplyRotation = spawnObjectWithTime.ApplyRotation;
				float b = spawnObjectWithTime.timeMovement + spawnObjectWithTime.delaySpawn;
				if (flag)
				{
					flag = false;
					num = spawnObjectWithTime.timeMovement + spawnObjectWithTime.delaySpawn;
				}
				else
				{
					num = Mathf.Max(num, b);
				}
				movementAfterSpawnObject.SetCallbackFinish(FinishMovement);
				if (spawnObjectWithTime.startPoint != null && spawnObjectWithTime.endPoint != null)
				{
					movementAfterSpawnObject.points.Add(spawnObjectWithTime.startPoint);
					movementAfterSpawnObject.points.Add(spawnObjectWithTime.endPoint);
				}
				else
				{
					Debug.Log("Errorrrr falta asignar los puntos en " + spawnObjectWithTime.spawner.name);
				}
			}
			else
			{
				Debug.Log("Errorrrr falta asignar spawner ");
			}
		}
		_timeReturnCamera = num;
		_timeShake = _timeReturnCamera;
	}

	private void OnDrawGizmosSelected()
	{
		int num = 0;
		while (objectsToSpawn != null && num < objectsToSpawn.Count)
		{
			if ((bool)objectsToSpawn[num].spawner)
			{
				OndrawElementVisibility(objectsToSpawn[num].spawner.transform);
			}
			num++;
		}
	}

	private void OndrawElementVisibility(Transform t)
	{
		if ((bool)t && t.childCount == 0)
		{
			Gizmos.color = Color.red;
			Gizmos.DrawWireSphere(t.transform.position, 0.5f);
			return;
		}
		int num = 0;
		while ((bool)t && num < t.childCount)
		{
			OndrawElementVisibility(t.GetChild(num));
			num++;
		}
	}
}
