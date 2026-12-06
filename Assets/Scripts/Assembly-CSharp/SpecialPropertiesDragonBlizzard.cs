using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

public class SpecialPropertiesDragonBlizzard : ISpecialProperties
{
	public override void SetParticles()
	{
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.BLIZZARD_SPECIALATTACK).CreatePool(ParticleManager.LowPoolSize);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.ICE).CreatePool(ParticleManager.MediumPoolSize);
	}

	public override void PerformSpecialAttack()
	{
		DragonCharacterController component = GetComponent<DragonCharacterController>();
		if (component != null)
		{
			component.SetAnimatorTrigger("Fire");
			Vector3 position = base.transform.position + (base.transform.up + base.transform.forward) * 0.5f;
			GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.BLIZZARD_SPECIALATTACK, position, LayerMask.NameToLayer("Projectile"));
			gameObject.transform.parent = component.Bone;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localScale = Vector3.one;
			gameObject.GetComponent<DragonIceBreath>().AttackPower = _attackPower;
			MasterAudio.PlaySoundAndForget("GPSpecialAttackDragonMetal");
		}
	}
}
