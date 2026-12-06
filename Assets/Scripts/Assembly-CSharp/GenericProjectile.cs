using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

public class GenericProjectile : DamageObject
{
	public delegate void RemoveProjectile(GenericProjectile projectile);

	[HideInInspector]
	public Vector3 Direction;

	public float Speed = 5f;

	public Vector3 EulerRotation = Vector3.up;

	public float AliveTime = 5f;

	public float TimeToExplosion = 0.5f;

	public GameObject MeshToRotate;

	public float DelayToAppearShadow = 0.05f;

	public bool Explosion = true;

	public TypeExplosion typeExplosion;

	private Rigidbody _rigidbody;

	private RemoveProjectile _callbackFinish;

	private float _timeAliveCounter;

	private bool _readyToDestroy;

	private bool _canExplosion;

	private float _deltaTimeToEnableExplosion;

	private void OnEnable()
	{
		_readyToDestroy = false;
		_canExplosion = false;
		_timeAliveCounter = 0f;
		_deltaTimeToEnableExplosion = 0f;
		if (_rigidbody == null)
		{
			_rigidbody = GetComponent<Rigidbody>();
		}
	}

	public void SetPosition(Quaternion rotation, Vector3 position)
	{
		if (!_rigidbody)
		{
			_rigidbody = GetComponent<Rigidbody>();
		}
		_rigidbody.MovePosition(position);
		_rigidbody.MoveRotation(rotation);
	}

	private void Update()
	{
		if (!_canExplosion)
		{
			_deltaTimeToEnableExplosion += Time.deltaTime;
			if (_deltaTimeToEnableExplosion >= TimeToExplosion)
			{
				_canExplosion = true;
			}
		}
		if ((bool)MeshToRotate)
		{
			MeshToRotate.transform.Rotate(Time.deltaTime * EulerRotation);
		}
	}

	private void FixedUpdate()
	{
		if (!_readyToDestroy)
		{
			_timeAliveCounter += Time.deltaTime;
			if (_timeAliveCounter >= AliveTime)
			{
				DestroyFireball(Vector3.up);
			}
			else
			{
				_rigidbody.MovePosition(_rigidbody.position + Direction * Speed * Time.deltaTime);
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (_readyToDestroy || other.isTrigger || !_canExplosion)
		{
			return;
		}
		if (other.CompareTag("Player"))
		{
			other.GetComponent<DragonCharacterController>().GetCollisionController().HitByTrap(other.transform.position - base.transform.position, AttackPower, "FireballTrap");
		}
		else if (other.CompareTag("Enemy"))
		{
			IEnemy component = other.GetComponent<IEnemy>();
			if ((bool)component && component.Tier != IEnemy.EnemyTier.TBOSS)
			{
				component.InstantDeath();
			}
		}
		if (!other.CompareTag("Traps"))
		{
			DestroyFireball(base.transform.position - other.transform.position);
		}
	}

	public void SetCallbackFinish(RemoveProjectile callbackFinish)
	{
		_callbackFinish = callbackFinish;
	}

	public override void OnTriggerStay(Collider other)
	{
	}

	private void SelectSoundExplosion()
	{
		switch (typeExplosion)
		{
		case TypeExplosion.CANNON:
			MasterAudio.PlaySound3DAtVector3AndForget("EFExplosion", base.transform.position);
			break;
		case TypeExplosion.SHURIKEN:
			MasterAudio.PlaySound3DAtVector3AndForget("GPEShuriknImpact", base.transform.position);
			break;
		}
	}

	private void DestroyFireball(Vector3 collisionNormal)
	{
		_readyToDestroy = true;
		if (!ScreenResolution.Instance.IsLowResolution && Explosion)
		{
			ThrowParticleExplosion(collisionNormal);
		}
		SelectSoundExplosion();
		if (_callbackFinish != null)
		{
			_callbackFinish(this);
		}
		else
		{
			base.gameObject.Recycle();
		}
	}

	private void ThrowParticleExplosion(Vector3 collisionNormal)
	{
		switch (typeExplosion)
		{
		case TypeExplosion.CANNON:
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION_AIR, base.transform.position, Quaternion.LookRotation(collisionNormal));
			break;
		}
	}
}
