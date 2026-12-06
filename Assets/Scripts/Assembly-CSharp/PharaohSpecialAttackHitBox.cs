using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class PharaohSpecialAttackHitBox : MonoBehaviour
{
	public SphereCollider Collider;

	private float _startSize;

	private float _endSize;

	private float _duration;

	private float _growTime;

	private float _counter;

	private bool _active;

	private void Start()
	{
	}

	private void FixedUpdate()
	{
		if (_active)
		{
			_counter += Time.fixedDeltaTime;
			Collider.radius = Mathf.Lerp(_startSize, _endSize, _counter / _growTime);
			if (_counter >= _duration)
			{
				Object.Destroy(base.gameObject);
			}
		}
	}

	public void SetProperties(float duration, float growTime, float startSize, float endSize)
	{
		_startSize = startSize;
		_endSize = endSize;
		_duration = duration;
		_growTime = growTime;
		_counter = 0f;
		_active = true;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Enemy")
		{
			IEnemy component = other.GetComponent<IEnemy>();
			if (component != null)
			{
				component.InstantDeath();
				EffectDeathSpecialPharaoh effectDeathSpecialPharaoh = component.gameObject.AddComponent<EffectDeathSpecialPharaoh>();
				effectDeathSpecialPharaoh.SetEffectParams(0.5f, base.transform.position, 4f, 3f);
				GameObject gameObject = Object.Instantiate(Resources.Load("Particle Whirlwind Dead Effect")) as GameObject;
				gameObject.transform.parent = component.gameObject.transform;
				gameObject.transform.localPosition = Vector3.zero;
			}
		}
	}

	private void OnDrawGizmos()
	{
		Color green = Color.green;
		green.a = 0.5f;
		Gizmos.color = green;
		Gizmos.DrawSphere(base.transform.position, Collider.radius);
	}
}
