using UnityEngine;

public class FireRingTrigger : MonoBehaviour
{
	private const float kThresholdUp = 0.2f;

	private const float kThresholdDown = 1f;

	public int Damage = 20;

	private bool _isInsideDamage;

	private FireRing _fR;

	private float _damageZone = 1f;

	private GameObject _dummyOutside;

	private void Start()
	{
		_fR = GetComponentInParent<FireRing>();
		_damageZone = _fR.DamageZone;
		_dummyOutside = _fR.transform.Find("DummyFireRing").Find("CubeOutside").gameObject;
	}

	private bool IsInsideZoneInHeight()
	{
		float num = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position.y - _dummyOutside.transform.position.y;
		bool flag = false;
		if (num > 0f)
		{
			return Mathf.Abs(num) < 0.2f;
		}
		return Mathf.Abs(num) < 1f;
	}

	private bool IsInsideZoneInPlaneXZ()
	{
		float num = Vector3.Distance(_fR.transform.position, _dummyOutside.transform.position - _dummyOutside.transform.forward * _damageZone);
		float num2 = Vector3.Distance(_fR.transform.position, _dummyOutside.transform.position);
		float num3 = Vector3.Distance(_fR.transform.position, IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position);
		return num3 >= num && num3 <= num2;
	}

	private void Update()
	{
		if (_isInsideDamage && IsInsideZoneInHeight() && IsInsideZoneInPlaneXZ())
		{
			DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
			if (!dragon.GetLifePlayer().Dead && !IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetCollisionController().IsInmune)
			{
				Vector3 position = base.transform.position;
				position.y = dragon.transform.position.y;
				Vector3 vector = dragon.transform.position - position;
				vector.x = 0f;
				dragon.GetCollisionController().HitByTrap(dragon.transform.position - _fR.transform.position, Damage, "FireRingTrigger");
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject && _fR.Phase == FireRing.PhaseRing.THROWING)
		{
			_isInsideDamage = true;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.gameObject == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject)
		{
			_isInsideDamage = false;
		}
	}
}
