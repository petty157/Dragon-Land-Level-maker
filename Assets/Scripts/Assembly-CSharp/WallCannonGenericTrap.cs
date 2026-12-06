using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

public class WallCannonGenericTrap : ActivationBaseItem
{
	private enum PhaseShoot
	{
		INITIAL_DELAY = 0,
		SHOOT_CHARGE = 1,
		SHOOT = 2,
		TIME_BETWEEN_SHOOTS = 3,
		TIME_SHOOT = 4
	}

	private const float kTimeCharge = 0.5f;

	private const float kScaleFactor = 1.2f;

	[Tooltip("The delay to start spawning cannon balls (this will only be for the first one, after that it's ignored)")]
	public float InitialDelay;

	[Tooltip("The number of balls thrown by bursts (burst of 1 balls, burst of 3 balls, burst of 5 balls...")]
	public int BurstShots = 1;

	[Tooltip("The time between bursts (ex: burst of 3 balls and wait 3 secs)")]
	public float BurstTime = 5f;

	[Tooltip("The time between the balls in the bursts (ex: burst of 3 balls and 1 sec between balls) WARNING: Allways add 0.5 per ball shoot, since there is a particle effect needed to be shown!")]
	public float BurstShotTime = 0.5f;

	[Tooltip(" [ Optional ] Trigger that enabled and disabled the throwed")]
	public TriggerActivationGamePlayElements Trigger;

	public string NameObjectToShoot = "CannonBall";

	[Tooltip("The scale of the ball")]
	public float ScaleObjectToShoot = 1f;

	public float SpeedObjectToShoot = 7f;

	public float ObjectToShootLifeTime = 5f;

	[Tooltip("The number of every X frames that the shadow of the projectile will be updated")]
	public int BallShadowUpdateFrameRate = 30;

	private int _numThrowsByBurst;

	private float _deltaTime;

	protected GameObject Ball;

	protected GameObject SpawnerAnchor;

	private PhaseShoot _phaseShoot;

	public override void ActivateItem()
	{
		_deltaTime = 0f;
		_numThrowsByBurst = 0;
		_phaseShoot = PhaseShoot.INITIAL_DELAY;
		base.ActivateItem();
	}

	public override void DeactivateItem()
	{
		base.DeactivateItem();
	}

	private void Start()
	{
		InitCannon();
	}

	protected virtual void Init()
	{
		SpawnerAnchor = base.transform.Find("FireballSpawner").gameObject;
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.WALL_CANNONS);
		Ball = Resources.Load(ResourcesFolderPathHelper.GetFullPath(NameObjectToShoot, ResourcesFolderPathHelper.PROJECTILES)) as GameObject;
		Ball.CreatePool(1);
	}

	private void InitCannon()
	{
		Init();
		if ((bool)Trigger)
		{
			Trigger.AddActivateItem(this);
		}
		else
		{
			ActivateItem();
		}
	}

	private void OnEnable()
	{
		_deltaTime = 0f;
		_numThrowsByBurst = 0;
		_phaseShoot = PhaseShoot.INITIAL_DELAY;
	}

	private void Update()
	{
		if (_isEnabled)
		{
			UpdateState();
		}
	}

	protected void UpdateState()
	{
		switch (_phaseShoot)
		{
		case PhaseShoot.INITIAL_DELAY:
			UpdateStateInitialDelay();
			break;
		case PhaseShoot.SHOOT_CHARGE:
			UpdateStateShootCharge();
			break;
		case PhaseShoot.SHOOT:
			UpdateStateShoot();
			break;
		case PhaseShoot.TIME_BETWEEN_SHOOTS:
			UpdateStateTimeBetweenShoots();
			break;
		case PhaseShoot.TIME_SHOOT:
			UpdateStateTimeShoot();
			break;
		}
	}

	private void UpdateStateInitialDelay()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= InitialDelay)
		{
			_deltaTime = 0f;
			_phaseShoot = PhaseShoot.SHOOT_CHARGE;
		}
	}

	private void UpdateStateShootCharge()
	{
		if (_deltaTime == 0f)
		{
			ChargeParticles();
		}
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= 0.5f)
		{
			_deltaTime = 0f;
			_phaseShoot = PhaseShoot.SHOOT;
		}
	}

	private void UpdateStateShoot()
	{
		Shoot();
		_deltaTime = 0f;
		if (_numThrowsByBurst == BurstShots)
		{
			_numThrowsByBurst = 0;
			_phaseShoot = PhaseShoot.TIME_SHOOT;
		}
		else
		{
			_phaseShoot = PhaseShoot.TIME_BETWEEN_SHOOTS;
		}
	}

	private void UpdateStateTimeBetweenShoots()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= BurstShotTime)
		{
			_deltaTime = 0f;
			_phaseShoot = PhaseShoot.SHOOT_CHARGE;
		}
	}

	private void UpdateStateTimeShoot()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= BurstTime)
		{
			_deltaTime = 0f;
			_phaseShoot = PhaseShoot.SHOOT_CHARGE;
		}
	}

	private void Shoot()
	{
		_numThrowsByBurst++;
		SpawnFireball();
	}

	private void ChargeParticles()
	{
		if (SpawnerAnchor != null)
		{
			Vector3 position = SpawnerAnchor.transform.position;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.CANNON_WALL_SHOT, position, Quaternion.LookRotation(SpawnerAnchor.transform.forward));
			MasterAudio.PlaySound3DAtVector3AndForget("GPElementWallCannon", base.transform.position);
		}
	}

	protected virtual void SpawnFireball()
	{
		if (SpawnerAnchor != null)
		{
			GameObject gameObject = Ball.Spawn(SpawnerAnchor.transform.position);
			if ((bool)gameObject.GetComponent<FireballTrap>())
			{
				FireballTrap component = gameObject.GetComponent<FireballTrap>();
				component.transform.rotation = Quaternion.LookRotation(SpawnerAnchor.transform.forward);
				component.Direction = SpawnerAnchor.transform.forward;
				gameObject.transform.localScale = Vector3.one * 1.2f * ScaleObjectToShoot;
				component.Speed = SpeedObjectToShoot;
				component.AliveTime = ObjectToShootLifeTime;
			}
			Shadow component2 = gameObject.GetComponent<Shadow>();
			if ((bool)component2)
			{
				component2.UpdateEveryFrames = BallShadowUpdateFrameRate;
			}
		}
	}
}
