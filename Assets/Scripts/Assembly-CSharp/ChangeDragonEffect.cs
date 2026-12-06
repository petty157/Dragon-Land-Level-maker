using UnityEngine;

public class ChangeDragonEffect : MonoBehaviour
{
	[HideInInspector]
	public int IdNewDragon;

	private Vector3 _positionSpawn = Vector3.zero;

	private Quaternion rotation = Quaternion.identity;

	private DragonCharacterController _dCC;

	private void Start()
	{
		_dCC = GameController.instance.PlayerControllerProxyRef.GetDragon();
		UIController.Instance.ShowTopBlockScreen();
		rotation = _dCC.transform.rotation;
		_dCC.DragonInputsController.IgnoreInputInAction = false;
		ChangeDragon();
	}

	private void ChangeDragon()
	{
		_positionSpawn = _dCC.transform.position;
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, _positionSpawn);
		GameController.instance.ChangeDragon(IdNewDragon, _positionSpawn, rotation);
		Object.Destroy(this);
	}
}
