using UnityEngine;

public class TentacleCollision : DamageObject
{
	private Tentacle.CanAttack _canAttack;

	public override void Start()
	{
		Type = ObstacleType.TENTACLE;
		base.Start();
	}

	public void SetCallback(Tentacle.CanAttack callback)
	{
		_canAttack = callback;
	}

	public override void OnTriggerStay(Collider other)
	{
		if (_canAttack == null || _canAttack())
		{
			base.OnTriggerStay(other);
		}
	}
}
