using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

public class SpecialPropertiesDragonFire : ISpecialProperties
{
	private GameObject _particleFire;

	public override void SetParticles()
	{
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.FLAME).CreatePool(ParticleManager.LowPoolSize);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.FLAME_BIG).CreatePool(ParticleManager.MediumPoolSize);
	}

	public override void PerformSpecialAttack()
	{
		DragonCharacterController component = GetComponent<DragonCharacterController>();
		if (component != null)
		{
			component.SetAnimatorTrigger("Fire");
			_particleFire = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.FLAME, base.transform.position, component.Bone, LayerMask.NameToLayer("Projectile"));
			_particleFire.transform.localPosition = Vector3.zero;
			_particleFire.transform.localRotation = Quaternion.identity;
			_particleFire.transform.localScale = Vector3.one;
			_particleFire.GetComponent<DragonFireball>().AttackPower = _attackPower;
			MasterAudio.PlaySoundAndForget("GPSpecialAttackDragonFire");
		}
	}

	public override void ReleaseAttack()
	{
		if (_particleFire != null && _particleFire.activeSelf)
		{
			_particleFire.SetActive(false);
		}
	}
}
