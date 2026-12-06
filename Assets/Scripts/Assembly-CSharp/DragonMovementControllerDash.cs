using DarkTonic.MasterAudio;
using UnityEngine;

public class DragonMovementControllerDash : DragonMovementController
{
	private int kDashCost = 15;

	private int DashDamage;

	private int DashStunTime = 1;

	public readonly float kDashTime = 0.4f;

	public readonly float kDashSpeed = 30f;

	private bool _dashing;

	private float _dashTime;

	private DragonDashTrigger _dashTrigger;

	private ParticleSystem _dashParticles;

	public override void Start()
	{
		base.Start();
		kDashCost = GetSpecialSkillData().EnergyCost;
		DashDamage = (int)GetSpecialSkillData().Damage;
		DashStunTime = (int)GetSpecialSkillData().StunTime;
		GameObject gameObject = Object.Instantiate(Resources.Load("DashTrigger"), base.transform.position + base.transform.up * 0.5f + base.transform.forward * 0.75f, base.transform.rotation) as GameObject;
		gameObject.transform.parent = base.transform;
		_dashTrigger = gameObject.GetComponent<DragonDashTrigger>();
		_dashTrigger.DMCdash = this;
		_dashTrigger.gameObject.SetActive(false);
		string path = "PFX_Metal_Dash";
		if (_dcc.DragonID == 3)
		{
			path = "PFX_Plant_Dash";
		}
		_dashParticles = (Object.Instantiate(Resources.Load(path), base.transform.position + base.transform.up * 0.5f, Quaternion.LookRotation(-base.transform.forward)) as GameObject).GetComponent<ParticleSystem>();
		_dashParticles.transform.parent = base.transform;
		_dashParticles.emissionRate = 0f;
		ProxyPadController.Instance.PadControlManager.RegisterEventJustPressed(IPadControlInputManager.kGameFlyname, TriggerSpecialAbility);
	}

	public override void Update()
	{
		base.Update();
	}

	private void Dash()
	{
		if (!_dcc.DragonInputsController.IgnoreInput && !_dcc.DragonInputsController.IgnoreJump)
		{
			if (base.Energy >= kDashCost)
			{
				_dashing = true;
				_dashTrigger.gameObject.SetActive(true);
				_dashTime = 0f;
				_dcc.SetAnimatorBool("Dash", true);
				MasterAudio.PlaySoundAndForget("GPDashAttack");
				MasterAudio.PlaySoundAndForget("GPDragonVoice");
				base.Energy -= kDashCost;
			}
			else
			{
				NoEnergyEffect();
			}
		}
	}

	private void StopDash()
	{
		if (_dashing)
		{
			_dashing = false;
			_dcc.SetAnimatorBool("Dash", false);
			_movementVector.y = 0f;
			_dashTrigger.gameObject.SetActive(false);
			_dashParticles.emissionRate = 0f;
		}
	}

	public override void Jump()
	{
		if (!_dashing)
		{
			base.Jump();
		}
	}

	public override void JumpInstant(float intensity)
	{
		if (!_dashing)
		{
			base.JumpInstant(intensity);
		}
	}

	protected override void ApplyInputForcesStandard()
	{
		if (_dashing)
		{
			float num = Mathf.Lerp(kDashSpeed, 0f, _dashTime / kDashTime);
			_charController.Move(base.transform.forward * num * Time.deltaTime);
		}
		else
		{
			base.ApplyInputForcesStandard();
		}
	}

	protected override void CheckDragonStates()
	{
		base.CheckDragonStates();
		if (_dashing)
		{
			_dashTime += Time.deltaTime;
			if (_dashTime > kDashTime)
			{
				StopDash();
			}
			_dashParticles.emissionRate = Mathf.Lerp(10f, 0f, _dashTime / kDashTime);
		}
	}

	public override bool HitEnemy(IEnemy enemy)
	{
		if (_dashing)
		{
			DashingHitEnemyLogic(enemy);
			return true;
		}
		return base.HitEnemy(enemy);
	}

	public override bool HitByEnemy(IEnemy enemy)
	{
		if (_dashing)
		{
			DashingHitEnemyLogic(enemy);
			return true;
		}
		return base.HitByEnemy(enemy);
	}

	public void DashingHitEnemyLogic(IEnemy enemy)
	{
		if (DashStunTime > 0 && !enemy.InmuneToForces)
		{
			enemy.StunEnemy(DashStunTime);
		}
		if (DashDamage > 0 && !enemy.InmuneToForces)
		{
			enemy.TakesDamage(DashDamage);
		}
		if (enemy.IsStackEnemy())
		{
			enemy.RemoveFromStackableFormation();
		}
		if (!enemy.InmuneToForces)
		{
			Vector3 impactForce = GetImpactForce(enemy);
			BouncingEffect bouncingEffect = enemy.gameObject.AddComponent<BouncingEffect>();
			bouncingEffect.Init(impactForce, -25f, 0.4f, 1f);
			enemy.StunEnemy(2f);
			if (_dcc.PowerUpDragonController.IsInvincible)
			{
				enemy.InstantDeath();
			}
		}
		else
		{
			base.HitByEnemy(enemy);
		}
	}

	public Vector3 GetImpactForce(IEnemy enemy)
	{
		Vector3 zero = Vector3.zero;
		if (_dashTime > kDashTime * 0.6f)
		{
			zero = base.transform.forward * 10f;
			zero.y = 10f;
		}
		else if (base.transform.InverseTransformPoint(enemy.transform.position).x < 0f)
		{
			zero = base.transform.forward * 10f + -base.transform.right * 5f;
			zero.y = 10f;
		}
		else
		{
			zero = base.transform.forward * 10f + base.transform.right * 5f;
			zero.y = 10f;
		}
		return zero;
	}

	public override void TriggerSpecialAbility()
	{
		base.TriggerSpecialAbility();
		if (IGameController.IGCInstance.LevelStarted)
		{
			Dash();
		}
	}

	public override void ResetSpecialAbilities()
	{
		_dashing = false;
		_dcc.SetAnimatorBool("Dash", false);
		_dashTrigger.gameObject.SetActive(false);
	}
}
