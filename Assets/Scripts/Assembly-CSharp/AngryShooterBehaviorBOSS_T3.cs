using DarkTonic.MasterAudio;
using UnityEngine;

public class AngryShooterBehaviorBOSS_T3 : EnemyBehavior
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
		_animator.speed = 2f;
		_currentLife = _baseEnemy.HP;
		EffectAngry();
		GUIMain.Instance.LifeBoss.gameObject.SetActive(true);
		GUIMain.Instance.ContainerCoins.gameObject.SetActive(false);
		GUIMain.Instance.LifeBoss.SetBossEnemy(_baseEnemy);
		GUIMain.Instance.LifeBoss.Reload();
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
		if (_currentLife != _baseEnemy.HP && !_baseEnemy.IsDead())
		{
			_currentLife = _baseEnemy.HP;
			SpawnShooters();
		}
	}

	private void SpawnShooters()
	{
		if (!_shooterLeft)
		{
			string namePrefab = "Enemy_Shooter_Tier1";
			namePrefab = ResourcesFolderPathHelper.GetFullPath(namePrefab, ResourcesFolderPathHelper.ENEMY);
			GameObject gameObject = Object.Instantiate(Resources.Load(namePrefab), AnchorShooterLeft.transform.position, AnchorShooterLeft.transform.rotation) as GameObject;
			_shooterLeft = gameObject.GetComponent<EnemyShooter>();
			_shooterLeft.VisionDistance = 30f;
			_shooterLeft.VisionBlind = 31f;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, AnchorShooterLeft.transform.position + Vector3.up * 0.5f);
		}
		else if (!_shooterRight)
		{
			string namePrefab2 = "Enemy_Shooter_Tier1";
			namePrefab2 = ResourcesFolderPathHelper.GetFullPath(namePrefab2, ResourcesFolderPathHelper.ENEMY);
			GameObject gameObject2 = Object.Instantiate(Resources.Load(namePrefab2), AnchorShooterRight.transform.position, AnchorShooterRight.transform.rotation) as GameObject;
			_shooterRight = gameObject2.GetComponent<EnemyShooter>();
			_shooterRight.VisionDistance = 30f;
			_shooterRight.VisionBlind = 31f;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, AnchorShooterRight.transform.position + Vector3.up * 0.5f);
		}
		else if (!_shooterCenter)
		{
			string namePrefab3 = "Enemy_Shooter_Tier1";
			namePrefab3 = ResourcesFolderPathHelper.GetFullPath(namePrefab3, ResourcesFolderPathHelper.ENEMY);
			GameObject gameObject3 = Object.Instantiate(Resources.Load(namePrefab3), AnchorShooterCenter.transform.position, AnchorShooterCenter.transform.rotation) as GameObject;
			_shooterCenter = gameObject3.GetComponent<EnemyShooter>();
			_shooterCenter.VisionDistance = 30f;
			_shooterCenter.VisionBlind = 31f;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, AnchorShooterCenter.transform.position + Vector3.up * 0.5f);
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
		projectileOrientation.y = 0f;
		GameObject gameObject = Object.Instantiate(Resources.Load(peaPrefabName), GetProjectileSpawnPos(), Quaternion.LookRotation(projectileOrientation)) as GameObject;
		IEnemy component = gameObject.GetComponent<IEnemy>();
		MasterAudio.PlaySoundAndForget("GPEnemyShoot");
		BouncingEffect bouncingEffect = component.gameObject.AddComponent<BouncingEffect>();
		bouncingEffect.Init(GetProjectileOrientation() * Vector3.Distance(base.transform.position, _player.GetDragon().transform.position) * 1f, -20f, 0.3f, 0.6f);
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
		Vector3 vector2 = _player.GetDragon().transform.position + Vector3.up * 0.75f - vector;
		vector2.y = 4f;
		return vector2.normalized;
	}

	private string GetPeaPrefabName()
	{
		return ResourcesFolderPathHelper.GetFullPath("Enemy_Walker_Bomb_Tier1_BOSS", ResourcesFolderPathHelper.PROJECTILES);
	}

	private string GetPeaSmokePrefabName()
	{
		return "Particle smoke pea T2";
	}

	private void OnDestroy()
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
