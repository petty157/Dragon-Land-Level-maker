using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class BossPresentationEffect : MonoBehaviour
{
	public IEnemy Boss;

	public GameObject Gate;

	public GameObject CameraBossPivot;

	public GameObject CameraDoorPivot;

	public GameObject CameraTrigger;

	public List<EventDelegate> OnBossFocus;

	public List<EventDelegate> OnEndCinematic;

	private bool _presentationEffectDone;

	private bool _gateEffectDone;

	private DragonCharacterController _dcc;

	private bool _cinematicActive;

	private void Start()
	{
		Boss._behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
		Boss._behaviorController.BlockAllStates = true;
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

	private void SendFunnelStartCinematic()
	{
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventBossCinematic);
	}

	private void SendFunnelDoorOpened()
	{
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventBossDefeat);
	}

	private void StartPresentationEffect()
	{
		if (_presentationEffectDone)
		{
			return;
		}
		if (!CameraController.Instance)
		{
			CameraTrigger.gameObject.SetActive(false);
		}
		_presentationEffectDone = true;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
		GameController.instance.GuiMain.EnableKinematic();
		CameraTravelSpawner cameraTravelSpawner = Camera.main.gameObject.AddComponent<CameraTravelSpawner>();
		if (PrototypeHelper.CanSendFunnelBossLevel())
		{
			SendFunnelStartCinematic();
		}
		cameraTravelSpawner.EndPoint = CameraBossPivot.transform.position;
		cameraTravelSpawner.EndRotation = CameraBossPivot.transform.rotation;
		cameraTravelSpawner.CanApplyShake = false;
		_cinematicActive = true;
		MasterAudio.PlaySoundAndForget("EFBossAppear");
		cameraTravelSpawner.OnWaitCallback = delegate
		{
			EventDelegate.Execute(OnBossFocus);
		};
		cameraTravelSpawner.OnEndCallback = delegate
		{
			GameController.instance.GuiMain.DisableKinematic();
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
			Boss._behaviorController.BlockAllStates = false;
			if (Boss._behaviorController.GetBehaviorState() != BehaviorController.BehaviorState.Active)
			{
				Boss.SetAngry(IGameController.IGCInstance.PlayerControllerProxyRef);
			}
			if (!CameraController.Instance)
			{
				CameraTrigger.gameObject.SetActive(true);
			}
			if ((bool)CameraTrigger.GetComponent<BoxCollider>())
			{
				CameraTrigger.GetComponent<BoxCollider>().enabled = true;
			}
			_cinematicActive = false;
			EventDelegate.Execute(OnEndCinematic);
		};
	}

	private void StartGateEffect()
	{
		if (_gateEffectDone)
		{
			return;
		}
		if (GameData.Instance.GameMode == GAMEMODE.EPISODE && UserState.Instance.CurrentLevel == 10)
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
