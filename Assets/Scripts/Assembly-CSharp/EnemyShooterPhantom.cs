using UnityEngine;

public class EnemyShooterPhantom : EnemyShooter
{
	public override void TakesDamage(ProxyPlayer damager, Hit hitType, int damage)
	{
		Death();
	}

	public override void TakesDamage(int damage)
	{
		Death();
	}

	protected override void Death()
	{
		if (_player != null)
		{
			_player.GetDragon().DragonMovementController.RemoveMagnet(MagnetCollider);
		}
		Object.Destroy(Object.Instantiate(Resources.Load("PFX_CartoonSpawn_dark"), base.transform.position + Vector3.up * 0.5f, base.transform.rotation), 3f);
		Object.Destroy(base.gameObject);
	}

	public override bool ShouldJumpAfterHit()
	{
		return false;
	}
}
