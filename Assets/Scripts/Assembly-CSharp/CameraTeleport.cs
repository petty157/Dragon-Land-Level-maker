using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class CameraTeleport : MonoBehaviour
{
	public CameraTeleportEffect CameraTeleportEffect;

	public bool CanTeleport = true;

	public float FadeSpeed = 0.2f;

	public float TimeInFade = 0.5f;

	public CameraTeleportUses NumUses = CameraTeleportUses.INFINITE;

	public bool FadeUsingMentor;

	public bool UseTimeSecretRoom;

	public bool NeedSavePosition;

	public bool GoToSecretRoom;

	private Transform _dumyPortal;

	private Transform _dumyPlayer;

	private Transform _dummyCamera;

	[HideInInspector]
	public bool _entered;

	[HideInInspector]
	public int _numUses;

	private void Awake()
	{
		for (int i = 0; i < base.transform.childCount; i++)
		{
			if (base.transform.GetChild(i).name.Contains("portal"))
			{
				_dumyPortal = base.transform.GetChild(i);
			}
			else if (base.transform.GetChild(i).name.Contains("destination"))
			{
				_dumyPlayer = base.transform.GetChild(i);
			}
			else if (base.transform.GetChild(i).name.Contains("Orientation"))
			{
				_dummyCamera = base.transform.GetChild(i);
			}
		}
	}

	public void EnablePortal(bool enable)
	{
		_dumyPortal.gameObject.SetActive(enable);
	}

	public void FadeSprite()
	{
		CameraController.Instance.FadeOut(FadeSpeed, FadeActionAndOut);
	}

	private void FadeActionAndOut()
	{
		if (!base.gameObject.activeSelf)
		{
			base.gameObject.SetActive(true);
		}
		StartCoroutine(FadeAction());
	}

	private IEnumerator FadeAction()
	{
		DragonCharacterController dcc = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		if (NeedSavePosition)
		{
			CameraController.Instance.SaveState();
			IGameController.IGCInstance.RestartController.ForceZoneUnsafeBySecretRoom = true;
		}
		CameraController.Instance.RestoreFov();
		CameraController.Instance.MoveCamera(_dummyCamera);
		dcc.transform.position = _dumyPlayer.position + Vector3.up * 0.5f;
		dcc.transform.rotation = _dumyPlayer.rotation;
		yield return new WaitForSeconds(0.1f);
		if (!NeedSavePosition && !GoToSecretRoom)
		{
			CameraController.Instance.RestoreCamera();
			IGameController.IGCInstance.RestartController.ForceZoneUnsafeBySecretRoom = false;
		}
		yield return new WaitForSeconds(TimeInFade - 0.1f);
		CameraController.Instance.FadeIn(FadeSpeed, Finished);
	}

	private void Finished()
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		dragon.DragonInputsController.GetJoystickController().ActivateCurrentJoystick();
		CameraTeleportEffect cameraTeleportEffect = CameraTeleportEffect;
		if (cameraTeleportEffect == CameraTeleportEffect.SHOW_DIRECTLY_WITH_EFFECT)
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, dragon.transform.position, dragon.transform.rotation);
		}
		dragon.DragonInputsController.IgnoreInput = false;
		MasterAudio.PlaySoundAndForget("MPBoosterTeleport");
		_entered = false;
	}
}
