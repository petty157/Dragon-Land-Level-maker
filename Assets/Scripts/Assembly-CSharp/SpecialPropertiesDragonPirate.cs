using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

public class SpecialPropertiesDragonPirate : ISpecialProperties
{
	public override void SetParticles()
	{
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.PIRATE).CreatePool(ParticleManager.LowPoolSize);
		ParticleManager.Instance.GetParticleSystemByParticleType(ParticleManager.ParticleType.SPAWN).CreatePool(ParticleManager.MediumPoolSize);
	}

	public override void PerformSpecialAttack()
	{
		Apk03SettingsRuntime.PerformPirateSpecialAttack(this);
		MasterAudio.PlaySoundAndForget("GPSpecialAttackDragonPirate");
	}
}
