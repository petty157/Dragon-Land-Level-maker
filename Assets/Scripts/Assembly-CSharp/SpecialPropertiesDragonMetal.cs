using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

public class SpecialPropertiesDragonMetal : ISpecialProperties
{
	public override void SetParticles()
	{
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.METAL_SPECIALATTACK).CreatePool(ParticleManager.LowPoolSize);
	}

	public override void PerformSpecialAttack()
	{
		DragonCharacterController component = GetComponent<DragonCharacterController>();
		if (component != null)
		{
			component.SetAnimatorTrigger("Fire");
			Vector3 position = base.transform.position + (base.transform.up + base.transform.forward) * 0.5f;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.FIREBALL_SHOT, position, base.transform.rotation);
			GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.METAL_SPECIALATTACK, position, base.transform.rotation, LayerMask.NameToLayer("Projectile"));
			gameObject.GetComponent<MetalBall>().AttackPower = _attackPower;
			MasterAudio.PlaySoundAndForget("GPSpecialAttackDragonMetal");
		}
	}
}
