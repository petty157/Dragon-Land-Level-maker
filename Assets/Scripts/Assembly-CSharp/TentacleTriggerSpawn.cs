using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class TentacleTriggerSpawn : MonoBehaviour
{
	[Serializable]
	public class SpawnObjectWithTime
	{
		public GameObject spawner;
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

	public float TimeShake = 1f;

	public float TimeWaiting = 1f;

	private TypeTriggerSpawn _typeTriggerSpawn;

	private int _numObjectsDestroyed;

	private PlaySoundResult _soundResult;

	private void Start()
	{
		if (ObjectsToDestroy != null && ObjectsToDestroy.objectsToDestroy.Count > 0)
		{
			_typeTriggerSpawn = TypeTriggerSpawn.DESTRUCTION;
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
			if (DisableInputs)
			{
				GameController.instance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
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
		if (other.tag == "Player" && other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject && !_firstEnter && _typeTriggerSpawn == TypeTriggerSpawn.ACTIVATION)
		{
			_firstEnter = true;
			if (DisableInputs)
			{
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
				UnityEngine.Object.FindObjectOfType<CircleButtonController>().ResetButtons();
			}
			CheckTravel();
		}
	}

	private void FinishMovement()
	{
		SharedDataDragon.Instance.CanOpenPopUpPause = true;
		if (CinematicMode)
		{
			GameController.instance.GuiMain.DisableKinematic();
			GameController.instance.JoystickControllerRef.transform.parent.gameObject.SetActive(true);
		}
		if (_soundResult != null && _soundResult.ActingVariation.IsPlaying)
		{
			_soundResult.ActingVariation.Stop();
		}
		EnableDragon();
	}

	private void EnableDragon()
	{
		if (DisableInputs)
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
		}
	}

	private void CheckTravel()
	{
		if (CinematicMode)
		{
			GameController.instance.GuiMain.EnableKinematic();
			GameController.instance.JoystickControllerRef.transform.parent.gameObject.SetActive(false);
		}
		MasterAudio.PlaySoundAndForget("GPTentacleRise");
		Spawn();
		if (ApplyShake)
		{
			Camera main = Camera.main;
			iTween.ShakePosition(main.gameObject, iTween.Hash("amount", Vector3.one * 0.05f, "time", TimeShake * 0.9f));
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
		SharedDataDragon.Instance.CanOpenPopUpPause = false;
		if ((bool)cameraTravelSpawner)
		{
			cameraTravelSpawner.TimeMovement = travelCamera.TimeTravelCamera;
			cameraTravelSpawner.EndPoint = travelCamera.EndPositionTravelCamera.position;
			cameraTravelSpawner.EndRotation = travelCamera.EndPositionTravelCamera.rotation;
			cameraTravelSpawner.TimeWaiting = Mathf.Max(0f, TimeWaiting);
			cameraTravelSpawner.OnEndCallback = FinishMovement;
			cameraTravelSpawner.CanApplyShake = false;
		}
	}

	private void Spawn()
	{
		_soundResult = MasterAudio.PlaySound3DAtTransform("GPTentacleRise");
		for (int i = 0; i < objectsToSpawn.Count; i++)
		{
			if (objectsToSpawn[i].spawner != null)
			{
				for (int j = 0; j < objectsToSpawn[i].spawner.transform.childCount; j++)
				{
					Tentacle component = objectsToSpawn[i].spawner.transform.GetChild(j).transform.GetComponent<Tentacle>();
					if ((bool)component)
					{
						component.SpawnTentacle();
					}
				}
			}
			else
			{
				Debug.Log("Errorrrr falta asignar spawner ");
			}
		}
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
