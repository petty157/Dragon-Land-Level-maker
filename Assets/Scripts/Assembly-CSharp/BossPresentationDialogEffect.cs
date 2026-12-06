using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class BossPresentationDialogEffect : MonoBehaviour
{
	public IEnemy Boss;

	public GameObject Gate;

	public GameObject CameraDoorPivot;

	public GameObject CameraTrigger;

	public List<EventDelegate> OnBossFocus;

	public List<EventDelegate> OnEndCinematic;

	public GameObject RespawnPlayer;

	private Action _endCinematicCallback;

	private bool _presentationEffectDone;

	private bool _gateEffectDone;

	private DragonCharacterController _dcc;

	private bool _cinematicActive;

	private void Start()
	{
		if (Boss != null && Boss._behaviorController != null)
		{
			Boss._behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
			Boss._behaviorController.BlockAllStates = true;
		}
	}

	private void Update()
	{
		if (Boss == null)
		{
			StartGateEffect();
		}
		if (_cinematicActive && !_dcc.DragonInputsController.IgnoreInput)
		{
			_dcc.DragonInputsController.IgnoreInput = true;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			_dcc = other.GetComponent<DragonCharacterController>();
			if (_dcc.PowerUpDragonController.IsInvincible)
			{
				_dcc.PowerUpDragonController.DisablePassivePowerUp();
			}
			StartPresentationEffect();
		}
	}

	public void SetCallbackEndCinatic(Action callback)
	{
		_endCinematicCallback = callback;
	}

	private void SendFunnelStartCinematic()
	{
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventBossCinematic);
	}

	private void SendFunnelDoorOpened()
	{
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventBossDefeat);
	}

	private IEnumerator OnShowDialog()
	{
		UIController.Instance.ShowTopBlockScreen();
		yield return new WaitForSeconds(0.1f);
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().ChangeAnimationGrounded(true);
		yield return new WaitForSeconds(0.5f);
		UIController.Instance.HideTopBlockScreen();
		GameController.instance.ShowGUIDialogBoss();
		DialogBossController dbC = base.gameObject.AddComponent<DialogBossController>();
		dbC.ScaleBoss = Boss.transform.localScale;
		dbC.EndDialogCallback = delegate
		{
			SharedDataDragon.Instance.CanOpenPopUpPause = true;
			GameController.instance.GuiMain.DisableKinematic(true);
			GameController.instance.HideGUIDialogBoss();
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
			Boss._behaviorController.BlockAllStates = false;
			if ((Boss._behaviorController.ActiveBehavior != null || Boss._behaviorController.PassiveBehavior != null) && Boss._behaviorController.GetBehaviorState() != BehaviorController.BehaviorState.Active)
			{
				Boss.SetAngry(IGameController.IGCInstance.PlayerControllerProxyRef);
			}
			StartFSMBoss component = GetComponent<StartFSMBoss>();
			if ((bool)component)
			{
				component.InitFSMBoss();
			}
			CameraTrigger.gameObject.SetActive(true);
			if ((bool)CameraController.Instance)
			{
				CameraController.Instance.EnabledCamera();
			}
			if ((bool)CameraTrigger.GetComponent<BoxCollider>())
			{
				CameraTrigger.GetComponent<BoxCollider>().enabled = true;
			}
			_cinematicActive = false;
			EventDelegate.Execute(OnEndCinematic);
			if (_endCinematicCallback != null)
			{
				_endCinematicCallback();
			}
		};
	}

	private void StartPresentationEffect()
	{
		if (!_presentationEffectDone)
		{
			SharedDataDragon.Instance.CanOpenPopUpPause = false;
			CameraTrigger.gameObject.SetActive(false);
			if ((bool)CameraController.Instance)
			{
				CameraController.Instance.DisableCamera();
			}
			_presentationEffectDone = true;
			MasterAudio.PlaySoundAndForget("EFBossAppear");
			GameController.instance.GuiMain.EnableKinematic(true);
			if (GameData.Instance.GameMode == GAMEMODE.EPISODE && PrototypeHelper.CanSendFunnelBossLevel())
			{
				SendFunnelStartCinematic();
			}
			StartCoroutine(OnShowDialog());
			MasterAudio.StopAllPlaylists();
		}
	}

	private void StartGateEffect()
	{
		if (_gateEffectDone)
		{
			return;
		}
		if (GameData.Instance.GameMode == GAMEMODE.EPISODE && PrototypeHelper.CanSendFunnelBossLevel())
		{
			SendFunnelDoorOpened();
		}
		_gateEffectDone = true;
		if (CameraDoorPivot != null)
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
			GameController.instance.GuiMain.EnableKinematic();
			CameraTravelSpawner cameraTravelSpawner = Camera.main.gameObject.AddComponent<CameraTravelSpawner>();
			cameraTravelSpawner.EndPoint = CameraDoorPivot.transform.position;
			cameraTravelSpawner.EndRotation = CameraDoorPivot.transform.rotation;
			cameraTravelSpawner.TimeWaiting = 2.5f;
			cameraTravelSpawner.CanApplyShake = false;
			_cinematicActive = true;
			cameraTravelSpawner.OnEndCallback = delegate
			{
				GameController.instance.GuiMain.DisableKinematic();
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
				_cinematicActive = false;
				GUIMain.Instance.ContainerCoins.gameObject.SetActive(true);
			};
		}
		StartCoroutine(StopMusic());
	}

	private IEnumerator StopMusic()
	{
		MasterAudio.FadeAllPlaylistsToVolume(0f, 0.5f);
		yield return new WaitForSeconds(0.5f);
		MasterAudio.StopAllPlaylists();
		MasterAudio.FadeAllPlaylistsToVolume(1f, 0.5f);
	}
}
