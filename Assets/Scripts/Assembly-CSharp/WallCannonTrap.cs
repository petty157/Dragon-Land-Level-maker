using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

public class WallCannonTrap : MonoBehaviour
{
	private enum Phase
	{
		DELAY = 0,
		SHOOT_PARTICLES = 1,
		WAIT_SHOOT_BALL = 2,
		THROW_BALL = 3
	}

	private const float kMaxTimeWaiting = 0.5f;

	private const float kSizeBall = 1.2f;

	[Tooltip("The anchor point where the projectiles are gonna be spawned from")]
	public GameObject SpawnerAnchor;

	[Tooltip("The delay to start spawning projectiles (only be for the first one)")]
	public float DelayFirst = 3f;

	[Tooltip("The number of projectiles thrown by bursts")]
	public int NumThrowsByBurst = 1;

	[Tooltip("The time between last shot and next initial shot")]
	public float TimeBetweenBurst = 3f;

	[Tooltip("The time between the projectiles in the bursts (MINIMUM 0,5s)")]
	public float TimeBetweenBallsInBurst = 0.5f;

	[Tooltip("The scale of the projectile")]
	public float CannonBallScale = 1f;

	private int _numThrowsByBurst;

	protected GameObject Ball;

	public string NameObjectToShoot = "CannonBall";

	[Tooltip("The number of every X frames that the shadow of the projectile will be updated")]
	public int BallShadowUpdateFrameRate = 30;

	[Tooltip("Max Time before explosion")]
	public float LifeTime = 5f;

	[Tooltip("Speed of projectile")]
	public float Speed = 5f;

	private float _deltaTime;

	private float _maxTimeWaiting;

	private Phase _newState;

	private Phase _currentState;

	private void Start()
	{
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.WALL_CANNONS);
		Init();
	}

	protected virtual void Init()
	{
		Ball = Resources.Load(ResourcesFolderPathHelper.GetFullPath(NameObjectToShoot, ResourcesFolderPathHelper.PROJECTILES)) as GameObject;
		Ball.CreatePool(1);
	}

	private void CheckStateDelay()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= DelayFirst)
		{
			_newState = Phase.THROW_BALL;
			_currentState = Phase.SHOOT_PARTICLES;
		}
	}

	private void ShootParticles()
	{
		ChargeParticles();
		_deltaTime = 0f;
		_currentState = Phase.WAIT_SHOOT_BALL;
		_newState = Phase.THROW_BALL;
		_maxTimeWaiting = 0.5f;
	}

	private void CheckWaitingState()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= _maxTimeWaiting)
		{
			_currentState = _newState;
			_deltaTime = 0f;
		}
	}

	private void ShootBall()
	{
		_numThrowsByBurst++;
		SpawnFireball();
		_deltaTime = 0f;
		_currentState = Phase.WAIT_SHOOT_BALL;
		if (_numThrowsByBurst % NumThrowsByBurst == 0)
		{
			_newState = Phase.SHOOT_PARTICLES;
			_maxTimeWaiting = Mathf.Max(TimeBetweenBurst - 0.5f, 0f);
		}
		else if (TimeBetweenBallsInBurst < 0.5f)
		{
			_newState = Phase.THROW_BALL;
			_maxTimeWaiting = TimeBetweenBallsInBurst;
		}
		else
		{
			_newState = Phase.SHOOT_PARTICLES;
			_maxTimeWaiting = Mathf.Max(TimeBetweenBallsInBurst - 0.5f, 0f);
		}
	}

	protected void CheckState()
	{
		switch (_currentState)
		{
		case Phase.DELAY:
			CheckStateDelay();
			break;
		case Phase.SHOOT_PARTICLES:
			ShootParticles();
			break;
		case Phase.THROW_BALL:
			ShootBall();
			break;
		case Phase.WAIT_SHOOT_BALL:
			CheckWaitingState();
			break;
		}
	}

	private void ChargeParticles()
	{
		if (SpawnerAnchor != null)
		{
			Vector3 position = SpawnerAnchor.transform.position;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.CANNON_WALL_SHOT, position, Quaternion.LookRotation(SpawnerAnchor.transform.forward));
		}
	}

	private void Update()
	{
		CheckState();
	}

	protected virtual void SpawnFireball()
	{
		if (SpawnerAnchor != null)
		{
			GameObject gameObject = Ball.Spawn(SpawnerAnchor.transform.position);
			FireballTrap component = gameObject.GetComponent<FireballTrap>();
			if ((bool)component)
			{
				component.transform.rotation = Quaternion.LookRotation(SpawnerAnchor.transform.forward);
				component.Direction = SpawnerAnchor.transform.forward;
				component.transform.localScale = Vector3.one * 1.2f * CannonBallScale;
				component.AliveTime = LifeTime;
				component.Speed = Speed;
			}
			MasterAudio.PlaySound3DAtVector3AndForget("GPElementWallCannon", base.transform.position);
			Shadow component2 = gameObject.GetComponent<Shadow>();
			if ((bool)component2)
			{
				component2.UpdateEveryFrames = BallShadowUpdateFrameRate;
			}
		}
	}
}
