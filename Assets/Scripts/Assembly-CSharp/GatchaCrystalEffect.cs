using UnityEngine;

public class GatchaCrystalEffect : MonoBehaviour
{
	public GameObject CrystalPrefab;
	public float Radius;
	public float CrystalSpawnTime;
	public float CrystalDownDuration;
	public float CrystalRotateTransition;
	public float RotationEffectDuration;
	public float RotationBaseSpeed;
	public float RotationMaxSpeed;
	public float CircleBaseSpeed;
	public float CircleMaxSpeed;
	public float TimeBeforeDestroy;
	public ParticleSystem PassiveParticles;
	public ParticleSystem RotationParticles;
	public ParticleSystem ExplosionParticles;
}
