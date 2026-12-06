using DarkTonic.MasterAudio;
using UnityEngine;

public class DragonMovementControllerFlapWings : DragonMovementController
{
	private int kFlapCost = 8;

	private float kFlapJumpIntensity = 1f;

	private int incrementFlap;

	private float kIncrement = 1f;

	private int _kMaxJumps = 6;

	public override void Start()
	{
		base.Start();
		kIncrement = GameData.Instance.GetGlobalSettingsByKey("max_increment_flap_wings");
		kFlapCost = GetSpecialSkillData().EnergyCost;
		_kMaxJumps = base.Energy / kFlapCost;
		ProxyPadController.Instance.PadControlManager.RegisterEventJustPressed(IPadControlInputManager.kGameFlyname, TriggerSpecialAbility);
	}

	public override void Update()
	{
		base.Update();
		if (_dcc.IsGrounded)
		{
			incrementFlap = 0;
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	public override void TriggerSpecialAbility()
	{
		base.TriggerSpecialAbility();
		if (IGameController.IGCInstance.LevelStarted)
		{
			FlapJump();
		}
	}

	public override bool HitEnemy(IEnemy enemy)
	{
		base.HitEnemy(enemy);
		return false;
	}

	private void FlapJump()
	{
		if (_dcc.DragonInputsController.IgnoreInput || _dcc.DragonInputsController.IgnoreJump)
		{
			return;
		}
		if (base.Energy >= kFlapCost)
		{
			_movementVector.y = kFlapJumpIntensity + (1f - (float)incrementFlap / (float)_kMaxJumps) * kIncrement;
			_movementVector.y = Mathf.Max(_movementVector.y, 0f);
			_currentElasticityJump = kMovementElasticityJump;
			incrementFlap++;
			_dcc.SetAnimatorTrigger("FlapWings");
			_dcc.SetTriggerAnimationNetwork(NetworkDragon.TypeTriggerAnimation.Jump);
			if (IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon() == _dcc)
			{
				MasterAudio.PlaySoundAndForget("GPJump");
				MasterAudio.PlaySoundAndForget("GPDragonVoice");
			}
			base.Energy -= kFlapCost;
		}
		else
		{
			NoEnergyEffect();
		}
	}
}
