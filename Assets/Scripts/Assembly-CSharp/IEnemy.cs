using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class IEnemy : ActivationItem
{
	public enum EnemyTier
	{
		T0 = 1,
		T1 = 2,
		T2 = 3,
		T3 = 4,
		T4 = 5,
		T5 = 6,
		TBOSS = 100
	}

	public enum Hit
	{
		PHYSIC = 0,
		JUMP_EXPLOSIVE = 1,
		PROJECTILE = 2,
		KICKING_BOMB = 3,
		TRAP = 4
	}

	private const float kDelayTimeAppearShadow = 2f;

	private const float kMaxTimeApplyForceOnSpring = 0.5f;

	public static bool ShowLifeBar;

	protected ProxyPlayer _player;

	protected ProxyPlayer _killer;

	[HideInInspector]
	public BehaviorController _behaviorController;

	public EnemyCollision HitPlayerCollider;

	public EnemyCollision HitByPlayerCollider;

	public MagnetBehavior MagnetCollider;

	protected List<SpeedModifierVolume> _speedModifiers;

	[HideInInspector]
	public EnemyMob EnemyMob;

	[HideInInspector]
	public bool CanAffectWater = true;

	public GameObject EnemyVisual;

	public GameObject LifePanel;

	public int EnemyId;

	public int HP;

	public float FactorToRotate = 1f;

	public int AttackPower = 10;

	public GameObject RepelWhenHitTo;

	public EnemyTier Tier = EnemyTier.T1;

	public bool InmuneToForces;

	public bool Invulnerable;

	protected bool _dead;

	protected SpawnObjects.CallbackSpawnObject _callbackDead;

	protected Vector3 ExternalMovement = Vector3.zero;

	protected bool _applyForceBySpring;

	protected Vector3 _springForce = Vector3.zero;

	protected float _deltaTimeSpringForce;

	[HideInInspector]
	public bool UseGravity;

	private bool _readyToDestroy;

	private HitEnemyPlayMaker _hitEnemyPlayMaker;

	private Rigidbody _rigidbody;

	private float _lastYPos = float.MinValue;

	private bool _blind;

	private int _numberTrack;

	[HideInInspector]
	public int MaxHP;

	private int _lastDamageTaken = -1;

	protected Rigidbody MyRigidbody
	{
		get
		{
			if (_rigidbody == null)
			{
				_rigidbody = GetComponent<Rigidbody>();
			}
			return _rigidbody;
		}
	}

	public bool Blind
	{
		get
		{
			return _blind;
		}
		set
		{
			_blind = value;
			_behaviorController.CanActivate = !_blind;
		}
	}

	public event EventHandler<HitInfo> EventDeath;

	public event EventHandler<BeforeDestroy> EventBeforeDestroyEnemy;

	public ProxyPlayer GetPlayer()
	{
		return _player;
	}

	public ProxyPlayer GetKiller()
	{
		if (_killer == null && IGameController.IGCInstance != null)
		{
			_killer = IGameController.IGCInstance.PlayerControllerProxyRef;
		}
		return _killer;
	}

	public void SetKiller(ProxyPlayer killer)
	{
		_killer = killer;
	}

	public virtual void SetAngry(ProxyPlayer player)
	{
		_player = player;
		_behaviorController.SetBehavior(BehaviorController.BehaviorState.Active);
	}

	protected virtual void Awake()
	{
		GameplayElementsValues.EnemyValues enemyValues = GameData.Instance.GetEnemyValues(GameData.Instance.GameMode, UserState.Instance.CurrentLevel, GetEnemyBalancingKey(), base.gameObject.name);
		if (enemyValues != null)
		{
			HP = enemyValues.Health;
			AttackPower = enemyValues.Damage;
		}
		MaxHP = HP;
		_behaviorController = GetComponent<BehaviorController>();
	}

	protected virtual void Start()
	{
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.ENEMIES);
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.COMBO);
		_hitEnemyPlayMaker = GetComponent<HitEnemyPlayMaker>();
		_speedModifiers = new List<SpeedModifierVolume>();
		_player = IGameController.IGCInstance.PlayerControllerProxyRef;
		if ((bool)_behaviorController)
		{
			_behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
		}
		if ((bool)LifePanel)
		{
			GameObject lifePanel = UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("EnemyLifePanel", ResourcesFolderPathHelper.ENEMY)), LifePanel.transform.position, LifePanel.transform.rotation) as GameObject;
			UnityEngine.Object.Destroy(LifePanel);
			LifePanel = lifePanel;
			LifePanel.transform.parent = base.transform;
			LifePanel.GetComponentInChildren<GUILifeEnemy>().Enemy = this;
			LifePanel.SetActive(false);
		}
		if ((bool)LifePanel && ShowLifeBar)
		{
			LifePanel.SetActive(true);
		}
		if (Tier == EnemyTier.TBOSS)
		{
			GameController.instance.CurrentBoss = this;
		}
		if ((bool)IGameController.IGCInstance)
		{
			IGameController.IGCInstance.AddEnemy(this);
		}
		MyRigidbody.useGravity = false;
		MyRigidbody.isKinematic = false;
		Shadow componentInChildren = GetComponentInChildren<Shadow>();
		if ((bool)componentInChildren)
		{
			componentInChildren.DelayPositionShadow = 2f;
		}
	}

	protected virtual void OnEnable()
	{
		EnemyMob = GetComponentInParent<EnemyMob>();
		if (EnemyMob != null)
		{
			EnemyMob.EventMobActionStart += OnMobActionStart;
			EnemyMob.EventMobActionEnd += OnMobActionEnd;
		}
		if (!IsStackEnemy() && (bool)_behaviorController && _behaviorController.GetBehaviorState() != BehaviorController.BehaviorState.Passive)
		{
			_behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
		}
		if ((bool)IGameController.IGCInstance)
		{
			IGameController.IGCInstance.AddEnemy(this);
		}
		if (_readyToDestroy)
		{
			RewardAndDestroy();
		}
	}

	protected virtual void OnDisable()
	{
		if (EnemyMob != null)
		{
			EnemyMob.EventMobActionStart -= OnMobActionStart;
			EnemyMob.EventMobActionEnd -= OnMobActionEnd;
		}
		if ((bool)IGameController.IGCInstance)
		{
			IGameController.IGCInstance.RemoveEnemy(this);
		}
	}

	protected virtual void Update()
	{
	}

	protected virtual void FixedUpdate()
	{
		if (!_applyForceBySpring && MyRigidbody != null && MyRigidbody.velocity != Vector3.zero)
		{
			MyRigidbody.velocity = Vector3.zero;
		}
		if (_applyForceBySpring && (bool)MyRigidbody)
		{
			AddForces();
		}
	}

	private void AddForces()
	{
		_deltaTimeSpringForce += Time.deltaTime;
		if (_deltaTimeSpringForce >= 0.5f)
		{
			ResetForceBySpring();
		}
		else
		{
			MyRigidbody.AddForce(_springForce, ForceMode.Impulse);
		}
	}

	public virtual void AddForceBySpring(Vector3 force)
	{
		_applyForceBySpring = true;
		_deltaTimeSpringForce = 0f;
		_springForce = force;
	}

	private void ResetForceBySpring()
	{
		_applyForceBySpring = false;
		_deltaTimeSpringForce = 0f;
		_springForce = Vector3.zero;
	}

	protected virtual void OnMobActionStart(object sender, OnMobActionStart e)
	{
	}

	protected virtual void OnMobActionEnd(object sender, OnMobActionEnd e)
	{
	}

	public virtual bool SpecialPhysicsCaseCanBeHit()
	{
		return false;
	}

	public virtual float GetVisionDistance()
	{
		return 0f;
	}

	public virtual EnemyType GetEnemyType()
	{
		return EnemyType.NONE;
	}

	public override StackableElementType GetStackElement()
	{
		return StackableElementType.ENEMY;
	}

	public virtual string GetEnemyName()
	{
		return "DefaultEnemy" + GetTierString();
	}

	public virtual bool CanBeHit()
	{
		return _behaviorController.CanBeHit();
	}

	public virtual void StunEnemy(float seconds)
	{
		_behaviorController.SetBehavior(BehaviorController.BehaviorState.Stun);
		if (_behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Stun)
		{
			StunBehavior stunBehavior = (StunBehavior)_behaviorController.GetCurrentBehavior();
			if ((bool)stunBehavior)
			{
				stunBehavior.SetStunTime(seconds);
			}
		}
	}

	private void SendEventPlayMaker()
	{
	}

	private void TakesDamageEnemy(int damage, ProxyPlayer damager, Hit typeHit)
	{
		_lastDamageTaken = damage;
		HP = Mathf.Max(0, HP - damage);
		if (HP <= 0)
		{
			_killer = damager;
			if (_killer != null)
			{
				_killer.GetDragon().GetComponent<DragonCollisionController>().EnemyKilled(base.gameObject, typeHit, damage, GetEnemyType());
			}
			_dead = true;
			Death();
			if (this.EventDeath != null)
			{
				this.EventDeath(this, new HitInfo(_killer, typeHit == Hit.PHYSIC));
			}
		}
		else if (damager != null && damager.GetDragon() != null)
		{
			damager.GetDragon().GetComponent<DragonCollisionController>().EnemyDamaged(damage);
		}
	}

	public void TakesDamagePlayMaker(int damage)
	{
		_lastDamageTaken = damage;
		HP = Mathf.Max(0, HP - damage);
		if (HP <= 0)
		{
			_dead = true;
			Death();
		}
	}

	public virtual void TakesDamage(ProxyPlayer damager, Hit typeHit, int damage)
	{
		if (!Invulnerable)
		{
			if ((bool)LifePanel && !LifePanel.activeSelf)
			{
				LifePanel.SetActive(true);
			}
			if ((bool)_behaviorController.GetCurrentBehavior())
			{
				_behaviorController.GetCurrentBehavior().TakesDamage(damage);
				SendFunnelBoss();
			}
			if (typeHit == Hit.PHYSIC && Tier == EnemyTier.TBOSS)
			{
				UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("PFX_DiamondSplash"), damager.GetDragon().transform.position, Quaternion.LookRotation(Vector3.up)), 2f);
			}
			if (RepelWhenHitTo != null && typeHit == Hit.PHYSIC)
			{
				DragonCharacterController dragon = damager.GetDragon();
				Vector3 vector = RepelWhenHitTo.transform.position - dragon.transform.position;
				vector.y = 0f;
				vector = vector.normalized * 20f;
				dragon.DragonMovementController.AddRepelDirection(vector);
				dragon.DragonMovementController.SetYSpeed(1f);
			}
			if ((bool)_hitEnemyPlayMaker)
			{
				_hitEnemyPlayMaker.EventTakesDamage();
			}
			else
			{
				TakesDamageEnemy(damage, damager, typeHit);
			}
		}
	}

	protected void Damage(int damage)
	{
		_lastDamageTaken = damage;
		if ((bool)LifePanel && !LifePanel.activeSelf)
		{
			LifePanel.SetActive(true);
		}
		HP = Mathf.Max(0, HP - damage);
		if ((bool)_behaviorController.GetCurrentBehavior())
		{
			_behaviorController.GetCurrentBehavior().TakesDamage(damage);
		}
		if (HP <= 0)
		{
			ProxyPlayer playerControllerProxyRef = IGameController.IGCInstance.PlayerControllerProxyRef;
			if (playerControllerProxyRef != null && playerControllerProxyRef.GetDragon() != null)
			{
				playerControllerProxyRef.GetDragon().GetComponent<DragonCollisionController>().EnemyKilled(base.gameObject, Hit.PROJECTILE, damage, GetEnemyType());
			}
			_dead = true;
			Death();
			if (this.EventDeath != null)
			{
				this.EventDeath(this, new HitInfo(_killer, false));
			}
		}
		else
		{
			ProxyPlayer playerControllerProxyRef2 = IGameController.IGCInstance.PlayerControllerProxyRef;
			if (playerControllerProxyRef2 != null && playerControllerProxyRef2.GetDragon() != null)
			{
				playerControllerProxyRef2.GetDragon().GetComponent<DragonCollisionController>().EnemyDamaged(damage);
			}
		}
	}

	public virtual void TakesDamage(int damage)
	{
		if (!Invulnerable)
		{
			Damage(damage);
		}
	}

	public virtual bool IsDead()
	{
		return _dead;
	}

	public virtual void PlayerWasHit()
	{
	}

	public virtual void InstantDeath()
	{
		if (!Invulnerable)
		{
			HP = 0;
			if ((bool)LifePanel && !LifePanel.activeSelf)
			{
				LifePanel.SetActive(true);
			}
			if (this.EventDeath != null)
			{
				this.EventDeath(this, new HitInfo(GetKiller(), false));
			}
			Death();
		}
	}

	public float GetLifePercent()
	{
		return (float)HP / (float)MaxHP;
	}

	public void SetCallbackDeath(SpawnObjects.CallbackSpawnObject callback)
	{
		_callbackDead = (SpawnObjects.CallbackSpawnObject)Delegate.Combine(_callbackDead, callback);
	}

	protected override void OnStartAfterActivation()
	{
		_behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
	}

	protected virtual void Death()
	{
		if ((bool)_behaviorController.GetCurrentBehavior())
		{
			_behaviorController.GetCurrentBehavior().Death();
		}
		RemoveFromStackableFormation();
		SphereCollider component = GetComponent<SphereCollider>();
		if (component != null)
		{
			UnityEngine.Object.Destroy(component);
		}
		BouncingEffect component2 = GetComponent<BouncingEffect>();
		if ((bool)component2)
		{
			UnityEngine.Object.Destroy(component2);
		}
		if (Tier == EnemyTier.T1 && GameController.instance != null)
		{
			GameController.instance.AddExperience(GAMEPLAY_ITEM.ENEMY_TIER_1);
		}
		else if (Tier == EnemyTier.T2 && GameController.instance != null)
		{
			GameController.instance.AddExperience(GAMEPLAY_ITEM.ENEMY_TIER_2);
		}
		else if (Tier == EnemyTier.TBOSS && GameController.instance != null)
		{
			GameController.instance.AddExperience(GAMEPLAY_ITEM.BOSS);
		}
		_dead = true;
		if (_callbackDead != null)
		{
			_callbackDead(base.gameObject);
		}
		if (_player != null)
		{
			_player.GetDragon().DragonMovementController.RemoveMagnet(MagnetCollider);
		}
		UnityEngine.Object.Destroy(HitPlayerCollider);
		UnityEngine.Object.Destroy(HitByPlayerCollider);
		UnityEngine.Object.Destroy(MagnetCollider);
	}

	public virtual void RemoveFromStackableFormation()
	{
		if (HitByPlayerCollider != null)
		{
			HitByPlayerCollider.EnableBeHit(true);
		}
		if (MagnetCollider != null)
		{
			MagnetCollider.enabled = true;
		}
		_behaviorController.CanActivate = true;
		if (IsStackEnemy())
		{
			StackableEnemy.DestroyElement(base.gameObject);
		}
		EnemyBehavior[] components = GetComponents<EnemyBehavior>();
		EnemyBehavior[] array = components;
		foreach (EnemyBehavior enemyBehavior in array)
		{
			enemyBehavior.CanFall = true;
		}
		StackableEnemy = null;
		_behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
	}

	public virtual bool ShouldJumpAfterHit()
	{
		return true;
	}

	protected void LookAtDirecetion(Vector3 direction)
	{
		Vector3 eulerAngles = base.transform.rotation.eulerAngles;
		Vector2 movementVector = new Vector2(direction.x, direction.z);
		base.transform.rotation = Quaternion.Euler(eulerAngles.x, GetDesiredYRotation(movementVector), eulerAngles.z);
	}

	public void LookAtDirectionLerp(Vector3 direction, float kLerp)
	{
		Vector3 eulerAngles = base.transform.rotation.eulerAngles;
		Vector2 movementVector = new Vector2(direction.x, direction.z);
		base.transform.rotation = Quaternion.Euler(eulerAngles.x, Mathf.Lerp(eulerAngles.y, GetDesiredYRotation(movementVector), kLerp * FactorToRotate), eulerAngles.z);
	}

	private float GetDesiredYRotation(Vector2 movementVector)
	{
		Vector3 eulerAngles = base.transform.rotation.eulerAngles;
		if (movementVector != Vector2.zero)
		{
			float num = Mathf.Atan2(movementVector.x, movementVector.y) * 57.29578f;
			if (eulerAngles.y - num > 180f)
			{
				num += 360f;
			}
			if (num - eulerAngles.y > 180f)
			{
				eulerAngles.y += 360f;
			}
			return num;
		}
		return eulerAngles.y;
	}

	protected IEnumerator WaitAndRewardAndDestroy(float seconds)
	{
		_readyToDestroy = true;
		yield return new WaitForSeconds(seconds);
		RewardAndDestroy();
		_readyToDestroy = false;
	}

	protected void DestroyEnemy()
	{
		MasterAudio.PlaySoundAndForget("EFSmoke");
		if ((bool)GetComponent<EnemyKillReward>())
		{
			GetComponent<EnemyKillReward>().ThrowRewards();
		}
		if ((bool)GetComponent<Shadow>())
		{
			UnityEngine.Object.Destroy(GetComponent<Shadow>());
		}
		SendEventBeforeDestroy();
		UnityEngine.Object.Destroy(base.gameObject);
	}

	private void RewardAndDestroy()
	{
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ENEMY_DIE, base.transform.position, Quaternion.LookRotation(Vector3.up));
		DestroyEnemy();
	}

	private void SendEventBeforeDestroy()
	{
		if (this.EventBeforeDestroyEnemy != null)
		{
			this.EventBeforeDestroyEnemy(this, new BeforeDestroy(this));
		}
	}

	public void AddSpeedModifier(SpeedModifierVolume smv)
	{
		_speedModifiers.Add(smv);
	}

	public void RemoveSpeedModifier(SpeedModifierVolume smv)
	{
		if (_speedModifiers.Contains(smv))
		{
			_speedModifiers.Remove(smv);
		}
	}

	public float GetSpeedModifierFactor()
	{
		if (IsDead())
		{
			return 0f;
		}
		List<int> list = new List<int>();
		float num = 1f;
		foreach (SpeedModifierVolume speedModifier in _speedModifiers)
		{
			if (!list.Contains(speedModifier.ModifierId))
			{
				num *= speedModifier.SpeedFactor;
				list.Add(speedModifier.ModifierId);
			}
		}
		return num;
	}

	public int GetLastDamageTaken()
	{
		return _lastDamageTaken;
	}

	public void ResetLastDamageTaken()
	{
		_lastDamageTaken = -1;
	}

	protected string GetTierString()
	{
		if (Tier == EnemyTier.T0)
		{
			return "T0";
		}
		if (Tier == EnemyTier.T1)
		{
			return "T1";
		}
		if (Tier == EnemyTier.T2)
		{
			return "T2";
		}
		if (Tier == EnemyTier.T3)
		{
			return "T3";
		}
		if (Tier == EnemyTier.T4)
		{
			return "T4";
		}
		if (Tier == EnemyTier.T5)
		{
			return "T5";
		}
		if (Tier == EnemyTier.TBOSS)
		{
			return "TBOSS";
		}
		return string.Empty;
	}

	private string GetEnemyBalancingKey()
	{
		return GetEnemyType().ToString() + "_" + GetTierString();
	}

	private void SendFunnelBoss()
	{
		if (Tier == EnemyTier.TBOSS && PrototypeHelper.CanSendFunnelBossLevel() && GameData.Instance.GameMode == GAMEMODE.EPISODE && _numberTrack < 2)
		{
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventBossFirstHit + _numberTrack);
			_numberTrack++;
		}
	}

	public void AddExternalMovement(Vector3 motion)
	{
		ExternalMovement += motion;
	}

	public Vector3 GetAndResetExternalMovement()
	{
		Vector3 result = new Vector3(ExternalMovement.x, ExternalMovement.y, ExternalMovement.z);
		ExternalMovement = Vector3.zero;
		if (MyRigidbody != null)
		{
			if (UseGravity && !_dead && !GetComponent<BouncingEffect>())
			{
				float y = MyRigidbody.transform.position.y;
				float num = Mathf.Min(0f, (y - _lastYPos) / Time.deltaTime);
				result += Vector3.up * (-0.15f + num) * Time.deltaTime;
			}
			_lastYPos = MyRigidbody.transform.position.y;
		}
		return result;
	}

	public virtual bool CanStayOnPlatforms()
	{
		return false;
	}
}
