using UnityEngine;

public class ParticleWaterSpawner : MonoBehaviour
{
	public float StaySpawnTime = 0.25f;

	private float _lastSpawnTime;

	private void Start()
	{
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.WATER_SPLASH);
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.WATER_SPLASH_IN_OUT, other.transform.position, other.transform.rotation);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.WATER_SPLASH_IN_OUT, other.transform.position, other.transform.rotation);
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player") && Time.time - _lastSpawnTime > StaySpawnTime)
		{
			_lastSpawnTime = Time.time;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.WATER_SPLASH_STAY, other.transform.position, other.transform.rotation);
		}
	}
}
