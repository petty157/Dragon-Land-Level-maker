using DarkTonic.MasterAudio;
using UnityEngine;

public class TeleportTrigger : MonoBehaviour
{
	private TeleportDragonLand _teleport;

	private void Start()
	{
		_teleport = base.transform.parent.GetComponent<TeleportDragonLand>();
		if (_teleport == null)
		{
			Debug.LogError("Teleport prefab broken");
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (GameController.instance != null && GameController.instance.GuiMain != null && other.tag == "Player")
		{
			DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
			_teleport.CheckUsesTeleport();
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.BOOSTERTAKEN, base.transform.position, base.transform.rotation);
			if (!dragon.IsGrounded)
			{
				dragon.DragonComboController.CheckBonusCombo();
			}
			dragon.DragonInputsController.IgnoreInput = true;
			_teleport.FadeSprite();
			MasterAudio.PlaySoundAndForget("MPBoosterTeleport");
		}
	}
}
