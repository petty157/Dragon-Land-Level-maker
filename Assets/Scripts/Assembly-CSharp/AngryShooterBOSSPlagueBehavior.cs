using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class AngryShooterBOSSPlagueBehavior : EnemyBehavior
{
	private enum Coreography
	{
		DISAPPEAR = 0,
		WAIT_BEFORE_SPAWN = 1,
		SPAWN = 2,
		ATTACKING = 3,
		WAIT_AFTER_HIT = 4
	}

	private enum ArmShot
	{
		Left = 0,
		Right = 1
	}

	public Animator Animator;

	public List<GameObject> SpawnPivots;

	public GameObject ShooterPlaguePrefab;

	public float TimeBeforeSplit;

	public float MaxTimeSplitted = 15f;

	private float _timeBeforeDisappearAfterHit = 0.5f;

	private List<IEnemy> _fakeEnemies = new List<IEnemy>();

	private float _timeCounter;

	private Coreography _coreo;

	private bool _spawning;

	private bool _paused;

	private float _spawnTime;

	public GameObject LeftArmSpawner;

	public GameObject RightArmSpawner;

	public float AimTime = 1.5f;

	public float ShootInterval = 2f;

	public float ProjectileSpeed = 5f;

	public float TimeExmplosionPea = 3f;

	private bool _aiming;

	private ArmShot _armShot;

	private bool _firstTimeSplit = true;

	public override Vector3 GetFrameOrientation()
	{
		Vector3 vector = _player.GetDragon().transform.position - base.transform.position;
		vector.y = 0f;
		return vector.normalized;
	}

	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		_player = player;
		_timeCounter = ShootInterval;
		_armShot = (ArmShot)Random.Range(0, 2);
		_aiming = false;
		Animator.ResetTrigger("Shoot");
		Animator.ResetTrigger("Idle");
		GUIMain.Instance.ActivateBoss(_baseEnemy, "ic-enemy-plant");
		DisappearLogic();
	}

	private void SetEnemyVisible(bool visible)
	{
		_baseEnemy.EnemyVisual.SetActive(visible);
		_baseEnemy.HitPlayerCollider.gameObject.SetActive(visible);
		_baseEnemy.HitByPlayerCollider.gameObject.SetActive(visible);
		if ((bool)_baseEnemy.MagnetCollider)
		{
			_baseEnemy.MagnetCollider.gameObject.SetActive(visible);
		}
	}

	public void SetPaused(bool paused)
	{
		_paused = paused;
	}

	public override void TakesDamage(int damage)
	{
		ClearAndDisappear();
	}

	private void ClearAndDisappear()
	{
		foreach (IEnemy fakeEnemy in _fakeEnemies)
		{
			if (fakeEnemy != null)
			{
				fakeEnemy.TakesDamage(1);
			}
		}
		_fakeEnemies.Clear();
		SwitchCoreoState(Coreography.DISAPPEAR);
	}

	private void Update()
	{
		if (!_paused)
		{
			_timeCounter += Time.deltaTime;
			switch (_coreo)
			{
			case Coreography.DISAPPEAR:
				DisappearLogic();
				break;
			case Coreography.WAIT_BEFORE_SPAWN:
				WaitBeforeSpawnLogic();
				break;
			case Coreography.SPAWN:
				SpawnLogic();
				break;
			case Coreography.ATTACKING:
				AttackLogic();
				break;
			case Coreography.WAIT_AFTER_HIT:
				WaitAfterHit();
				break;
			}
		}
	}

	private void DisappearLogic()
	{
		Object.Destroy(Object.Instantiate(Resources.Load("PFX_CartoonSpawn"), base.transform.position + Vector3.up * 0.5f, base.transform.rotation), 3f);
		SetEnemyVisible(false);
		SwitchCoreoState(Coreography.WAIT_BEFORE_SPAWN);
	}

	private void WaitBeforeSpawnLogic()
	{
		if (_timeCounter > TimeBeforeSplit || (_firstTimeSplit && _timeCounter >= 0.5f))
		{
			SwitchCoreoState(Coreography.SPAWN);
			_firstTimeSplit = false;
		}
	}

	private void SpawnLogic()
	{
		if (!_spawning)
		{
			_spawning = true;
			StartCoroutine(SpawnLogicYielding());
			_spawnTime = Time.time;
		}
	}

	private IEnumerator SpawnLogicYielding()
	{
		yield return new WaitForSeconds(0f);
		int numEnemies = 2;
		float hpPerCent = _baseEnemy.GetLifePercent();
		if (hpPerCent <= 1f / 3f)
		{
			numEnemies = 6;
		}
		else if (hpPerCent <= 2f / 3f)
		{
			numEnemies = 4;
		}
		int notPhantom = Random.Range(0, numEnemies);
		for (int i = 0; i < numEnemies; i++)
		{
			if (i == notPhantom)
			{
				base.transform.position = SpawnPivots[i].transform.position;
				base.transform.rotation = SpawnPivots[i].transform.rotation;
				SetEnemyVisible(true);
				Object.Destroy(Object.Instantiate(Resources.Load("PFX_CartoonSpawn"), base.transform.position + Vector3.up * 0.5f, base.transform.rotation), 3f);
				EffectAngry();
			}
			else
			{
				ShooterPlaguePrefab.GetComponent<AngryShooterBehavior>().ShootInterval = ShootInterval + Random.Range(-0.5f, 0.5f);
				Object.Destroy(Object.Instantiate(Resources.Load("PFX_CartoonSpawn"), SpawnPivots[i].transform.position + Vector3.up * 0.5f, SpawnPivots[i].transform.rotation), 3f);
				GameObject phantom = Object.Instantiate(ShooterPlaguePrefab, SpawnPivots[i].transform.position, SpawnPivots[i].transform.rotation) as GameObject;
				phantom.SetActive(true);
				_fakeEnemies.Add(phantom.GetComponent<IEnemy>());
			}
		}
		_spawning = false;
		SwitchCoreoState(Coreography.ATTACKING);
		_timeCounter = ShootInterval;
		_armShot = (ArmShot)Random.Range(0, 2);
		_aiming = false;
		Animator.ResetTrigger("Shoot");
		Animator.ResetTrigger("Idle");
	}

	private void AttackLogic()
	{
		if (Time.time - _spawnTime > MaxTimeSplitted)
		{
			ClearAndDisappear();
		}
		if (!_aiming && _timeCounter > ShootInterval && CanAttack())
		{
			_aiming = true;
			_armShot = (ArmShot)((int)(_armShot + 1) % 2);
			if (_armShot == ArmShot.Left)
			{
				Animator.SetTrigger("AimL");
			}
			else
			{
				Animator.SetTrigger("AimR");
			}
		}
		if (_aiming && _timeCounter > ShootInterval + AimTime && CanAttack())
		{
			_aiming = false;
			Animator.SetTrigger("Shoot");
			ShootProjectile();
			_timeCounter = 0f;
		}
	}

	private void WaitAfterHit()
	{
		if (_timeCounter >= _timeBeforeDisappearAfterHit)
		{
			SwitchCoreoState(Coreography.DISAPPEAR);
		}
	}

	private void SwitchCoreoState(Coreography coreo)
	{
		_coreo = coreo;
		_timeCounter = 0f;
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
		if (_armShot == ArmShot.Left)
		{
			return LeftArmSpawner.transform.position;
		}
		return RightArmSpawner.transform.position;
	}

	private Vector3 GetProjectileOrientation()
	{
		Vector3 vector = _player.GetDragon().transform.position - base.transform.position;
		vector.y = 0f;
		return vector.normalized;
	}

	private string GetPeaPrefabName()
	{
		return ResourcesFolderPathHelper.GetFullPath("PeaShotT1", ResourcesFolderPathHelper.PROJECTILES);
	}

	private string GetPeaSmokePrefabName()
	{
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
