using UnityEngine;

public class BouncingEffect : MonoBehaviour
{
	private Vector3 _direction;

	private float _currentVerticalSpeed;

	private float _currentHorizontalSpeed;

	private float _gravity;

	private float _bounceEficiency;

	private float _airDrag;

	private Transform _influence;

	private float _influenceFactor;

	private bool _wasKinematic;

	private void Start()
	{
		DestroyPreviousBouncings();
		if ((bool)GetComponent<Rigidbody>())
		{
			_wasKinematic = GetComponent<Rigidbody>().isKinematic;
			GetComponent<Rigidbody>().isKinematic = false;
		}
		IEnemy component = GetComponent<IEnemy>();
		if (component.IsStackEnemy())
		{
			component.RemoveFromStackableFormation();
		}
	}

	private void OnDestroy()
	{
		if ((bool)GetComponent<Rigidbody>())
		{
			GetComponent<Rigidbody>().isKinematic = _wasKinematic;
		}
	}

	public void Init(Vector3 direction, float gravity, float bounceEfficiency, float airDrag)
	{
		_currentVerticalSpeed = direction.y;
		direction.y = 0f;
		_currentHorizontalSpeed = direction.magnitude;
		_direction = direction.normalized;
		_gravity = gravity;
		_bounceEficiency = bounceEfficiency;
		_airDrag = airDrag;
	}

	public void SetInfluence(Transform influence, float influenceFactor)
	{
		_influence = influence;
		_influenceFactor = influenceFactor;
	}

	private void FixedUpdate()
	{
		GetComponent<Rigidbody>().velocity = Vector3.zero;
		if ((bool)_influence)
		{
			Vector3 rhs = _influence.position - base.transform.position;
			rhs.y = 0f;
			rhs.Normalize();
			int num = ((Vector3.Cross(_direction, rhs).y > 0f) ? 1 : (-1));
			_direction = Quaternion.AngleAxis((float)num * _influenceFactor * Time.deltaTime, Vector3.up) * _direction;
		}
		Vector3 position = base.transform.position;
		position += _direction * _currentHorizontalSpeed * Time.deltaTime;
		position += Vector3.up * _currentVerticalSpeed * Time.deltaTime;
		PrototypeHelper.MovementProjectile(base.transform, position);
		_currentVerticalSpeed += _gravity * Time.deltaTime;
		_currentHorizontalSpeed *= 1f - _airDrag * Time.deltaTime;
		_currentVerticalSpeed *= 1f - _airDrag * Time.deltaTime;
		if (_currentHorizontalSpeed < 1.5f && Mathf.Abs(_currentVerticalSpeed) < 1f)
		{
			Object.Destroy(this);
		}
	}

	private void OnCollisionStay(Collision collision)
	{
		ContactPoint[] contacts = collision.contacts;
		for (int i = 0; i < contacts.Length; i++)
		{
			ContactPoint contactPoint = contacts[i];
			if (collision.collider.isTrigger)
			{
				continue;
			}
			float num = Vector3.Angle(contactPoint.normal, Vector3.up);
			if (num < 5f && _currentVerticalSpeed < 0f)
			{
				_currentVerticalSpeed = Mathf.Abs(_currentVerticalSpeed * _bounceEficiency);
				continue;
			}
			float num2 = Vector3.Angle(_direction, -contactPoint.normal);
			if (num2 < 90f)
			{
				Vector3 vector = Vector3.Reflect(_direction, contactPoint.normal);
				if (Vector3.Angle(contactPoint.normal, vector) < 90f)
				{
					_direction = vector;
					_direction.y = 0f;
					_direction.Normalize();
					_currentHorizontalSpeed *= _bounceEficiency;
				}
			}
		}
	}

	private void DestroyPreviousBouncings()
	{
		BouncingEffect[] components = GetComponents<BouncingEffect>();
		if (components.Length <= 1)
		{
			return;
		}
		for (int i = 0; i < components.Length; i++)
		{
			if (components[i] != this)
			{
				Object.Destroy(components[i]);
			}
		}
	}
}
