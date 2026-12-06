using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

public class SpecialPropertiesDragonIceCube : ISpecialProperties
{
	public override void SetParticles()
	{
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.ICECUBE_SPECIALATTACK).CreatePool(ParticleManager.LowPoolSize);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.ICE).CreatePool(ParticleManager.MediumPoolSize);
	}

	public override void PerformSpecialAttack()
	{
		DragonCharacterController component = GetComponent<DragonCharacterController>();
		if (component != null)
		{
			component.SetAnimatorTrigger("Fire");
			GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ICECUBE_SPECIALATTACK, base.transform.position, LayerMask.NameToLayer("Projectile"));
			gameObject.GetComponent<DragonIceExpansiveDeath>().AttackPower = _attackPower;
			MasterAudio.PlaySoundAndForget("GPSpecialAttackDragonBlizzard");
		}
	}
}
