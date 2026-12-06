using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

public class FireballTrap : DamageObject
{
	private const float kTimeToEnableExplosion = 0.5f;

	[HideInInspector]
	public Vector3 Direction;

	public float Speed = 5f;

	public float RotateSpeed = 10f;

	public float AliveTime = 5f;

	private Rigidbody _rigidbody;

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
		_rigidbody = GetComponent<Rigidbody>();
	}

	private void Update()
	{
		if (!_canExplosion)
		{
			_deltaTimeToEnableExplosion += Time.deltaTime;
			if (_deltaTimeToEnableExplosion >= 0.5f)
			{
				_canExplosion = true;
			}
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
				_rigidbody.MovePosition(_rigidbody.position + Direction * Speed * Time.fixedDeltaTime);
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!_readyToDestroy && !other.isTrigger)
		{
			if (other.CompareTag("Player"))
			{
				other.GetComponent<DragonCharacterController>().GetCollisionController().HitByTrap(other.transform.position - base.transform.position, AttackPower, "FireballTrap");
				DestroyFireball(base.transform.position - other.transform.position);
			}
			else if (other.CompareTag("Enemy") && (bool)other.GetComponent<IEnemy>())
			{
				other.GetComponent<IEnemy>().InstantDeath();
			}
			if (!other.CompareTag("Traps") && _canExplosion)
			{
				DestroyFireball(base.transform.position - other.transform.position);
			}
		}
	}

	public override void OnTriggerStay(Collider other)
	{
	}

	private void DestroyFireball(Vector3 collisionNormal)
	{
		_readyToDestroy = true;
		MasterAudio.PlaySound3DAtVector3AndForget("EFExplosion", base.transform.position);
		if (!ScreenResolution.Instance.IsLowResolution)
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION_AIR, base.transform.position, Quaternion.LookRotation(collisionNormal));
		}
		base.gameObject.Recycle();
	}
}
