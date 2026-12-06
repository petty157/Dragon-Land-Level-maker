using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class AngryShooterBehaviorBOSS_T1 : EnemyBehavior
{
	private enum ArmShot
	{
		Left = 0,
		Right = 1
	}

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

	public GameObject AnchorShooterLeft;

	public GameObject AnchorShooterRight;

	public GameObject AnchorShooterCenter;

	private EnemyShooter _shooterLeft;

	private EnemyShooter _shooterRight;

	private EnemyShooter _shooterCenter;

	private int _currentLife;

	private int _shootsCounter;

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
		_armShot = ArmShot.Right;
		_aiming = false;
		_animator.ResetTrigger("Shoot");
		_animator.ResetTrigger("Idle");
		_animator.speed = 2f;
		_currentLife = _baseEnemy.HP;
		EffectAngry();
		GUIMain.Instance.ActivateBoss(_baseEnemy, "ic-enemy-plant");
	}

	private void Update()
	{
		_timeCounter += Time.deltaTime;
		if (_baseEnemy.GetLifePercent() == 1f)
		{
			ShootInterval = 5f;
		}
		else
		{
			ShootInterval = 3f;
		}
		if (_currentLife != _baseEnemy.HP && !_baseEnemy.IsDead())
		{
			_shootsCounter = 0;
			_timeCounter = 0f;
			_currentLife = _baseEnemy.HP;
			StartCoroutine(SpawnShooters());
		}
		if (!_aiming && _timeCounter > ShootInterval && CanAttack())
		{
			_aiming = true;
			if (_shootsCounter % 3 == 2 || _baseEnemy.GetLifePercent() == 1f)
			{
				_armShot = ArmShot.Right;
			}
			else
			{
				_armShot = ArmShot.Left;
			}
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
			_shootsCounter++;
			_timeCounter = 0f;
		}
	}

	private IEnumerator SpawnShooters()
	{
		yield return new WaitForSeconds(1f);
		bool spawned = false;
		if (!_shooterLeft && !spawned)
		{
			string prefabName = "Enemy_Shooter_Tier1";
			prefabName = ResourcesFolderPathHelper.GetFullPath(prefabName, ResourcesFolderPathHelper.ENEMY);
			GameObject gosl = Object.Instantiate(Resources.Load(prefabName), AnchorShooterLeft.transform.position, AnchorShooterLeft.transform.rotation) as GameObject;
			_shooterLeft = gosl.GetComponent<EnemyShooter>();
			_shooterLeft.VisionDistance = 30f;
			_shooterLeft.VisionBlind = 31f;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, AnchorShooterLeft.transform.position + Vector3.up * 0.5f);
			spawned = true;
		}
		if (!_shooterRight && !spawned)
		{
			string prefabName2 = "Enemy_Shooter_Tier1";
			prefabName2 = ResourcesFolderPathHelper.GetFullPath(prefabName2, ResourcesFolderPathHelper.ENEMY);
			GameObject gosr = Object.Instantiate(Resources.Load(prefabName2), AnchorShooterRight.transform.position, AnchorShooterRight.transform.rotation) as GameObject;
			_shooterRight = gosr.GetComponent<EnemyShooter>();
			_shooterRight.VisionDistance = 30f;
			_shooterRight.VisionBlind = 31f;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, AnchorShooterRight.transform.position + Vector3.up * 0.5f);
			spawned = true;
		}
		if (!_shooterCenter && !spawned)
		{
			string prefabName3 = "Enemy_Shooter_Tier2";
			prefabName3 = ResourcesFolderPathHelper.GetFullPath(prefabName3, ResourcesFolderPathHelper.ENEMY);
			GameObject gosr2 = Object.Instantiate(Resources.Load(prefabName3), AnchorShooterCenter.transform.position, AnchorShooterCenter.transform.rotation) as GameObject;
			_shooterCenter = gosr2.GetComponent<EnemyShooter>();
			_shooterCenter.VisionDistance = 30f;
			_shooterCenter.VisionBlind = 31f;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, AnchorShooterCenter.transform.position + Vector3.up * 0.5f);
			spawned = true;
		}
	}

	public override bool CanAttack()
	{
		return Vector3.Angle(base.transform.forward, GetProjectileOrientation()) < 60f && base.CanAttack();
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
		Vector3 projectileOrientation = GetProjectileOrientation();
		GameObject gameObject = Object.Instantiate(Resources.Load(peaPrefabName), GetProjectileSpawnPos(), Quaternion.LookRotation(projectileOrientation)) as GameObject;
		if (_armShot == ArmShot.Left)
		{
			EnemyShooterProjectile component = gameObject.GetComponent<EnemyShooterProjectile>();
			component.Owner = _baseEnemy;
			component.SoundOnExplode = "EFExplosion";
			component.AttackDamage = _baseEnemy.AttackPower;
		}
		else
		{
			projectileOrientation.y = 4f;
			projectileOrientation.Normalize();
			EnemyWalkerBomb component2 = gameObject.GetComponent<EnemyWalkerBomb>();
			component2.TimeExplosion = 5f;
			component2.StartActive = true;
			component2.CanBeKicked = true;
			BouncingEffect bouncingEffect = component2.gameObject.AddComponent<BouncingEffect>();
			Vector3 direction = projectileOrientation * 10f;
			bouncingEffect.Init(direction, -20f, 0.5f, 0.6f);
		}
		MasterAudio.PlaySoundAndForget("GPEnemyShoot");
	}

	private Vector3 GetProjectileSpawnPos()
	{
		if (_armShot == ArmShot.Left)
		{
			return LeftArmSpawner.transform.position;
		}
		return RightArmSpawner.transform.position;
	}

	private Vector3 GetProjectileOrientation()
	{
		Vector3 vector = ((_armShot != ArmShot.Left) ? RightArmSpawner.transform.position : LeftArmSpawner.transform.position);
		return _player.GetDragon().transform.position + Vector3.up * 0.75f - vector;
	}

	private string GetPeaPrefabName()
	{
		if (_armShot == ArmShot.Left)
		{
			return ResourcesFolderPathHelper.GetFullPath("PeaShotBOSS", ResourcesFolderPathHelper.PROJECTILES);
		}
		return ResourcesFolderPathHelper.GetFullPath("Enemy_Walker_Bomb_Tier1", ResourcesFolderPathHelper.PROJECTILES);
	}

	private string GetPeaSmokePrefabName()
	{
		return "Particle smoke pea T2";
	}

	private void OnDestroy()
	{
		if ((bool)GameController.instance)
		{
			if ((bool)_shooterLeft)
			{
				_shooterLeft.InstantDeath();
			}
			if ((bool)_shooterRight)
			{
				_shooterRight.InstantDeath();
			}
			if ((bool)_shooterCenter)
			{
				_shooterCenter.InstantDeath();
			}
		}
	}
}
