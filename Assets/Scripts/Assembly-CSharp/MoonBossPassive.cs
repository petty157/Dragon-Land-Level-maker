using DarkTonic.MasterAudio;
using UnityEngine;

public class MoonBossPassive : EnemyBehavior
{
	private enum STATE
	{
		NONE = 0,
		DELAY = 1,
		THROW_ASTEROIDS = 2,
		WAITING = 3,
		WAITING_BETWEEN_BURST = 4
	}

	private enum THROW_ASTEROID
	{
		FORCE_ASTEROID = 0,
		FORCE_ROCK = 1,
		RANDOM = 2
	}

	private const float kOffsetHeight = 10f;

	private const float kMaxPercentage = 100f;

	private const float kOffsetRaycast = 3f;

	private const float kMaxTimeAnimationAsteroid = 2f;

	private float _deltaTime = 3f;

	private int _currentAsteroidsThrown;

	private int _currentObjectsThrown;

	private int _currentAsteroidsByBurst;

	private STATE _state;

	private CoreographyMoonBoss.AddDestroyableGroundCallback _callbackAddDestroyableGround;

	private CoreographyMoonBoss.InstantiateProjectileCallback _callbackInstantiateProjectile;

	private CoreographyMoonBoss.GetGroundCallback _callbackGetGround;

	private CoreographyMoonBoss.GetGroundCallback _callbackGetGroundForRock;

	private CoreographyMoonBoss.GetSpawnAsteroid _callbackGetSpawnAsteroid;

	private MoonBoss.CanThrowInvocationAnimation _canThrowInvocation;

	private MoonBoss.ActivateAngryStateCallback _needActivateBossCallback;

	private float _maxTimeMinBetweenAsteroid;

	private float _maxTimeMaxBetweenAsteroid;

	private float _maxTimeBetweenAsteroid;

	private float _maxDelayTime;

	private float _radiusToBreakGround;

	private float _waitTimeBetweenBurts;

	private int _numAsteroidByBurts;

	private int _numberAsteroids = 5;

	private int _numberMaxObjects = 10;

	private float _distancePredictionMovement;

	private float _percentageAsteroid;

	private Rigidbody _rigidBody;

	private void Start()
	{
		if (!_rigidBody)
		{
			_rigidBody = GetComponent<Rigidbody>();
		}
	}

	public void SetParameters(int numAsteroidByBurts, float waitTimeBetweenBurst, float timeMinBetweenAsteroid, float timeMaxBetweenAsteroid, float delayTime, float radiusToBreakGround, int numberAsteroids, int numberMaxAsteroids, float percentageAsteroid, float distancePredictionMovement, CoreographyMoonBoss.AddDestroyableGroundCallback callbackDestroyableGround, CoreographyMoonBoss.GetGroundCallback getGroundCallback, CoreographyMoonBoss.GetGroundCallback getGroundForRockCallback, CoreographyMoonBoss.GetSpawnAsteroid getSpawnAsteroidCallback, CoreographyMoonBoss.InstantiateProjectileCallback instantiateProjectileCallback, MoonBoss.CanThrowInvocationAnimation canThrowInvocation, MoonBoss.ActivateAngryStateCallback needActivateBossCallback)
	{
		_callbackAddDestroyableGround = callbackDestroyableGround;
		_callbackGetGroundForRock = getGroundForRockCallback;
		_callbackInstantiateProjectile = instantiateProjectileCallback;
		_callbackGetGround = getGroundCallback;
		_callbackGetSpawnAsteroid = getSpawnAsteroidCallback;
		_canThrowInvocation = canThrowInvocation;
		_needActivateBossCallback = needActivateBossCallback;
		_distancePredictionMovement = distancePredictionMovement;
		_percentageAsteroid = percentageAsteroid;
		_waitTimeBetweenBurts = waitTimeBetweenBurst;
		_radiusToBreakGround = radiusToBreakGround;
		_maxTimeMinBetweenAsteroid = timeMinBetweenAsteroid;
		_maxTimeMaxBetweenAsteroid = timeMaxBetweenAsteroid;
		_maxDelayTime = delayTime;
		_numberAsteroids = numberAsteroids;
		_numberMaxObjects = numberMaxAsteroids;
		_numAsteroidByBurts = numAsteroidByBurts;
		_maxTimeBetweenAsteroid = Random.Range(_maxTimeMinBetweenAsteroid, _maxTimeMaxBetweenAsteroid);
		ResetState();
	}

	public void ResetState()
	{
		if (_baseEnemy != null && _baseEnemy.Tier == IEnemy.EnemyTier.TBOSS)
		{
			GUIMain.Instance.ActivateBoss(_baseEnemy, "ic-enemy-borbor");
		}
		_deltaTime = 0f;
		_currentAsteroidsThrown = 0;
		_state = STATE.DELAY;
		_currentAsteroidsByBurst = 0;
		SetSpeedAnimator(2f / _maxDelayTime);
		InitAnimatorAsteroid();
	}

	public void CleanAction()
	{
		if (_state != STATE.DELAY && _state != STATE.NONE)
		{
			_state = STATE.NONE;
			_deltaTime = 0f;
		}
	}

	private void SetSpeedAnimator(float speed)
	{
		_behaviorController.SetSpeedAnimator(speed);
	}

	private void SetAnimatorAsteroid()
	{
		if (_canThrowInvocation != null && _canThrowInvocation())
		{
			InitAnimatorAsteroid();
		}
	}

	private void InitAnimatorAsteroid()
	{
		MasterAudio.PlaySoundAndForget("BossEp10WarmUp");
		_behaviorController.SetTriggerAnimator("ASTEROIDS");
	}

	private void InitTuntAnimator()
	{
		_behaviorController.SetTriggerAnimator("TAUNT");
	}

	private void Update()
	{
		switch (_state)
		{
		case STATE.DELAY:
			DelayState();
			break;
		case STATE.THROW_ASTEROIDS:
			ThrowAsteroid();
			break;
		case STATE.WAITING:
			DelayBetweenAsteroids();
			break;
		case STATE.WAITING_BETWEEN_BURST:
			DelayBetweenBurst();
			break;
		}
		if (_state != STATE.NONE)
		{
			LookAtPlayer();
		}
	}

	private void LookAtPlayer()
	{
		Quaternion identity = Quaternion.identity;
		Vector3 vector = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position - base.transform.position;
		vector.y = 0f;
		identity = Quaternion.LookRotation(vector.normalized);
		_rigidBody.MoveRotation(Quaternion.Slerp(_rigidBody.transform.rotation, identity, 0.1f));
	}

	private bool IsDragonAlive()
	{
		return _player.IsValidDragon() && !_player.GetDragon().GetLifePlayer().Dead;
	}

	private void DelayState()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= _maxDelayTime)
		{
			SetSpeedAnimator(1f);
			_deltaTime = 0f;
			_state = STATE.THROW_ASTEROIDS;
		}
	}

	private void DelayBetweenBurst()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= _waitTimeBetweenBurts)
		{
			_deltaTime = 0f;
			SetSpeedAnimator(1f);
			_state = STATE.THROW_ASTEROIDS;
			_currentAsteroidsByBurst = 0;
			_maxTimeBetweenAsteroid = Random.Range(_maxTimeMinBetweenAsteroid, _maxTimeMaxBetweenAsteroid);
		}
	}

	private void DelayBetweenAsteroids()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= _maxTimeBetweenAsteroid)
		{
			_deltaTime = 0f;
			_state = STATE.THROW_ASTEROIDS;
		}
	}

	private void ThrowAsteroid()
	{
		THROW_ASTEROID tHROW_ASTEROID = THROW_ASTEROID.RANDOM;
		tHROW_ASTEROID = ((_currentObjectsThrown < _numberMaxObjects) ? ((_currentAsteroidsThrown >= _numberAsteroids) ? THROW_ASTEROID.FORCE_ROCK : THROW_ASTEROID.RANDOM) : ((_currentAsteroidsThrown >= _numberAsteroids) ? THROW_ASTEROID.FORCE_ROCK : THROW_ASTEROID.FORCE_ASTEROID));
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		GameObject gameObject = dragon.gameObject;
		GameObject ground = null;
		if (tHROW_ASTEROID == THROW_ASTEROID.RANDOM)
		{
			Random.seed = (int)Time.time;
			float num = Random.Range(0f, 100f);
			tHROW_ASTEROID = ((!(num / 100f < _percentageAsteroid)) ? THROW_ASTEROID.FORCE_ROCK : THROW_ASTEROID.FORCE_ASTEROID);
		}
		if (tHROW_ASTEROID == THROW_ASTEROID.FORCE_ASTEROID)
		{
			ground = _callbackGetGround(gameObject, _radiusToBreakGround);
			if (ground != null && _callbackAddDestroyableGround != null)
			{
				_currentAsteroidsThrown++;
				_callbackAddDestroyableGround(ground);
			}
			else
			{
				tHROW_ASTEROID = ThrowRock(ref ground, gameObject);
			}
		}
		else
		{
			tHROW_ASTEROID = ThrowRock(ref ground, gameObject);
		}
		float num2 = ((!dragon.IsGrounded || !(dragon.DragonMovementController.GetMovementVector().magnitude > 0f)) ? 0f : _distancePredictionMovement);
		Vector3 pos = gameObject.transform.position + gameObject.transform.forward * num2;
		if (!PhysicsHelper.IsGroundCollision(pos, 3f))
		{
			pos = gameObject.transform.position;
		}
		pos = PhysicsHelper.GetGroundCollision(pos, 20f, 10f);
		Vector3 positionEnd = ((tHROW_ASTEROID != THROW_ASTEROID.FORCE_ASTEROID && dragon.IsGrounded) ? pos : ground.transform.position);
		if (_callbackGetSpawnAsteroid != null)
		{
			bool needApplyHeight = tHROW_ASTEROID != THROW_ASTEROID.FORCE_ASTEROID && dragon.IsGrounded;
			InstantiateProjectile(tHROW_ASTEROID == THROW_ASTEROID.FORCE_ASTEROID, needApplyHeight, positionEnd, _callbackGetSpawnAsteroid(gameObject), ground);
		}
		_currentObjectsThrown++;
		_currentAsteroidsByBurst++;
		if (_currentAsteroidsByBurst >= _numAsteroidByBurts)
		{
			if (_needActivateBossCallback == null || !_needActivateBossCallback())
			{
				_state = STATE.WAITING_BETWEEN_BURST;
				MasterAudio.PlaySoundAndForget("BossEp10Laugh");
				SetSpeedAnimator(2f / _waitTimeBetweenBurts);
				InitTuntAnimator();
			}
			else
			{
				_state = STATE.NONE;
			}
		}
		else
		{
			_state = STATE.WAITING;
		}
		_deltaTime = 0f;
	}

	private THROW_ASTEROID ThrowRock(ref GameObject ground, GameObject dragon)
	{
		if (_callbackGetGroundForRock != null)
		{
			ground = _callbackGetGroundForRock(dragon, 0f);
		}
		return THROW_ASTEROID.FORCE_ROCK;
	}

	private void InstantiateProjectile(bool isAsteroid, bool needApplyHeight, Vector3 positionEnd, Vector3 positionStart, GameObject groundToDestroy)
	{
		MasterAudio.PlaySoundAndForget("GPBombFall");
		if (_callbackInstantiateProjectile != null)
		{
			_callbackInstantiateProjectile(isAsteroid, needApplyHeight, positionEnd, positionStart, groundToDestroy);
		}
	}

	public void UnregisterCallbacks()
	{
		_callbackAddDestroyableGround = null;
		_callbackGetGround = null;
		_callbackGetGroundForRock = null;
		_callbackGetSpawnAsteroid = null;
		_canThrowInvocation = null;
		_needActivateBossCallback = null;
	}
}
