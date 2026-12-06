using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class EnemyWalkerBomb : EnemyWalker
{
	public float TimeExplosion = 3f;

	public float ExplosionArea = 3f;

	public bool StartActive;

	public bool CanBeKicked;

	public bool WaitUntilKickedToCountdown;

	private Animator WalkingBombAni;

	private float _timeCounterExplotion = -1f;

	private float _timeCounterLabel;

	private bool _canChangeStateToAngry;

	private GameObject ExplosionCounterPanel;

	private UILabel ExplosionCounterLabel;

	[HideInInspector]
	public bool _exploded;

	private bool _beenHit;

	private float _hitTimeCounter;

	private bool _isBouncing;

	private float _timeCounterBomb;

	protected override void Start()
	{
		WalkingBombAni = EnemyVisual.GetComponent<Animator>();
		WalkingBombAni.SetBool("Walk", true);
		base.Start();
		_behaviorController.enVisual = EnemyVisual;
		Shadow shadow = base.gameObject.AddComponent<Shadow>();
		shadow.AttachToParent = true;
		shadow.HaveToUpdateFloor = false;
		shadow.Scale = 0.5f;
		if ((bool)GetComponent<BouncingEffect>())
		{
			_isBouncing = true;
		}
		if (StartActive)
		{
			WalkingBombAni.SetBool("Die", true);
			if (CanBeKicked)
			{
				HitPlayerCollider.CanHit = false;
				HitByPlayerCollider.CanBeHit = false;
				HitByPlayerCollider.ActivateStateAngry = false;
			}
			_beenHit = true;
			if (!WaitUntilKickedToCountdown)
			{
				ActivatePanel();
				_timeCounterLabel = 0f;
				_timeCounterExplotion = 0f;
				ExplosionCounterPanel.transform.position = base.transform.position + Vector3.up * 1.25f;
			}
			if ((bool)MagnetCollider)
			{
				UnityEngine.Object.Destroy(MagnetCollider.gameObject);
				MagnetCollider = null;
			}
			_behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
			UnityEngine.Object.Destroy(EnemyVisual.GetComponent<Shadow>());
		}
	}

	protected override void OnEnable()
	{
		if (StartActive && WalkingBombAni != null)
		{
			WalkingBombAni.SetBool("Die", true);
		}
	}

	protected override void Update()
	{
		base.Update();
		_timeCounterBomb += Time.deltaTime;
		if (_isBouncing && !GetComponent<BouncingEffect>() && !_beenHit && _behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.None)
		{
			_behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
			_isBouncing = false;
		}
		if (_beenHit)
		{
			_hitTimeCounter += Time.deltaTime;
		}
		if (_timeCounterExplotion >= 0f)
		{
			_timeCounterLabel += Time.deltaTime;
			_timeCounterExplotion += Time.deltaTime;
		}
		if ((bool)ExplosionCounterPanel)
		{
			int num = Mathf.Min((int)TimeExplosion, (int)(TimeExplosion + 1f - _timeCounterExplotion));
			ExplosionCounterLabel.SetText(num.ToString());
		}
		if (_timeCounterExplotion > TimeExplosion)
		{
			Explosion();
		}
		if ((double)_timeCounterExplotion > 2.0)
		{
			WalkingBombAni.SetBool("Attack", true);
		}
		if (_behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Active)
		{
			CheckExplotion();
		}
	}

	public override EnemyType GetEnemyType()
	{
		return EnemyType.KAMIKAZE;
	}

	private void ActivatePanel()
	{
		if (!ExplosionCounterPanel)
		{
			ExplosionCounterPanel = UnityEngine.Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("BombCounterExplosion", ResourcesFolderPathHelper.ENEMY)), base.transform.position, base.transform.rotation) as GameObject;
			ExplosionCounterPanel.transform.parent = base.transform;
			ExplosionCounterPanel.transform.position = ExplosionCounterPanel.transform.position + ExplosionCounterPanel.transform.up * 1.25f;
			ExplosionCounterLabel = ExplosionCounterPanel.transform.Find("BombCounterLabel").GetComponent<UILabel>();
			GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("RadiusExplotion")) as GameObject;
			gameObject.transform.parent = base.transform;
			CircleExplosion component = gameObject.GetComponent<CircleExplosion>();
			component.timeExplosion = TimeExplosion;
			component.ScaleF = ExplosionArea;
		}
	}

	private void CheckExplotion()
	{
		if (_timeCounterExplotion < 0f)
		{
			if (!_canChangeStateToAngry && _behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Passive)
			{
				_behaviorController.SetBehavior(BehaviorController.BehaviorState.Active);
			}
			_timeCounterExplotion = 0f;
			ActivatePanel();
		}
	}

	private void CheckPlayer()
	{
		for (int i = 0; i < IGameController.IGCInstance.ProxyPlayers.Count; i++)
		{
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.ProxyPlayers[i];
			if (proxyPlayer != null && Vector3.SqrMagnitude(proxyPlayer.GetDragon().transform.position - base.transform.position) < ExplosionArea * ExplosionArea && proxyPlayer.GetDragon().PowerUpDragonController.SpecialProperties.CanBeHitByEnemy(this))
			{
				proxyPlayer.GetDragon().GetCollisionController().HitByEnemyProjectile(proxyPlayer.GetDragon().transform.position - base.transform.position, base.gameObject, AttackPower);
			}
		}
	}

	private void Explosion(IEnemy enemyTarget = null)
	{
		if (_exploded)
		{
			return;
		}
		_exploded = true;
		CheckPlayer();
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.CANNON_WALL_BALL_EXPLOSION, base.transform.position, Quaternion.LookRotation(Vector3.up));
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.EXPLOSION_BOMB, base.transform.position, Quaternion.LookRotation(Vector3.up));
		GameObject[] array = GameObject.FindGameObjectsWithTag("Boxes");
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].transform.childCount > 0)
			{
				Box component = array[i].transform.GetChild(0).GetComponent<Box>();
				if ((bool)component && Vector3.SqrMagnitude(component.transform.position - base.transform.position) < ExplosionArea * ExplosionArea)
				{
					component.OnHitInBox(false);
				}
			}
			else
			{
				Debug.LogException(new Exception("Object tagged as Boxes with no Children in the Transform"), this);
			}
		}
		GameObject[] array2 = GameObject.FindGameObjectsWithTag("Enemy");
		for (int j = 0; j < array2.Length; j++)
		{
			if (array2[j] == null || (enemyTarget != null && array2[j] == enemyTarget))
			{
				continue;
			}
			IEnemy component2 = array2[j].GetComponent<IEnemy>();
			if (component2 == null)
			{
				continue;
			}
			bool flag = component2.GetEnemyType() == EnemyType.KICKING_BOMB;
			if (component2.gameObject != base.transform.gameObject && !flag && Vector3.SqrMagnitude(component2.transform.position - base.transform.position) < ExplosionArea * ExplosionArea)
			{
				if (!component2.GetComponent<EffectDeathSpecialEarth>() && component2.Tier != EnemyTier.TBOSS)
				{
					EffectDeathSpecialEarth effectDeathSpecialEarth = component2.gameObject.AddComponent<EffectDeathSpecialEarth>();
					effectDeathSpecialEarth.SetEffectParams(0.5f, base.transform.position, 4f, 3f);
				}
				if (component2.Tier == EnemyTier.TBOSS)
				{
					component2.TakesDamage(AttackPower);
				}
				else
				{
					component2.InstantDeath();
				}
			}
			else if ((bool)component2 && component2.Tier == EnemyTier.TBOSS && component2.gameObject != base.transform.gameObject && Vector3.SqrMagnitude(component2.transform.position - base.transform.position) < ExplosionArea * ExplosionArea + 9f)
			{
				component2.TakesDamage(AttackPower);
			}
		}
		MasterAudio.PlaySound3DAtVector3AndForget("EFExplosion", base.transform.position);
		if ((bool)GetComponent<EnemyKillReward>())
		{
			GetComponent<EnemyKillReward>().ThrowRewards();
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	protected override void CheckStateAngry()
	{
		if (!IsAngry() && !_canChangeStateToAngry)
		{
			_canChangeStateToAngry = true;
			StartCoroutine(ChangeStateToAngry());
			WalkingBombAni.SetBool("Alert", true);
		}
	}

	private IEnumerator ChangeStateToAngry()
	{
		_behaviorController.SetBehavior(BehaviorController.BehaviorState.Active);
		ActivatePanel();
		yield return new WaitForSeconds(0.9f);
		_canChangeStateToAngry = false;
		CheckExplotion();
	}

	public override void TakesDamage(ProxyPlayer damager, Hit hitType, int damage)
	{
		StartCoroutine(PhysicDamage(hitType, damager));
	}

	private bool IsAngry()
	{
		return _behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Active;
	}

	private IEnumerator PhysicDamage(Hit hitType, ProxyPlayer damager)
	{
		bool activateExplosion = hitType == Hit.JUMP_EXPLOSIVE;
		if (hitType == Hit.PHYSIC && !WalkingBombAni.GetBool("Die"))
		{
			if ((bool)GetComponent<BouncingEffect>())
			{
				UnityEngine.Object.Destroy(GetComponent<BouncingEffect>());
			}
			damager.GetDragon().GetCollisionController().TemporallyInmune(0.25f);
			yield return new WaitForSeconds(0.1f);
			WalkingBombAni.SetBool("Die", true);
			ActivatePanel();
			if (CanBeKicked)
			{
				HitPlayerCollider.CanHit = false;
				HitByPlayerCollider.CanBeHit = false;
				HitByPlayerCollider.ActivateStateAngry = false;
			}
			_beenHit = true;
			if ((bool)MagnetCollider)
			{
				UnityEngine.Object.Destroy(MagnetCollider.gameObject);
				MagnetCollider = null;
			}
			if (_timeCounterLabel < 0f)
			{
				_timeCounterLabel = 0f;
				_timeCounterExplotion = 0f;
			}
			activateExplosion = true;
			ExplosionCounterPanel.transform.position = base.transform.position + Vector3.up * 1.25f;
			_behaviorController.SetBehavior(BehaviorController.BehaviorState.None);
			UnityEngine.Object.Destroy(EnemyVisual.GetComponent<Shadow>());
		}
		else if (hitType == Hit.PROJECTILE)
		{
			InstantDeath();
		}
		if (!_exploded && !_canChangeStateToAngry && activateExplosion)
		{
			CheckExplotion();
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			if (CanBeKicked && _beenHit && _hitTimeCounter > 0.25f)
			{
				AddBouncingEffect(other.gameObject);
				if (WaitUntilKickedToCountdown)
				{
					ActivatePanel();
					_timeCounterLabel = 0f;
					_timeCounterExplotion = 0f;
					ExplosionCounterPanel.transform.position = base.transform.position + Vector3.up * 1.25f;
				}
			}
		}
		else
		{
			if (!(_timeCounterBomb > 0.35f) || !other.CompareTag("Enemy"))
			{
				return;
			}
			IEnemy component = other.GetComponent<IEnemy>();
			if ((bool)component && (bool)other.GetComponent<IEnemy>() && other.GetComponent<IEnemy>().GetEnemyType() != EnemyType.KICKING_BOMB)
			{
				if (component.Tier == EnemyTier.TBOSS)
				{
					component.TakesDamage(AttackPower);
				}
				else
				{
					component.InstantDeath();
				}
				Explosion(component);
			}
		}
	}

	private void AddBouncingEffect(GameObject source)
	{
		if ((bool)GetComponent<BouncingEffect>())
		{
			UnityEngine.Object.Destroy(GetComponent<BouncingEffect>());
		}
		if (IsStackEnemy())
		{
			RemoveFromStackableFormation();
		}
		if (!InmuneToForces)
		{
			Vector3 direction = base.transform.position - source.transform.position;
			direction.y = 0f;
			direction.Normalize();
			direction *= 28f;
			direction.y = 12f;
			BouncingEffect bouncingEffect = base.gameObject.AddComponent<BouncingEffect>();
			bouncingEffect.Init(direction, -20f, 0.4f, 0.7f);
			if ((bool)GameController.instance.CurrentBoss)
			{
				bouncingEffect.SetInfluence(GameController.instance.CurrentBoss.transform, 60f);
			}
		}
	}

	public override void PlayerWasHit()
	{
		Explosion();
	}

	public override void InstantDeath()
	{
		Explosion();
	}
}
