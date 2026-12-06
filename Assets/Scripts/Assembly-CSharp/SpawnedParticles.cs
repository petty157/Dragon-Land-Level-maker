using UnityEngine;

internal struct SpawnedParticles
{
	public GameObject gameObject;

	public ParticleSystem[] particleSystems;

	public SpawnedParticles(GameObject go)
	{
		gameObject = go;
		particleSystems = go.GetComponentsInChildren<ParticleSystem>();
	}
}
