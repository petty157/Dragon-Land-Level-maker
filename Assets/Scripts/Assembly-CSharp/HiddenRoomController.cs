using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class HiddenRoomController : RoomController
{
	public float FadeOutTime = 0.2f;

	public float BlackTime = 0.5f;

	public float FadeInTime = 0.5f;

	private GameObject _returnPoint;

	private int _children;

	private bool _finishRoom;

	private bool _startRoom;

	private void Start()
	{
		_returnPoint = base.transform.Find("Exit Point").gameObject;
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.PUFFS);
		_haveAssignElementsToDestroy = ElementsDestroy != null;
		if ((bool)RewardToExit && _haveAssignElementsToDestroy)
		{
			RewardToExit.gameObject.SetActive(false);
		}
		_existReward = RewardToExit != null;
		if (ElementsDestroy != null)
		{
			TintElementsToDestroy();
		}
		base.gameObject.AddComponent<UnSafeZone>();
	}

	private bool ExitReward()
	{
		return (_endRoom || !_haveAssignElementsToDestroy) && !_existReward;
	}

	public override void ExitRoom()
	{
		if ((bool)_srT && !_timerStopped)
		{
			StopTimer();
		}
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
		Return();
		_endRoom = true;
		_existReward = false;
		_finishRoom = true;
		IGameController.IGCInstance.RestartController.TeleportReturnRevive = null;
	}

	public void Return()
	{
		GameController.instance.JoystickControllerRef.DeactivateCurrentJoystick();
		CameraController.Instance.FadeOut(FadeOutTime, FadeActionAndOut);
	}

	private void FadeActionAndOut()
	{
		StartCoroutine(FadeAction());
	}

	private IEnumerator FadeAction()
	{
		DragonCharacterController dcc = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		dcc.transform.position = _returnPoint.transform.position + Vector3.up * 0.5f;
		dcc.transform.rotation = _returnPoint.transform.rotation;
		yield return new WaitForSeconds(BlackTime);
		CameraController.Instance.FadeIn(FadeInTime, Finished);
	}

	private void Finished()
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, dragon.transform.position, dragon.transform.rotation);
		dragon.DragonInputsController.IgnoreInput = false;
		GameController.instance.JoystickControllerRef.ActivateCurrentJoystick();
		MasterAudio.PlaySoundAndForget("MPBoosterTeleport");
	}

	private void ReloadChildren()
	{
		_children = ElementsDestroy.childCount;
		if (_children != 0)
		{
			return;
		}
		_endRoom = true;
		if ((bool)RewardToExit)
		{
			if ((bool)_srT)
			{
				StopTimer();
			}
			RewardToExit.gameObject.SetActive(true);
			SpawnParticle(RewardToExit);
		}
		else
		{
			if ((bool)_srT)
			{
				StopTimer();
			}
			ExitRoom();
		}
	}

	private void UpdateElementsToDestroy()
	{
		if (_haveAssignElementsToDestroy && (_children > ElementsDestroy.childCount || ElementsDestroy.childCount == 0))
		{
			ReloadChildren();
		}
	}

	private void Update()
	{
		if (!_finishRoom && _startRoom)
		{
			if (RewardToExit == null)
			{
				_existReward = false;
			}
			if (ExitReward())
			{
				ExitRoom();
			}
			if (!_endRoom)
			{
				UpdateElementsToDestroy();
			}
		}
	}

	public override void ResetRoomByDead()
	{
		ExitRoom();
	}

	protected void ActivateTimer()
	{
		if (TimeRoom > 0f)
		{
			ActivateTimerRoom();
		}
	}

	protected override void ActivateTimerRoom()
	{
		_srT = base.gameObject.AddComponent<SecretRoomTimer>();
		_srT.hRC = this;
		_srT.TimeRoom = TimeRoom;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject && _isFirst)
		{
			_isFirst = false;
			IRestartController restartController = IGameController.IGCInstance.RestartController;
			restartController.TeleportReturnRevive = this;
			CameraController.Instance.SaveState();
			restartController.ForceZoneUnsafeBySecretRoom = true;
			_startRoom = true;
			ActivateTimer();
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player") && other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject)
		{
			CameraController.Instance.RestoreCamera();
			IGameController.IGCInstance.RestartController.ForceZoneUnsafeBySecretRoom = false;
		}
	}
}
