using System.Collections;
using UnityEngine;

public class FlameTrap : MonoBehaviour
{
	public int damage = 10;

	private float _duration = 5f;

	private float _durationCounter;

	private bool _emitting = true;

	private void Update()
	{
		_durationCounter += Time.deltaTime;
		if (_durationCounter >= _duration)
		{
			_emitting = false;
			GetComponent<ParticleEmitter>().emit = false;
			StartCoroutine(WaitAndDestroy(0.5f));
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (_emitting && other.tag == "Player")
		{
			other.GetComponent<DragonCharacterController>().GetCollisionController().HitByTrap(other.transform.position - base.transform.position, damage, "FlameTrap");
		}
	}

	public void SetDuration(float duration)
	{
		_duration = duration;
	}

	private IEnumerator WaitAndDestroy(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		Object.Destroy(base.gameObject);
	}
}
