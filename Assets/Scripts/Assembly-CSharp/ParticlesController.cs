using UnityEngine;

public class ParticlesController : MonoBehaviour
{
	private void Attack01()
	{
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.PLANT_SPECIALATTACK1, base.transform.position, base.transform.rotation);
	}

	private void Attack01Attached()
	{
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.PLANT_SPECIALATTACK1, Vector3.zero, Quaternion.identity, base.transform);
	}

	private void Attack02()
	{
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.PLANT_SPECIALATTACK2, base.transform.position, base.transform.rotation);
	}

	private void Attack02Attached()
	{
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.PLANT_SPECIALATTACK2, Vector3.zero, Quaternion.identity, base.transform);
	}

	private void Glide()
	{
	}
}
