using UnityEngine;

public class FlameTrapSpawner : MonoBehaviour
{
	public GameObject FlamePrefab;

	public GameObject FlameAnchor;

	public float FlameInterval;

	public float FlameDuration;

	private GameObject _flameParticleEmitter;

	private bool _emitting;

	private float _intervalCounter = 3f;

	private float _emitCounter = 3f;

	private void Update()
	{
		if (!_emitting)
		{
			_intervalCounter += Time.deltaTime;
			if (_intervalCounter >= FlameInterval)
			{
				SpawnFlame();
				_intervalCounter = 0f;
				_emitting = true;
			}
		}
		else
		{
			_emitCounter += Time.deltaTime;
			if (_emitCounter >= FlameDuration)
			{
				_emitCounter = 0f;
				_emitting = false;
			}
		}
	}

	private void SpawnFlame()
	{
		_flameParticleEmitter = Object.Instantiate(FlamePrefab);
		_flameParticleEmitter.transform.position = FlameAnchor.transform.position;
		_flameParticleEmitter.transform.rotation = FlameAnchor.transform.rotation;
		_flameParticleEmitter.GetComponent<FlameTrap>().SetDuration(FlameDuration);
	}
}
