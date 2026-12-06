using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class AngryWalkerBehavior : EnemyBehavior
{
	[HideInInspector]
	public bool IsFollowing;

	public DetectAction BehaviourDetectAction;

	public float ChaseSpeed = 5f;

	public float AccelTime = 2f;

	public float ChaseTime = 4f;

	public float BreakTime = 2f;

	public float StopTime = 1f;

	public float MaxRadiusFollow = 5f;

	public float MaxRotation = 0.5f;

	protected float _timeCounter;

	private GameObject _dustParticles;

	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		IsFollowing = true;
		_timeCounter = 0f;
		EffectAngry();
		if (_baseEnemy != null && _baseEnemy.Tier == IEnemy.EnemyTier.TBOSS)
		{
			GUIMain.Instance.ActivateBoss(_baseEnemy, "ic-enemy-walker");
		}
	}

	public override float GetSpeed()
	{
		if (_timeCounter < AccelTime)
		{
			return 5f;
		}
		return CurrentSpeed();
	}

	protected float CurrentSpeed()
	{
		float num = 1f;
		if (_timeCounter < AccelTime)
		{
			num = Mathf.Lerp(0f, 1f, _timeCounter / AccelTime * (_timeCounter / AccelTime));
		}
		if ((_baseEnemy == null || _baseEnemy.EnemyMob == null) && (BehaviourDetectAction == DetectAction.ATTACK_BY_TIME || (BehaviourDetectAction == DetectAction.ATTACK_BY_DISTANCE && _player != null && _player.GetDragon() != null && Vector3.Distance(_player.GetDragon().transform.position, base.transform.position) > MaxRadiusFollow)) && _timeCounter > ChaseTime)
		{
			num = Mathf.Lerp(1f, 0f, (_timeCounter - ChaseTime) / BreakTime);
		}
		return ChaseSpeed * num;
	}

	private void UpdateMovement()
	{
		if (IGameController.IGCInstance.Is2DLevel)
		{
			UpdateMovement2DLevel();
		}
		else
		{
			UpdateMovement3DLevel();
		}
	}

	private void UpdateMovement2DLevel()
	{
		if (GetComponent<BouncingEffect>() == null)
		{
			Vector3 vector = _player.GetDragon().transform.position - base.transform.position;
			vector.y = 0f;
			_movement = vector.normalized * CurrentSpeed();
		}
	}

	private void UpdateMovement3DLevel()
	{
		if (_player != null && !(_player.GetDragon() == null) && !(GetComponent<BouncingEffect>() != null))
		{
			Vector3 movement = _movement;
			Vector3 vector = _player.GetDragon().transform.position - base.transform.position;
			vector.y = 0f;
			vector.Normalize();
			float num = Vector3.Angle(movement, vector);
			if (num > MaxRotation)
			{
				_movement = Vector3.Lerp(movement.normalized, vector, MaxRotation / num).normalized * CurrentSpeed();
			}
			else
			{
				_movement = vector * CurrentSpeed();
			}
		}
	}

	private bool PausedEnemy()
	{
		return TutorialManager.Instance.IsTutorialActive() || IGameController.GameTimeScale == 0f;
	}

	private void FixedUpdate()
	{
		if (_baseEnemy == null)
		{
			_baseEnemy = GetComponent<IEnemy>() ?? GetComponentInParent<IEnemy>() ?? GetComponentInChildren<IEnemy>();
		}
		Vector3 andResetExternalMovement = (_baseEnemy != null) ? _baseEnemy.GetAndResetExternalMovement() : Vector3.zero;
		if ((!CanFall || (GetComponent<Rigidbody>() != null && GetComponent<Rigidbody>().velocity.y > -0.5f)) && !PausedEnemy())
		{
			UpdateMovement();
			if (IGameController.IGCInstance != null && (!IGameController.IGCInstance.Is2DLevel || !PhysicsHelper.IsBlockedEnemy(base.transform)))
			{
				float speedFactor = (_baseEnemy != null) ? _baseEnemy.GetSpeedModifierFactor() : 1f;
				andResetExternalMovement += _movement * Time.deltaTime * speedFactor;
			}
			_timeCounter += Time.fixedDeltaTime;
			if (BehaviourDetectAction == DetectAction.ATTACK_BY_TIME)
			{
				if (_timeCounter > ChaseTime + BreakTime + StopTime)
				{
					ChangeBehaviourToIdle();
				}
			}
			else if (_player != null && _player.GetDragon() != null && Vector3.Distance(_player.GetDragon().transform.position, base.transform.position) > MaxRadiusFollow)
			{
				ChangeBehaviourToIdle();
			}
			if (PhysicsHelper.HaveTurnAround(base.transform, _behaviorController.CanFall) && GetComponent<BouncingEffect>() == null)
			{
				base.transform.Rotate(Vector3.up * 180f);
				_movement = -_movement;
			}
		}
		GetComponent<Rigidbody>().MovePosition(GetComponent<Rigidbody>().position + andResetExternalMovement);
	}

	private void ChangeBehaviourToIdle()
	{
		if (_baseEnemy != null && _baseEnemy.EnemyMob != null)
		{
			IsFollowing = false;
		}
		else
		{
			_behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
		}
	}

	private void EffectAngry()
	{
		if ((bool)_dustParticles)
		{
			Object.Destroy(_dustParticles);
		}
		_dustParticles = Object.Instantiate(ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath("dustEnemy", ResourcesFolderPathHelper.ENEMY_PARTICLES)), base.transform.position - base.transform.forward * 0.5f, Quaternion.LookRotation(-base.transform.forward)) as GameObject;
		_dustParticles.transform.parent = base.transform;
		StartCoroutine(StopParticlesAfter(_dustParticles.GetComponent<ParticleSystem>(), AccelTime + ChaseTime));
		MasterAudio.PlaySoundAndForget("GPEnemyAlert");
	}

	private IEnumerator StopParticlesAfter(ParticleSystem emitter, float seconds)
	{
		yield return new WaitForSeconds(seconds);
		if (emitter != null)
		{
			emitter.Stop();
		}
	}

	private void OnDisable()
	{
		if ((bool)_dustParticles)
		{
			Object.Destroy(_dustParticles);
		}
	}

	private void OnDrawGizmosSelected()
	{
		switch (BehaviourDetectAction)
		{
		case DetectAction.ATTACK_BY_DISTANCE:
		{
			AngryWalkerBehavior component = GetComponent<AngryWalkerBehavior>();
			if (component != null)
			{
				Gizmos.color = new Color(0f, 0f, 1f, 0.25f);
				Gizmos.DrawSphere(base.transform.position, component.MaxRadiusFollow);
			}
			break;
		}
		case DetectAction.ATTACK_BY_TIME:
			Gizmos.DrawIcon(base.transform.position + Vector3.up * 0.5f, "gizmoclock");
			break;
		}
	}
}
