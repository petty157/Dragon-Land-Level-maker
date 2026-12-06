using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class SpawnObjects : MonoBehaviour
{
	[Serializable]
	public class SpawnObjectWithTime
	{
		public GameObject spawner;

		public float timeToSpawn = 2f;
	}

	[Serializable]
	public class SpawnObjectsInParentWithTime
	{
		public Transform spawnerParent;

		public float timeToSpawn = 0.1f;
	}

	[Serializable]
	public class FXSpawn
	{
		public string FXEnemy = "PFX_CartoonSpawn";

		public string FxCoin = "PFX_CartoonSpawn";
	}

	[Serializable]
	public class ObjectToDestroy
	{
		public bool allObjectsToDestroy = true;

		public int numObjToDestroy = 1;

		public List<GameObject> objectsToDestroy = new List<GameObject>();

		public Transform objectsToDestroyInParent;
	}

	public enum TypeTriggerSpawn
	{
		ACTIVATION = 0,
		DESTRUCTION = 1
	}

	public delegate void CallbackSpawnObject(GameObject obj);

	private const float kTimeAfterAppear = 0.2f;

	private bool _firstEnter;

	public FXSpawn FX;

	public bool Hide;

	public bool instantSpawn = true;

	public float delayToSpawn = 2f;

	public ObjectToDestroy ObjectsToDestroy;

	public List<SpawnObjectWithTime> objectsToSpawn = new List<SpawnObjectWithTime>();

	public SpawnObjectsInParentWithTime objectToSpawnInParent;

	public bool PlayEffects = true;

	public bool EnemyCanActivateTrigger;

	private TypeTriggerSpawn _typeTriggerSpawn;

	private int _numObjectsDestroyed;

	private bool _spawnObjects;

	private bool _spawnObjectWithoutParent;

	private bool _activateAllChildren;

	private float _deltaTimeSpawnObjects;

	private float _deltaTimeSpawnObjectWithoutParent;

	private int _coinCount = 1;

	private bool _canStart;

	private void Start()
	{
		InstantInit();
		WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
		waitForSecondsUpdate.MaxTime = 0.1f;
		waitForSecondsUpdate.Callback = delegate
		{
			OnInit();
		};
	}

	private void OnInit()
	{
		Init();
		_canStart = true;
	}

	private void InstantInit()
	{
		int num = 0;
		while (!Hide && num < objectsToSpawn.Count)
		{
			GameObject spawner = objectsToSpawn[num].spawner;
			if ((bool)spawner)
			{
				if (!spawner.activeSelf)
				{
					UnityEngine.Object.Destroy(spawner);
				}
				else
				{
					spawner.SetActive(false);
				}
			}
			num++;
		}
		int num2 = 0;
		while (!Hide && objectToSpawnInParent != null && objectToSpawnInParent.spawnerParent != null && num2 < objectToSpawnInParent.spawnerParent.childCount)
		{
			if (!objectToSpawnInParent.spawnerParent.gameObject.activeSelf)
			{
				UnityEngine.Object.Destroy(objectToSpawnInParent.spawnerParent.gameObject);
				break;
			}
			GameObject gameObject = objectToSpawnInParent.spawnerParent.GetChild(num2).gameObject;
			if ((bool)gameObject)
			{
				gameObject.SetActive(false);
			}
			num2++;
		}
	}

	private void Init()
	{
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.PUFFS);
		if (ObjectsToDestroy != null && (ObjectsToDestroy.objectsToDestroy.Count > 0 || ObjectsToDestroy.objectsToDestroyInParent != null))
		{
			_typeTriggerSpawn = TypeTriggerSpawn.DESTRUCTION;
		}
		for (int i = 0; i < ObjectsToDestroy.objectsToDestroy.Count; i++)
		{
			if (!(ObjectsToDestroy.objectsToDestroy[i] != null))
			{
				continue;
			}
			IEnemy component = ObjectsToDestroy.objectsToDestroy[i].GetComponent<IEnemy>();
			if (component != null)
			{
				if (component.Tier != IEnemy.EnemyTier.TBOSS && !component.GetComponent<EnemyPuffAuras>())
				{
					component.gameObject.AddComponent<EnemyPuffAuras>();
				}
				component.SetCallbackDeath(RemoveFromList);
				continue;
			}
			if (ObjectsToDestroy.objectsToDestroy[i].transform.childCount > 0)
			{
				for (int j = 0; j < ObjectsToDestroy.objectsToDestroy[i].transform.childCount; j++)
				{
					Transform child = ObjectsToDestroy.objectsToDestroy[i].transform.GetChild(j);
					SpawnableResource component2 = child.GetComponent<SpawnableResource>();
					if (component2 != null)
					{
						component2.SetCallbackPicked(RemoveFromList);
						continue;
					}
					Box component3 = child.GetComponent<Box>();
					if (component3 != null)
					{
						component3.SetCallbackHit(RemoveFromList);
					}
				}
			}
			CherryPrefab component4 = ObjectsToDestroy.objectsToDestroy[i].GetComponent<CherryPrefab>();
			if (component4 != null)
			{
				component4.ChangeMaterialToPuff();
			}
		}
		if (!(ObjectsToDestroy.objectsToDestroyInParent != null) || ObjectsToDestroy.objectsToDestroyInParent.transform.childCount <= 0)
		{
			return;
		}
		for (int k = 0; k < ObjectsToDestroy.objectsToDestroyInParent.childCount; k++)
		{
			CherryPrefab component5 = ObjectsToDestroy.objectsToDestroyInParent.GetChild(k).GetComponent<CherryPrefab>();
			if (component5 != null)
			{
				component5.ChangeMaterialToPuff();
			}
			IEnemy component6 = ObjectsToDestroy.objectsToDestroyInParent.GetChild(k).GetComponent<IEnemy>();
			if (component6 != null)
			{
				if (component6.Tier != IEnemy.EnemyTier.TBOSS && !component6.GetComponent<EnemyPuffAuras>())
				{
					component6.gameObject.AddComponent<EnemyPuffAuras>();
				}
				component6.SetCallbackDeath(RemoveFromList);
			}
		}
	}

	private void CheckSpawnObject()
	{
		if (objectToSpawnInParent == null || objectToSpawnInParent.spawnerParent == null || Hide || _activateAllChildren)
		{
			_spawnObjects = false;
			_deltaTimeSpawnObjects = 0f;
			_activateAllChildren = false;
		}
		else
		{
			if (!(_deltaTimeSpawnObjects >= objectToSpawnInParent.timeToSpawn))
			{
				return;
			}
			_deltaTimeSpawnObjects = 0f;
			bool flag = false;
			for (int i = 0; i < objectToSpawnInParent.spawnerParent.childCount; i++)
			{
				Transform child = objectToSpawnInParent.spawnerParent.GetChild(i);
				if ((bool)child)
				{
					GameObject gameObject = child.gameObject;
					if ((bool)gameObject && !gameObject.activeSelf && !gameObject.name.Contains("Roam Position"))
					{
						AppearGameObject(gameObject, true);
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				_activateAllChildren = true;
			}
		}
	}

	private void RemoveFromList(GameObject obj)
	{
		if (ObjectsToDestroy == null)
		{
			return;
		}
		if (ObjectsToDestroy.objectsToDestroy != null && ObjectsToDestroy.objectsToDestroy.Contains(obj))
		{
			_numObjectsDestroyed++;
			ObjectsToDestroy.objectsToDestroy.Remove(obj);
		}
		Transform objectsToDestroyInParent = ObjectsToDestroy.objectsToDestroyInParent;
		if (!(objectsToDestroyInParent != null))
		{
			return;
		}
		int childCount = objectsToDestroyInParent.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = objectsToDestroyInParent.GetChild(i);
			if (child.gameObject == obj)
			{
				child.SetParent(null);
				break;
			}
		}
	}

	private void CheckSpawnObjectWithoutParent()
	{
		if (objectsToSpawn == null || objectsToSpawn.Count == 0)
		{
			_spawnObjectWithoutParent = false;
			_deltaTimeSpawnObjectWithoutParent = 0f;
		}
		else if (_deltaTimeSpawnObjectWithoutParent >= objectsToSpawn[0].timeToSpawn)
		{
			GameObject spawner = objectsToSpawn[0].spawner;
			if ((bool)spawner && !spawner.activeSelf)
			{
				objectsToSpawn.RemoveAt(0);
				AppearGameObject(spawner, true);
			}
		}
	}

	public void PlaySoundCoinSpawn(string sfxSoundCoinSpawn, string sfxPitchCoinSpawn, Vector3 targetPosition)
	{
		MasterAudio.PlaySoundAndForget(sfxSoundCoinSpawn);
		_coinCount++;
		MasterAudio.ChangeVariationPitch(sfxSoundCoinSpawn, false, sfxPitchCoinSpawn, Mathf.Min(1f + (float)_coinCount * 0.04f, 1.56f));
		int coinCount = _coinCount;
		StartCoroutine(ResetPitchSpawn(coinCount, sfxSoundCoinSpawn, sfxPitchCoinSpawn));
	}

	private IEnumerator ResetPitchSpawn(int currentCoinCount, string sfxSound, string sfxPitchCoinSpawn)
	{
		yield return new WaitForSeconds(0.3f);
		if (_coinCount == currentCoinCount)
		{
			_coinCount = 1;
			MasterAudio.ChangeVariationPitch(sfxSound, false, sfxPitchCoinSpawn, 1f);
		}
	}

	private void AppearGameObject(GameObject g, bool enabled)
	{
		ParticleManager.ParticleType particleType = ParticleManager.ParticleType.SPAWN;
		if (FX != null)
		{
			if ((bool)g.GetComponent<IEnemy>())
			{
				particleType = ParticleManager.ParticleType.SPAWN_ENEMY;
				MasterAudio.PlaySound3DAtVector3AndForget("GPSpawnEnemy", g.transform.position);
			}
			else if ((bool)g.GetComponent<CherryPrefab>())
			{
				particleType = ParticleManager.ParticleType.SPAWN_COIN;
				if (PlayEffects)
				{
					MasterAudio.PlaySound3DAtVector3AndForget("GPSpawnCoinParticle", g.transform.position);
				}
				else
				{
					PlaySoundCoinSpawn("GPSpawnCoin", "dp_142_spawn_coin_jump", g.transform.position);
				}
			}
		}
		if (PlayEffects)
		{
			if (!ScreenResolution.Instance.IsLowResolution)
			{
				ParticleManager.Instance.SpawnParticle(particleType, g.transform.position);
			}
			if (!g.GetComponent<CherryPrefab>())
			{
				MasterAudio.PlaySoundAndForget("EFSmoke");
			}
		}
		OnEnableObject(g, enabled);
	}

	private void Update()
	{
		if (!_canStart)
		{
			return;
		}
		if (_typeTriggerSpawn == TypeTriggerSpawn.DESTRUCTION && !_firstEnter)
		{
			List<int> list = new List<int>();
			for (int i = 0; i < ObjectsToDestroy.objectsToDestroy.Count; i++)
			{
				if (!ObjectsToDestroy.objectsToDestroy[i])
				{
					list.Add(i);
					_numObjectsDestroyed++;
				}
			}
			for (int num = list.Count - 1; num >= 0; num--)
			{
				if (list[num] < ObjectsToDestroy.objectsToDestroy.Count)
				{
					ObjectsToDestroy.objectsToDestroy.RemoveAt(list[num]);
				}
			}
			if (IsDestroyed())
			{
				_firstEnter = true;
				Spawn();
			}
		}
		if (_spawnObjects)
		{
			_deltaTimeSpawnObjects += Time.deltaTime;
			CheckSpawnObject();
		}
		if (_spawnObjectWithoutParent)
		{
			_deltaTimeSpawnObjectWithoutParent += Time.deltaTime;
			CheckSpawnObjectWithoutParent();
		}
	}

	private bool IsDestroyed()
	{
		bool flag = ObjectsToDestroy.objectsToDestroy.Count == 0 && ObjectsToDestroy.objectsToDestroyInParent == null;
		bool flag2 = ObjectsToDestroy.objectsToDestroyInParent != null && ObjectsToDestroy.objectsToDestroyInParent.childCount == 0;
		if (ObjectsToDestroy.allObjectsToDestroy && (flag || flag2))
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
		if ((other.tag.Contains("Player") || (other.CompareTag("Enemy") && EnemyCanActivateTrigger)) && !_firstEnter && _typeTriggerSpawn == TypeTriggerSpawn.ACTIVATION)
		{
			_firstEnter = true;
			Spawn();
		}
	}

	private IEnumerator Disappearance()
	{
		yield return new WaitForSeconds(delayToSpawn);
		for (int i = 0; i < objectsToSpawn.Count; i++)
		{
			GameObject g = objectsToSpawn[i].spawner;
			if ((bool)g && g.activeSelf)
			{
				AppearGameObject(g, false);
			}
		}
		int i2 = 0;
		while (Hide && objectToSpawnInParent != null && objectToSpawnInParent.spawnerParent != null && i2 < objectToSpawnInParent.spawnerParent.childCount)
		{
			GameObject g2 = objectToSpawnInParent.spawnerParent.GetChild(i2).gameObject;
			if ((bool)g2 && g2.activeSelf)
			{
				AppearGameObject(g2, false);
			}
			i2++;
		}
	}

	private void Spawn()
	{
		if (Hide)
		{
			StartCoroutine(Disappearance());
		}
		else if (instantSpawn)
		{
			StartCoroutine(SpawnObjectInstant());
		}
		else
		{
			StartCoroutine(SpawnObject());
		}
	}

	private IEnumerator SpawnObject()
	{
		yield return new WaitForSeconds(delayToSpawn);
		_spawnObjects = true;
		_spawnObjectWithoutParent = true;
		if (!_canStart)
		{
			_canStart = true;
		}
	}

	private IEnumerator SpawnObjectInstant()
	{
		yield return new WaitForSeconds(delayToSpawn);
		for (int i = 0; i < objectsToSpawn.Count; i++)
		{
			GameObject g = objectsToSpawn[i].spawner;
			if ((bool)g && !g.activeSelf)
			{
				AppearGameObject(g, true);
			}
		}
		int i2 = 0;
		while (!Hide && objectToSpawnInParent != null && objectToSpawnInParent.spawnerParent != null && i2 < objectToSpawnInParent.spawnerParent.childCount)
		{
			GameObject g2 = objectToSpawnInParent.spawnerParent.GetChild(i2).gameObject;
			if ((bool)g2 && !g2.activeSelf)
			{
				AppearGameObject(g2, true);
			}
			i2++;
		}
	}

	private void RestorePosition(GameObject g)
	{
		iTween.MoveBy(g, iTween.Hash("amount", -Vector3.up * 0.5f, "time", 0.5f));
	}

	private void OnEnableObject(GameObject obj, bool enabled)
	{
		if (PlayEffects)
		{
			if (obj != null)
			{
				obj.SetActive(enabled);
			}
		}
		else if (obj != null)
		{
			obj.SetActive(enabled);
			if ((bool)obj.GetComponent<CherryPrefab>())
			{
				Vector3 localScale = obj.transform.localScale;
				obj.transform.localScale = Vector3.zero;
				iTween.MoveBy(obj, iTween.Hash("amount", Vector3.up * 0.5f, "oncomplete", "RestorePosition", "oncompletetarget", base.gameObject, "time", 0.5f, "oncompleteparams", obj));
				iTween.ScaleTo(obj, localScale, 0.25f);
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

	public bool HasInvalidReferences()
	{
		for (int i = 0; i < ObjectsToDestroy.objectsToDestroy.Count; i++)
		{
			if (ObjectsToDestroy.objectsToDestroy[i] == null)
			{
				return true;
			}
		}
		if (ObjectsToDestroy.objectsToDestroy.Count == 0 && ObjectsToDestroy.objectsToDestroyInParent == null && GetComponent<Collider>() == null)
		{
			return true;
		}
		for (int j = 0; j < objectsToSpawn.Count; j++)
		{
			if (objectsToSpawn[j].spawner == null)
			{
				return true;
			}
		}
		if (objectsToSpawn.Count == 0 && objectToSpawnInParent.spawnerParent == null)
		{
			return true;
		}
		return false;
	}
}
