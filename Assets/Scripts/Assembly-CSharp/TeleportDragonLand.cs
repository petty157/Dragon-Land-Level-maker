using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class TeleportDragonLand : MonoBehaviour
{
	[Tooltip("If Num Uses is 0 , the use is infinite")]
	public int NumUses;

	public float FadeOutTime = 0.2f;

	public float BlackTime = 0.5f;

	public float FadeInTime = 0.2f;

	private Transform _dumyPortal;

	private Transform _dumyPlayer;

	private int _currentUses;

	private void Awake()
	{
		for (int i = 0; i < base.transform.childCount; i++)
		{
			if (base.transform.GetChild(i).name.Contains("Teleport Origin"))
			{
				_dumyPortal = base.transform.GetChild(i);
			}
			else if (base.transform.GetChild(i).name.Contains("Teleport Goal"))
			{
				_dumyPlayer = base.transform.GetChild(i);
			}
		}
	}

	public void EnablePortal(bool enable)
	{
		_dumyPortal.gameObject.SetActive(enable);
	}

	public void FadeSprite()
	{
		CameraController.Instance.FadeOut(FadeOutTime, FadeActionAndOut);
	}

	public void CheckUsesTeleport()
	{
		_currentUses++;
		if (NumUses == _currentUses)
		{
			EnablePortal(false);
		}
	}

	private void FadeActionAndOut()
	{
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonInputsController.GetJoystickController().DeactivateCurrentJoystick();
		if (!base.gameObject.activeSelf)
		{
			base.gameObject.SetActive(true);
		}
		StartCoroutine(FadeAction());
	}

	private IEnumerator FadeAction()
	{
		DragonCharacterController dcc = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		dcc.transform.position = _dumyPlayer.position + Vector3.up * 0.5f;
		dcc.transform.rotation = _dumyPlayer.rotation;
		yield return new WaitForSeconds(BlackTime);
		CameraController.Instance.FadeIn(FadeInTime, Finished);
	}

	private void Finished()
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, dragon.transform.position, dragon.transform.rotation);
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonInputsController.GetJoystickController().ActivateCurrentJoystick();
		dragon.DragonInputsController.IgnoreInput = false;
		MasterAudio.PlaySoundAndForget("MPBoosterTeleport");
	}
}
