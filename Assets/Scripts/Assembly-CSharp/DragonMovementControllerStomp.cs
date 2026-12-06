using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class DragonMovementControllerStomp : DragonMovementController
{
	private const float kStompRadius = 4f;

	private const float kOnAirTime = 0.5f;

	private const float kStompSpeed = 20f;

	private int kStompCost = 12;

	private bool _stomping;

	private bool _applyIncrementDamage;

	private float StompDamage = 1f;

	private float StunTime = 3f;

	private float _stompTime;

	public override void Start()
	{
		base.Start();
		kStompCost = GetSpecialSkillData().EnergyCost;
		StompDamage = GetSpecialSkillData().Damage;
		StunTime = GetSpecialSkillData().StunTime;
		ProxyPadController.Instance.PadControlManager.RegisterEventJustPressed(IPadControlInputManager.kGameFlyname, TriggerSpecialAbility);
	}

	public override void Update()
	{
		base.Update();
	}

	public override void Jump()
	{
		if (!_stomping)
		{
			base.Jump();
		}
	}

	public override void JumpInstant(float intensity)
	{
		if (!_stomping)
		{
			base.JumpInstant(intensity);
		}
	}

	public override bool OverrideJump()
	{
		return _stomping;
	}

	protected override void ApplyInputForcesStandard()
	{
		if (_stomping)
		{
			_stompTime += Time.deltaTime;
			if (_stompTime < 0.5f)
			{
				_charController.Move(Vector3.zero);
			}
			else
			{
				_charController.Move(Vector3.down * 20f * Time.deltaTime);
			}
		}
		else
		{
			base.ApplyInputForcesStandard();
		}
	}

	protected override void CheckDragonStates()
	{
		base.CheckDragonStates();
		if (_stomping && _dcc.IsGrounded)
		{
			_stomping = false;
			_dcc.DragonCollisionController.TemporallyInmuneOnSpecialHability(0.1f);
			_movementVector.y = 0f;
			Stomped();
			ApplyIncrementDamage();
		}
	}

	private void ApplyIncrementDamage()
	{
		_applyIncrementDamage = true;
		WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
		waitForSecondsUpdate.MaxTime = 0.1f;
		waitForSecondsUpdate.Callback = delegate
		{
			_applyIncrementDamage = false;
		};
	}

	public override void TriggerSpecialAbility()
	{
		base.TriggerSpecialAbility();
		if (IGameController.IGCInstance.LevelStarted)
		{
			Stomp();
		}
	}

	public override bool HitEnemy(IEnemy enemy)
	{
		base.HitEnemy(enemy);
		ResetSpecialAbilities();
		return false;
	}

	public override void ResetSpecialAbilities()
	{
		_stomping = false;
		_dcc.DragonCollisionController.TemporallyInmuneOnSpecialHability(0.1f);
		_dcc.SetAnimatorBool("Stomp", false);
	}

	private void Stomp()
	{
		if (!_stomping && !_dcc.IsGrounded)
		{
			if (base.Energy >= kStompCost)
			{
				_movementVector.y = -1f;
				_stompTime = 0f;
				_stomping = true;
				_dcc.DragonCollisionController.InfiniteInmuneOnSpecialHability(true);
				_dcc.SetAnimatorBool("Stomp", true);
				MasterAudio.PlaySoundAndForget("GPDoubleJump");
				MasterAudio.PlaySoundAndForget("GPDragonVoice");
				base.Energy -= kStompCost;
			}
			else
			{
				NoEnergyEffect();
			}
		}
	}

	public override float IncrementAttack()
	{
		return (!_applyIncrementDamage) ? base.IncrementAttack() : StompDamage;
	}

	private void Stomped()
	{
		List<IEnemy> enemies = IGameController.IGCInstance.GetEnemies();
		for (int i = 0; i < enemies.Count; i++)
		{
			IEnemy enemy = enemies[i];
			if ((bool)enemy && enemy.gameObject != base.transform.gameObject && enemy.GetEnemyType() != EnemyType.KICKING_BOMB && Vector3.SqrMagnitude(enemy.transform.position - base.transform.position) < 16f)
			{
				if (StunTime > 0f)
				{
					enemy.StunEnemy(StunTime);
				}
				if (enemy.IsStackEnemy())
				{
					enemy.RemoveFromStackableFormation();
				}
				if (!enemy.InmuneToForces)
				{
					Vector3 direction = enemy.transform.position - base.transform.position;
					direction.y = 0f;
					direction.Normalize();
					direction *= 10f;
					direction.y = 7f;
					BouncingEffect bouncingEffect = enemy.gameObject.AddComponent<BouncingEffect>();
					bouncingEffect.Init(direction, -20f, 0.4f, 2f);
				}
			}
		}
		List<Box> boxes = IGameController.IGCInstance.GetBoxes();
		for (int j = 0; j < boxes.Count; j++)
		{
			float num = Vector3.SqrMagnitude(boxes[j].transform.position - base.transform.position);
			if (num < 16f)
			{
				boxes[j].InstantlyDestroy();
			}
		}
		List<Egg> eggs = IGameController.IGCInstance.GetEggs();
		for (int k = 0; k < eggs.Count; k++)
		{
			float num2 = Vector3.SqrMagnitude(eggs[k].transform.position - base.transform.position);
			if (num2 < 16f)
			{
				eggs[k].OnHit(base.gameObject);
			}
		}
		List<BreakableBlock> breakableBlocks = IGameController.IGCInstance.GetBreakableBlocks();
		for (int l = 0; l < breakableBlocks.Count; l++)
		{
			float num3 = Vector3.SqrMagnitude(breakableBlocks[l].transform.position - base.transform.position);
			if (num3 < 16f)
			{
				breakableBlocks[l].Break();
			}
		}
		iTween.ShakePosition(Camera.main.gameObject, iTween.Hash("amount", new Vector3(0.3f, 0.3f, 0.3f), "time", 0.3f));
		MasterAudio.PlaySound3DAtVector3AndForget("GPStompAttack", base.transform.position);
		Object.Destroy(Object.Instantiate(Resources.Load("Particle log smash"), base.transform.position + Vector3.up * 0.1f, base.transform.rotation), 2f);
		_dcc.SetAnimatorBool("Stomp", false);
	}
}
