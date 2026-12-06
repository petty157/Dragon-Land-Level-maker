using DarkTonic.MasterAudio;
using UnityEngine;

public class DragonMovementControllerClaw : DragonMovementController
{
	private const float kTimeBetweenClaws = 0.5f;

	private int kClawCost = 10;

	private float _resetCounter;

	public override void Start()
	{
		base.Start();
		kClawCost = GetSpecialSkillData().EnergyCost;
		ProxyPadController.Instance.PadControlManager.RegisterEventJustPressed(IPadControlInputManager.kGameFlyname, TriggerSpecialAbility);
	}

	public override void Update()
	{
		base.Update();
		_resetCounter += Time.deltaTime;
	}

	public override void TriggerSpecialAbility()
	{
		base.TriggerSpecialAbility();
		if (IGameController.IGCInstance.LevelStarted)
		{
			ClawAttack();
		}
	}

	private void ClawAttack()
	{
		if (!(_resetCounter > 0.5f))
		{
			return;
		}
		if (base.Energy >= kClawCost)
		{
			GameObject gameObject = Object.Instantiate(Resources.Load("ClawAttack"), base.transform.position + base.transform.forward * 0.75f + base.transform.up * 0.5f, base.transform.rotation) as GameObject;
			gameObject.transform.parent = base.transform;
			gameObject.transform.GetChild(0).transform.position = base.transform.position + base.transform.up * 0.5f;
			_dcc.SetAnimatorTrigger("TailAttack");
			MasterAudio.PlaySoundAndForget("GPClawAttack");
			DragonClaw component = gameObject.GetComponent<DragonClaw>();
			if (component != null)
			{
				component.SetDragon(_dcc);
				component.ClawDamage = (int)GetSpecialSkillData().Damage;
				component.StunTime = (int)GetSpecialSkillData().StunTime;
			}
			Object.Destroy(gameObject, 1f);
			_resetCounter = 0f;
			base.Energy -= kClawCost;
		}
		else
		{
			NoEnergyEffect();
		}
	}
}
