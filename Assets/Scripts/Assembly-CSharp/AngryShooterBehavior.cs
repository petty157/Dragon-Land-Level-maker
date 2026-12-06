using DarkTonic.MasterAudio;
using UnityEngine;

public class AngryShooterBehavior : EnemyBehavior
{
	private enum ArmShot
	{
		Left = 0,
		Right = 1
	}

	public IEnemy.EnemyTier Tier;

	public GameObject LeftArmSpawner;

	public GameObject RightArmSpawner;

	public float AimTime = 1.5f;

	public float ShootInterval = 2f;

	public float ProjectileSpeed = 5f;

	public float TimeExmplosionPea = 3f;

	private float _timeCounter;

	private bool _aiming;

	private ArmShot _armShot;

	private Animator _animator;

	public override Vector3 GetFrameOrientation()
	{
		Vector3 vector = _player.GetDragon().transform.position - base.transform.position;
		vector.y = 0f;
		return vector.normalized;
	}

	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		_animator = GetComponentInChildren<Animator>();
		_player = player;
		_timeCounter = ShootInterval;
		_armShot = (ArmShot)Random.Range(0, 2);
		_aiming = false;
		_animator.ResetTrigger("Shoot");
		_animator.ResetTrigger("Idle");
		EffectAngry();
	}

	private void Update()
	{
		_timeCounter += Time.deltaTime;
		if (!_aiming && _timeCounter > ShootInterval && CanAttack())
		{
			_aiming = true;
			_armShot = (ArmShot)((int)(_armShot + 1) % 2);
			if (_armShot == ArmShot.Left)
			{
				_animator.SetTrigger("AimL");
			}
			else
			{
				_animator.SetTrigger("AimR");
			}
		}
		if (_aiming && _timeCounter > ShootInterval + AimTime && CanAttack())
		{
			_aiming = false;
			_animator.SetTrigger("Shoot");
			ShootProjectile();
			_timeCounter = 0f;
		}
	}

	private void FixedUpdate()
	{
		PerformBaseExternalMotion();
	}

	private void EffectAngry()
	{
		MasterAudio.PlaySoundAndForget("GPEnemyAlert");
	}

	private void ShootProjectile()
	{
		string peaPrefabName = GetPeaPrefabName();
		string peaSmokePrefabName = GetPeaSmokePrefabName();
		Object.Destroy(Object.Instantiate(Resources.Load(peaSmokePrefabName), GetProjectileSpawnPos(), Quaternion.LookRotation(GetProjectileOrientation())) as GameObject, 2f);
		GameObject gameObject = Object.Instantiate(Resources.Load(peaPrefabName), GetProjectileSpawnPos(), Quaternion.LookRotation(GetProjectileOrientation())) as GameObject;
		EnemyShooterProjectile component = gameObject.GetComponent<EnemyShooterProjectile>();
		Object.Destroy(gameObject, TimeExmplosionPea);
		component.Owner = GetComponent<IEnemy>();
		component.ProjectileSpeed = ProjectileSpeed;
		component.AttackDamage = _baseEnemy.AttackPower;
		MasterAudio.PlaySoundAndForget("GPEnemyShoot");
	}

	private Vector3 GetProjectileSpawnPos()
	{
		Vector3 zero = Vector3.zero;
		if (_armShot == ArmShot.Left)
		{
			if (LeftArmSpawner != null)
			{
				return LeftArmSpawner.transform.position;
			}
			return base.transform.position;
		}
		if (RightArmSpawner != null)
		{
			return RightArmSpawner.transform.position;
		}
		return base.transform.position;
	}

	private Vector3 GetProjectileOrientation()
	{
		Vector3 vector = _player.GetDragon().transform.position - base.transform.position;
		vector.y = 0f;
		return vector.normalized;
	}

	private string GetPeaPrefabName()
	{
		if (Tier == IEnemy.EnemyTier.T1)
		{
			return ResourcesFolderPathHelper.GetFullPath("PeaShotT1", ResourcesFolderPathHelper.PROJECTILES);
		}
		if (Tier == IEnemy.EnemyTier.T2)
		{
			return ResourcesFolderPathHelper.GetFullPath("PeaShotT2", ResourcesFolderPathHelper.PROJECTILES);
		}
		return ResourcesFolderPathHelper.GetFullPath("PeaShotT1", ResourcesFolderPathHelper.PROJECTILES);
	}

	private string GetPeaSmokePrefabName()
	{
		if (Tier == IEnemy.EnemyTier.T1)
		{
			return "Particle smoke pea T1";
		}
		if (Tier == IEnemy.EnemyTier.T2)
		{
			return "Particle smoke pea T2";
		}
		return "Particle smoke pea T1";
	}

	private void OnDrawGizmos()
	{
		Vector3 vector = base.transform.position + Vector3.up * 0.5f;
		Vector3 forward = base.transform.forward;
		Gizmos.color = new Color(1f, 0f, 0f);
		Gizmos.DrawRay(vector, forward * TimeExmplosionPea * ProjectileSpeed);
	}
}
