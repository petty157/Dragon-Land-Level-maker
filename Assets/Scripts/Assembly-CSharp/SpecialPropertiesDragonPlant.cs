using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

public class SpecialPropertiesDragonPlant : ISpecialProperties
{
	private const float Duration = 1.15f;

	private bool _active;

	private float _durationCounter;

	private void FixedUpdate()
	{
		if (_active)
		{
			_durationCounter += Time.fixedDeltaTime;
			if (_durationCounter >= 1.15f)
			{
				_active = false;
			}
		}
	}

	public override void SetParticles()
	{
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.PLANT_SPECIALATTACK1).CreatePool(ParticleManager.LowPoolSize);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.PLANT_SPECIALATTACK2).CreatePool(ParticleManager.LowPoolSize);
	}

	public override bool CanBeHitByEnemy(IEnemy enemy)
	{
		return !_active;
	}

	public override void EnemyHitSpecialAttack(IEnemy enemy)
	{
		enemy.InstantDeath();
		EffectDeathSpecialEarth effectDeathSpecialEarth = enemy.gameObject.AddComponent<EffectDeathSpecialEarth>();
		effectDeathSpecialEarth.SetEffectParams(0.5f, base.transform.position, 4f, 3f);
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ENEMY_STARS1, base.transform.position + Vector3.up * 0.5f, Quaternion.LookRotation(Vector3.up), enemy.gameObject.transform);
	}

	public override void PerformSpecialAttack()
	{
		GameObject gameObject = Object.Instantiate(Resources.Load("PlantSpecialAttackHitBox")) as GameObject;
		gameObject.GetComponent<PlantSpecialAttackHitBox>().SetProperties(1.5f, 0.2f, 0.2f, 3.1f);
		gameObject.transform.position = base.transform.position;
		gameObject.transform.parent = base.transform;
		gameObject.GetComponent<PlantSpecialAttackHitBox>().AttackPower = _attackPower;
		_dcc.SetAnimatorTrigger("SpecialAttack");
		MasterAudio.PlaySoundAndForget("GPSpecialAttackDragonPlant");
		_durationCounter = 0f;
		_active = true;
	}
}
