using System.Collections;
using UnityEngine;

public class RoomController : MonoBehaviour
{
	public bool UseTime = true;

	public bool UseWavesEnemies;

	public bool CascadeSpawner;

	public CameraTeleport ReturnPoint;

	[Tooltip("If Time is 0 , room doesn't have countdown")]
	public float TimeRoom = 15f;

	public Transform ElementsDestroy;

	public Transform Reward;

	public Transform RewardToExit;

	protected bool _haveAssignElementsToDestroy;

	protected bool _endRoom;

	protected SecretRoomTimer _srT;

	protected bool _existReward;

	protected bool _timerStopped;

	private int _childrenWaves;

	protected bool _isFirst = true;

	private void Start()
	{
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.PUFFS);
		if (ReturnPoint == null)
		{
			Object.Destroy(this);
			return;
		}
		ReturnPoint.gameObject.SetActive(false);
		if (!Reward && (bool)RewardToExit)
		{
			Reward = RewardToExit;
		}
		else if (!RewardToExit)
		{
			RewardToExit = Reward;
		}
		_haveAssignElementsToDestroy = ElementsDestroy != null;
		if ((bool)Reward && _haveAssignElementsToDestroy)
		{
			Reward.gameObject.SetActive(false);
		}
		_existReward = Reward;
		HideElementsInWaves();
		if (ElementsDestroy != null)
		{
			TintElementsToDestroy();
		}
		base.gameObject.AddComponent<UnSafeZone>();
	}

	protected void TintElementsToDestroy()
	{
		_childrenWaves = ElementsDestroy.childCount;
		IEnemy[] componentsInChildren = ElementsDestroy.GetComponentsInChildren<IEnemy>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.AddComponent<EnemyPuffAuras>();
		}
		CherryPrefab[] componentsInChildren2 = ElementsDestroy.GetComponentsInChildren<CherryPrefab>(true);
		for (int j = 0; j < componentsInChildren2.Length; j++)
		{
			componentsInChildren2[j].ChangeMaterialToPuff();
		}
	}

	private void HideElementsInWaves()
	{
		if (!UseWavesEnemies || !(ElementsDestroy != null))
		{
			return;
		}
		for (int i = 1; i < ElementsDestroy.childCount; i++)
		{
			ElementsDestroy.GetChild(i).gameObject.SetActive(false);
			int num = 0;
			while (CascadeSpawner && num < ElementsDestroy.GetChild(i).childCount)
			{
				ElementsDestroy.GetChild(i).GetChild(num).gameObject.SetActive(false);
				num++;
			}
		}
	}

	protected void SpawnParticle(Transform spawner)
	{
		if ((bool)spawner.GetComponent<CherryPrefab>())
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN_COIN, spawner.position);
		}
		else if ((bool)spawner.GetComponent<IEnemy>())
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN_ENEMY, spawner.position);
		}
		else
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, spawner.position);
		}
	}

	private IEnumerator SpawnObjectsInWaves(Transform parentSpawn)
	{
		if (parentSpawn == null)
		{
			yield return null;
		}
		yield return new WaitForSeconds(0.1f);
		if (parentSpawn == null)
		{
			yield return null;
		}
		bool needRespawn = false;
		for (int i = 0; i < parentSpawn.childCount; i++)
		{
			if (!parentSpawn.GetChild(i).gameObject.activeSelf)
			{
				needRespawn = true;
				parentSpawn.GetChild(i).gameObject.SetActive(true);
				SpawnParticle(parentSpawn.GetChild(i));
				break;
			}
		}
		if (needRespawn)
		{
			yield return StartCoroutine(SpawnObjectsInWaves(parentSpawn));
		}
		else
		{
			yield return null;
		}
	}

	private void CheckSpawn(Transform parentSpawn)
	{
		if (CascadeSpawner)
		{
			StartCoroutine(SpawnObjectsInWaves(parentSpawn));
			return;
		}
		for (int i = 0; i < ElementsDestroy.GetChild(0).childCount; i++)
		{
			SpawnParticle(ElementsDestroy.GetChild(0).GetChild(i));
		}
	}

	private void CheckDestroyWaves()
	{
		if (_haveAssignElementsToDestroy && UseWavesEnemies && ElementsDestroy.childCount > 0 && ElementsDestroy != null && ElementsDestroy.GetChild(0).childCount == 0)
		{
			Object.DestroyImmediate(ElementsDestroy.GetChild(0).gameObject);
		}
		if (_haveAssignElementsToDestroy && ElementsDestroy != null && ElementsDestroy.childCount < _childrenWaves && ElementsDestroy.childCount > 0)
		{
			_childrenWaves = ElementsDestroy.childCount;
			ElementsDestroy.GetChild(0).gameObject.SetActive(true);
			CheckSpawn(ElementsDestroy.GetChild(0));
		}
		if (ElementsDestroy != null && ElementsDestroy.childCount == 0 && _childrenWaves > 0)
		{
			_childrenWaves = 0;
		}
	}

	private bool ExitReward()
	{
		return (_endRoom || !_haveAssignElementsToDestroy) && _existReward && RewardToExit == null;
	}

	public virtual void ExitRoom()
	{
		if ((bool)_srT && !_timerStopped)
		{
			StopTimer();
		}
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
		ReturnPoint.FadeSprite();
		_existReward = false;
		IGameController.IGCInstance.RestartController.TeleportReturnRevive = null;
	}

	private void ReloadChildren()
	{
		_childrenWaves = ElementsDestroy.childCount;
		if (_childrenWaves != 0)
		{
			return;
		}
		_endRoom = true;
		if ((bool)Reward)
		{
			if ((bool)_srT)
			{
				StopTimer();
			}
			Reward.gameObject.SetActive(true);
			SpawnParticle(Reward);
		}
		else if ((bool)_srT)
		{
			StopTimer();
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
			ReturnPoint.FadeSprite();
		}
		else
		{
			ReturnPoint.gameObject.SetActive(true);
			SpawnParticle(ReturnPoint.transform);
		}
	}

	private void UpdateElementsToDestroy()
	{
		if (UseWavesEnemies)
		{
			CheckDestroyWaves();
		}
		if (_haveAssignElementsToDestroy && (_childrenWaves > ElementsDestroy.childCount || ElementsDestroy.childCount == 0))
		{
			ReloadChildren();
		}
	}

	private void Update()
	{
		if (ExitReward())
		{
			ExitRoom();
		}
		if (!_endRoom)
		{
			UpdateElementsToDestroy();
		}
	}

	public virtual void ResetRoomByDead()
	{
		ExitRoom();
	}

	public void StopTimer()
	{
		_timerStopped = true;
		if (_srT != null)
		{
			_srT.StopTimer();
		}
	}

	protected virtual void ActivateTimerRoom()
	{
		_srT = base.gameObject.AddComponent<SecretRoomTimer>();
		_srT.cT = ReturnPoint;
		_srT.TimeRoom = TimeRoom;
	}

	private void ActivateTimer()
	{
		if (UseTime)
		{
			ActivateTimerRoom();
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && _isFirst && other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject)
		{
			IGameController.IGCInstance.RestartController.TeleportReturnRevive = this;
			_isFirst = false;
			ActivateTimer();
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player") && other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject)
		{
			IGameController.IGCInstance.RestartController.ForceZoneUnsafeBySecretRoom = false;
		}
	}
}
