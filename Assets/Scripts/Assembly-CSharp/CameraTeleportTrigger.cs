using DarkTonic.MasterAudio;
using UnityEngine;

public class CameraTeleportTrigger : MonoBehaviour
{
	private CameraTeleport _cameraTeleport;

	private void Start()
	{
		_cameraTeleport = base.transform.parent.GetComponent<CameraTeleport>();
		if (_cameraTeleport == null)
		{
			Debug.LogError("Teleport prefab broken");
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (_cameraTeleport.CanTeleport && GameController.instance != null && GameController.instance.GuiMain != null && !_cameraTeleport._entered && other.CompareTag("Player"))
		{
			DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
			_cameraTeleport._numUses++;
			if (_cameraTeleport.NumUses == CameraTeleportUses.ONCE)
			{
				_cameraTeleport.EnablePortal(false);
			}
			_cameraTeleport._entered = true;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.BOOSTERTAKEN, base.transform.position, base.transform.rotation);
			if (!dragon.IsGrounded)
			{
				dragon.DragonComboController.CheckBonusCombo();
			}
			dragon.DragonInputsController.GetJoystickController().DeactivateCurrentJoystick();
			dragon.DragonInputsController.IgnoreInput = true;
			_cameraTeleport.FadeSprite();
			MasterAudio.PlaySoundAndForget("MPBoosterTeleport");
		}
	}
}
