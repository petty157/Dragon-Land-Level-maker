using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class DragonCollisionController : MonoBehaviour
{
	private const float kKillInmunityTime = 0.25f;

	public const float kHitInmunityTime = 1.5f;

	private const float kEnemyImpactForce = 0.75f;

	private DragonCharacterController _dragonCharacterController;

	private bool _recoil;

	public bool IsInmune;

	public bool IsInmuneInSpecialHability;

	public bool IsInmuneUsingPotion;

	public bool CanHitEnemies;

	private int _attackDamage = 10;

	private bool _respawning;

	private LifePlayer _lifePlayerRef;

	public LifePlayer LifePlayerRef
	{
		get
		{
			if (_lifePlayerRef == null)
			{
				_lifePlayerRef = GetComponent<LifePlayer>().BreakIfNull(null);
			}
			return _lifePlayerRef;
		}
	}

	private void Awake()
	{
		_dragonCharacterController = GetComponent<DragonCharacterController>();
	}

	private void Start()
	{
		CanHitEnemies = true;
		IsInmune = false;
		IsInmuneInSpecialHability = false;
		IsInmuneUsingPotion = false;
		_recoil = false;
		if (_dragonCharacterController.IsLocalPlayer && UserState.Instance.IsDragonOwned(_dragonCharacterController.DragonID))
		{
			_attackDamage = (int)UserState.Instance.GetDragonOwnedById(_dragonCharacterController.DragonID).AttackDamage();
		}
	}

	public void CollidedWithBoss(GameObject enemyGO, bool canHit, bool canBeHit, bool activateStateAngry = false)
	{
		IEnemy component = enemyGO.GetComponent<IEnemy>();
		if (!LifePlayerRef.Dead && !component.IsDead() && !IsInmune)
		{
			_dragonCharacterController.DragonMovementController.ResetSpecialAbilities();
			HitByEnemy(base.transform.position - enemyGO.transform.position, enemyGO, component.AttackPower);
			component.PlayerWasHit();
		}
	}

	public void CollidedWithEnemy(GameObject enemyGO, bool canHit, bool canBeHit, bool activateStateAngry = false)
	{
		IEnemy component = enemyGO.GetComponent<IEnemy>();
		if (LifePlayerRef.Dead || component.IsDead())
		{
			return;
		}
		ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(_dragonCharacterController);
		float ySpeed = _dragonCharacterController.DragonMovementController.GetYSpeed();
		bool isInvincible = GetComponent<PowerUpsDragonController>().IsInvincible;
		if (_dragonCharacterController.DragonMovementController.OverrideJump() && !isInvincible)
		{
			return;
		}
		if (isInvincible)
		{
			if (canBeHit || component.IsStackEnemy())
			{
				Transform childRecursive = enemyGO.transform.GetChildRecursive("Shadow");
				if ((bool)childRecursive)
				{
					Object.Destroy(childRecursive.gameObject);
				}
				MasterAudio.PlaySoundAndForget("GPHitEnemyInvincible");
				component.InstantDeath();
				if (component.GetComponent<Rigidbody>() != null)
				{
					component.GetComponent<Rigidbody>().detectCollisions = false;
				}
				EffectDeathSpecialEarth effectDeathSpecialEarth = component.gameObject.AddComponent<EffectDeathSpecialEarth>();
				effectDeathSpecialEarth.SetEffectParams(0.5f, base.transform.position, 4f, 3f);
			}
		}
		else if (ySpeed < 0f || component.SpecialPhysicsCaseCanBeHit())
		{
			if (canBeHit && component.CanBeHit() && CanHitEnemies)
			{
				if (!_dragonCharacterController.DragonMovementController.HitEnemy(component))
				{
					HitEnemy(component);
					if (UserState.Instance.IsMicroSerieActive())
					{
						component.InstantDeath();
					}
					else
					{
						component.TakesDamage(proxyPlayer, IEnemy.Hit.PHYSIC, (int)((float)_attackDamage * _dragonCharacterController.DragonMovementController.IncrementAttack()));
					}
				}
			}
			else if (canHit && !IsInmune && !IsInmuneInSpecialHability && !IsInmuneUsingPotion && component.transform.position.y > base.transform.position.y && !_dragonCharacterController.DragonMovementController.HitByEnemy(component))
			{
				HitByEnemy(base.transform.position - enemyGO.transform.position, enemyGO, component.AttackPower);
				component.PlayerWasHit();
			}
		}
		else if (canHit && !IsInmune && !IsInmuneInSpecialHability && !IsInmuneUsingPotion && !_dragonCharacterController.DragonMovementController.HitByEnemy(component))
		{
			HitByEnemy(base.transform.position - enemyGO.transform.position, enemyGO, component.AttackPower);
			component.PlayerWasHit();
			if (activateStateAngry)
			{
				component.TakesDamage(proxyPlayer, IEnemy.Hit.JUMP_EXPLOSIVE, _attackDamage);
			}
		}
	}

	public bool HitByTrap(Vector3 hitFrom, int damage, string source, bool continuousDamage = false, string customParticles = null)
	{
		if (LifePlayerRef.Dead || LifePlayerRef.GetHP() <= 0)
		{
			return false;
		}
		damage = (int)Mathf.Max(1f, Mathf.Floor(damage));
		if ((bool)IGameController.IGCInstance && IGameController.IGCInstance.IsMicroLevel())
		{
			damage = 1;
		}
		if (IsInmune || _dragonCharacterController.PowerUpDragonController.IsInvincible || LifePlayerRef.Dead)
		{
			return false;
		}
		if (_dragonCharacterController.PowerUpDragonController.IsShielded)
		{
			_dragonCharacterController.PowerUpDragonController.ImpactShieldPowerUp();
		}
		else
		{
			LifePlayerRef.TakesDamage(damage, source);
		}
		bool flag = false;
		if (!GetComponent<PhotonView>() && LifePlayerRef.GetHP() > 0 && !continuousDamage)
		{
			LifePlayerRef.ActiveAlphaDamage();
			LifePlayerRef.setAlphaDamageApply(true);
			StartCoroutine(Recoiled());
			hitFrom.y = 0f;
			Vector3 vector = Vector3.Normalize(hitFrom);
			vector.y = 1f;
			_dragonCharacterController.DragonMovementController.ImpactForce(vector * 0.75f);
			TemporallyInmune(1.5f);
			_dragonCharacterController.SetAnimatorTrigger("Hit");
			flag = true;
		}
		CheckMicroLevelState(source);
		if (flag)
		{
			if (customParticles != null)
			{
				if (customParticles != string.Empty)
				{
					GameObject gameObject = Object.Instantiate(ResourcesEx.Load(customParticles), base.transform.position + Vector3.up * 0.5f, Quaternion.identity) as GameObject;
					gameObject.transform.parent = base.transform;
					Object.Destroy(gameObject, 10f);
				}
			}
			else
			{
				Object.Destroy(Object.Instantiate(ResourcesEx.Load("damage_player"), base.transform.position + Vector3.up, Quaternion.identity), 3f);
			}
			MasterAudio.PlaySoundAndForget("GPDragonHit");
		}
		return flag;
	}

	private void HitByEnemy(Vector3 from, GameObject enemy, int damage, float scalarImpact = 1f)
	{
		if (IsInmune || _dragonCharacterController.IsBot || LifePlayerRef.Dead || _respawning)
		{
			return;
		}
		IEnemy component = enemy.GetComponent<IEnemy>();
		if (_dragonCharacterController.PowerUpDragonController.IsInvincible)
		{
			HitEnemy(component);
			return;
		}
		if (!_dragonCharacterController.PowerUpDragonController.SpecialProperties.CanBeHitByEnemy(component))
		{
			HitEnemySpecialAttack(component);
			return;
		}
		IEnemy component2 = enemy.GetComponent<IEnemy>();
		if (_dragonCharacterController.PowerUpDragonController.IsShielded)
		{
			_dragonCharacterController.PowerUpDragonController.ImpactShieldPowerUp();
		}
		else
		{
			LifePlayerRef.TakesDamage(damage, (!component2) ? enemy.name : component2.GetEnemyName());
		}
		CheckMicroLevelState((!component2) ? enemy.name : component2.GetEnemyName());
		if (!IGameController.IGCInstance.IsMicroLevel() && LifePlayerRef.GetHP() > 0)
		{
			LifePlayerRef.setAlphaDamageApply(true);
			from.y = 0f;
			Vector3 vector = Vector3.Normalize(from);
			vector.y = 1f;
			if (!GetComponent<PhotonView>())
			{
				_dragonCharacterController.DragonMovementController.ImpactForce(vector * 0.75f * scalarImpact);
				_dragonCharacterController.SetAnimatorTrigger("Hit");
				_recoil = true;
				StartCoroutine(Recoiled());
				TemporallyInmune(1.5f);
			}
		}
		Object.Destroy(Object.Instantiate(ResourcesEx.Load("damage_player"), base.transform.position + Vector3.up, Quaternion.identity), 3f);
		MasterAudio.PlaySoundAndForget("GPDragonHit");
		_dragonCharacterController.SetTriggerAnimationNetwork(NetworkDragon.TypeTriggerAnimation.Hit);
	}

	public void FellIntoWater(int damage = 0)
	{
		damage = ((damage != 0) ? ((int)Mathf.Max(1f, Mathf.Floor(damage))) : GameData.Instance.GetTrapValues(GameData.Instance.GameMode, UserState.Instance.CurrentLevel, "WATER", base.gameObject.name).Damage);
		if (!IsInmune && !IsInmuneUsingPotion && !_dragonCharacterController.PowerUpDragonController.IsShielded && !_dragonCharacterController.PowerUpDragonController.IsInvincible)
		{
			LifePlayerRef.TakesDamage(damage, "Water");
			MasterAudio.PlaySoundAndForget("LVLWaterSplash");
			CheckMicroLevelState("Water");
		}
		if (_dragonCharacterController.PowerUpDragonController.IsShielded)
		{
			_dragonCharacterController.PowerUpDragonController.ImpactShieldPowerUp();
		}
	}

	private void CheckMicroLevelState(string damageSource)
	{
		if (IGameController.IGCInstance.IsMicroLevel() && LifePlayerRef.GetHP() <= 0 && !_respawning)
		{
			GameModeMicro gameModeMicro = (GameModeMicro)GameController.instance.GameMode;
			gameModeMicro.DragonHasDied();
			gameModeMicro.SetDeathSource(damageSource);
			gameModeMicro.GameLose();
		}
	}

	public void HitEnemy(IEnemy e)
	{
		if (e != null && e.Tier == IEnemy.EnemyTier.TBOSS)
		{
			MasterAudio.PlaySoundAndForget("GPBigHit");
		}
		else
		{
			MasterAudio.PlaySoundAndForget("GPJumpImpact");
		}
		_dragonCharacterController.SetAnimatorTrigger("JumpEnemy");
		MasterAudio.StopAllOfSound("GPFly");
		if (!IsInmune)
		{
			TemporallyInmune(0.25f);
		}
	}

	public void HitEnemySpecialAttack(IEnemy enemy)
	{
		_dragonCharacterController.PowerUpDragonController.SpecialProperties.EnemyHitSpecialAttack(enemy);
	}

	public void HitByEnemyProjectile(Vector3 from, GameObject enemy, int attackPower)
	{
		if (!IsInmune && !LifePlayerRef.Dead && !_dragonCharacterController.PowerUpDragonController.IsInvincible)
		{
			HitByEnemy(from, enemy, attackPower);
			Object.Instantiate(ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath("explosionElectric", ResourcesFolderPathHelper.ENEMY_PARTICLES)), base.transform.position + Vector3.up, Quaternion.identity);
		}
	}

	public void EnemyDamaged(int amount)
	{
		if ((bool)GameController.instance)
		{
			GameController.instance._enemyDamageAmount += amount;
			GameController.instance.AddDamageDealt(_dragonCharacterController.DragonID, amount);
		}
	}

	public void EnemyKilled(GameObject enemy, IEnemy.Hit typeHit, int amount, EnemyType enemyType)
	{
		if ((bool)GameController.instance)
		{
			GameController.instance._enemyKilledCounter++;
			GameController.instance._enemyDamageAmount += amount;
			GameController.instance.AddDamageDealt(_dragonCharacterController.DragonID, amount);
			GameController.instance.EnemyKilled(_dragonCharacterController.DragonID, enemyType);
		}
		if (typeHit == IEnemy.Hit.PHYSIC)
		{
			_dragonCharacterController.DragonComboController.IncreaseCombo();
		}
	}

	public void TemporallyInmuneInGUIScene(float inmunityTime)
	{
		TemporallyInmune(inmunityTime);
	}

	public void TemporallyInmune(float inmunityTime)
	{
		IsInmune = true;
		WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
		waitForSecondsUpdate.MaxTime = inmunityTime;
		waitForSecondsUpdate.Callback = delegate
		{
			if (!TutorialManager.Instance.IsTutorialActive(TutorialManager.Tutorials.RECOMMENDED_LIFE))
			{
				IsInmune = false;
			}
		};
	}

	public void TemporallyInmuneOnSpecialHability(float inmunityTime)
	{
		IsInmuneInSpecialHability = true;
		WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
		waitForSecondsUpdate.MaxTime = inmunityTime;
		waitForSecondsUpdate.Callback = delegate
		{
			IsInmuneInSpecialHability = false;
		};
	}

	public void SetInmuneUsingPotion(bool isInmune)
	{
		IsInmuneUsingPotion = isInmune;
	}

	public void InfiniteInmuneOnSpecialHability(bool isInmune)
	{
		IsInmuneInSpecialHability = isInmune;
	}

	public void InfiniteInmune(bool isInmune)
	{
		IsInmune = isInmune;
	}

	private IEnumerator Recoiled()
	{
		_recoil = true;
		yield return new WaitForSeconds(0.25f);
		_recoil = false;
	}

	public bool GetRecoil()
	{
		return _recoil;
	}

	private void RestorePositionDead(DragonCharacterController dcc)
	{
		Transform transform = Object.FindObjectOfType<SpawnPlayer>().transform;
		dcc.transform.rotation = transform.rotation;
		if (IGameController.IGCInstance.Is2DLevel)
		{
			Vector3 position = transform.position - Vector3.right * 2f;
			dcc.transform.position = position;
			if (!PhysicsHelper.IsCollisionTerrain(dcc.transform) || PhysicsHelper.IsCollisionWater(dcc.transform, 1f))
			{
				position = transform.position + Vector3.right * 2f;
				dcc.transform.position = position;
				if (!PhysicsHelper.IsCollisionTerrain(dcc.transform) || PhysicsHelper.IsCollisionWater(dcc.transform, 1f))
				{
					dcc.transform.position = transform.position;
				}
			}
			dcc.transform.setPositionInGround();
			dcc.DragonMovementController.ResetMovement();
			return;
		}
		Vector3 position2 = transform.position - dcc.transform.forward * 2f;
		dcc.transform.position = position2;
		if (!PhysicsHelper.IsCollisionTerrain(dcc.transform) || PhysicsHelper.IsCollisionWater(dcc.transform, 1f))
		{
			position2 = transform.position + dcc.transform.forward * 2f;
			dcc.transform.position = position2;
			if (!PhysicsHelper.IsCollisionTerrain(dcc.transform) || PhysicsHelper.IsCollisionWater(dcc.transform, 1f))
			{
				dcc.transform.position = transform.position;
			}
		}
		dcc.transform.setPositionInGround();
		dcc.DragonMovementController.ResetMovement();
	}
}
