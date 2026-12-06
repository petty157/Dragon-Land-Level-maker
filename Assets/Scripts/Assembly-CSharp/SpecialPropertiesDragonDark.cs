using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

public class SpecialPropertiesDragonDark : ISpecialProperties
{
	public override void SetParticles()
	{
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.DARK_SPECIALATTACK).CreatePool(ParticleManager.LowPoolSize);
	}

	public override void PerformSpecialAttack()
	{
		DragonCharacterController component = GetComponent<DragonCharacterController>();
		if (component != null)
		{
			component.SetAnimatorTrigger("Fire");
			GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.DARK_SPECIALATTACK, base.transform.position, LayerMask.NameToLayer("Projectile"));
			gameObject.transform.position = component.Bone.position;
			gameObject.transform.forward = component.transform.forward;
			gameObject.GetComponent<DragonDarkBreath>().AttackPower = _attackPower;
			MasterAudio.PlaySoundAndForget("GPSpecialAttackDragonBlizzard");
		}
	}
}
