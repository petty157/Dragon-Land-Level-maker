using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

public class Asteroid : DamageObject
{
	private const float kRadiusDistanceToHitPlayer = 3f;

	private Vector3 _direction = Vector3.down;

	private float _speed = 0.5f;

	private bool _canDestroyGround = true;

	private bool _addShadow = true;

	private GameObject _shadowObject;

	private GameObject _groundToDestroy;

	private CoreographyMoonBoss.ReleaseGroundCallback _releaseGroundBoss;

	public Rigidbody MyRigidBody;

	public void Init(Vector3 initPoint, Vector3 direction, float speed, bool canDestroyGround, bool addShadow, GameObject shadowObject, CoreographyMoonBoss.ReleaseGroundCallback releaseGroundBoss, GameObject groundToDestroy)
	{
		MyRigidBody.MovePosition(initPoint);
		_direction = direction;
		_speed = speed;
		_canDestroyGround = canDestroyGround;
		_addShadow = addShadow;
		_releaseGroundBoss = releaseGroundBoss;
		_shadowObject = shadowObject;
		_releaseGroundBoss = releaseGroundBoss;
		_groundToDestroy = groundToDestroy;
		Shadow component = GetComponent<Shadow>();
		if (_addShadow && !component)
		{
			base.gameObject.AddComponent<Shadow>();
		}
		else if (_addShadow && (bool)component)
		{
			Object.Destroy(component);
		}
	}

	private void FixedUpdate()
	{
		if (MyRigidBody != null)
		{
			MyRigidBody.MovePosition(base.transform.position + _direction * _speed * Time.deltaTime);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag.Contains("Player"))
		{
			ThrowParticle();
			ReleaseGround();
			other.GetComponent<DragonCharacterController>().GetCollisionController().HitByTrap(other.transform.position - base.transform.position, AttackPower, "FireballTrap");
			Recycle();
		}
		else if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
		{
			ReleaseGround();
			BreakableGround component = other.GetComponent<BreakableGround>();
			if ((bool)component && _canDestroyGround)
			{
				component.DestroyGround();
			}
			DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
			if (Vector3.SqrMagnitude(dragon.transform.position - base.transform.position) < 9f)
			{
				dragon.GetCollisionController().HitByTrap(dragon.transform.position - base.transform.position, AttackPower, "FireballTrap");
			}
			ThrowParticle();
			Recycle();
		}
	}

	private void ReleaseGround()
	{
		if (_releaseGroundBoss != null && _groundToDestroy != null)
		{
			_releaseGroundBoss(_groundToDestroy);
		}
	}

	private void Recycle()
	{
		base.gameObject.SetActive(false);
		base.gameObject.Recycle();
		_shadowObject.SetActive(false);
		_shadowObject.Recycle();
	}

	private void ThrowParticle()
	{
		MasterAudio.PlaySoundAndForget("EFExplosion");
		if (!ScreenResolution.Instance.IsLowResolution)
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION_AIR, base.transform.position, Quaternion.LookRotation(-base.transform.forward));
		}
	}
}
