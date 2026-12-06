using DarkTonic.MasterAudio;
using UnityEngine;

public class BombArizonaBoss : DamageObject
{
	public float Speed = 5f;

	public float Accel = 5f;

	private PlaySoundResult _psr;

	private bool _destroyed;

	private void FixedUpdate()
	{
		if (_psr == null)
		{
			_psr = MasterAudio.PlaySound("GPBombFall");
		}
		Speed += Accel * Time.deltaTime;
		GetComponent<Rigidbody>().MovePosition(GetComponent<Rigidbody>().position + Vector3.down * Speed * Time.deltaTime);
	}

	public override void OnTriggerStay(Collider other)
	{
		if (!other.isTrigger && !_destroyed)
		{
			if (other.CompareTag("Player"))
			{
				other.GetComponent<DragonCharacterController>().GetCollisionController().HitByTrap(other.transform.position - base.transform.position, AttackPower, "BombArizonaBoss");
				DestroyBomb(base.transform.position - other.transform.position);
			}
			if (!other.CompareTag("Traps"))
			{
				DestroyBomb(base.transform.position - other.transform.position);
			}
		}
	}

	private void DestroyBomb(Vector3 collisionNormal)
	{
		if (_psr != null)
		{
			_psr.ActingVariation.Stop();
			_psr = null;
		}
		_destroyed = true;
		MasterAudio.PlaySound3DAtVector3AndForget("EFExplosion", base.transform.position);
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION_AIR, base.transform.position, Quaternion.LookRotation(collisionNormal));
		Object.Destroy(base.gameObject);
	}
}
