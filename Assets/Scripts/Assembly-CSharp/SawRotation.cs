using System.Collections;
using UnityEngine;

public class SawRotation : MonoBehaviour
{
	private enum PhaseMovement
	{
		Waiting = 0,
		Appear = 1,
		Movement = 2,
		Desappear = 3
	}

	public float MaxTimeArriveEnd = 2f;

	public float MaxTimeWaiting = 1f;

	public float MaxTimeAppearing = 1f;

	public float VelocityRotation = 1f;

	public Transform EndPoint;

	private Vector3 _startPoint;

	private Vector3 _endPoint;

	private float _delta;

	private float _deltaHeight;

	public int damage = 10;

	private PhaseMovement _phaseMovement;

	private int sign = 1;

	private void Start()
	{
		_endPoint = EndPoint.position;
		_deltaHeight = _endPoint.y - base.transform.position.y;
		StartCoroutine(startMovement());
	}

	private IEnumerator startMovement()
	{
		yield return new WaitForSeconds(MaxTimeWaiting);
		_phaseMovement = PhaseMovement.Appear;
		sign = 1;
	}

	private void AppearMovement()
	{
		_delta += Time.deltaTime;
		base.transform.position += Vector3.up * Time.deltaTime * _deltaHeight * sign / MaxTimeAppearing;
		if (_delta >= MaxTimeWaiting)
		{
			_delta = 0f;
			_startPoint = base.transform.position;
			_phaseMovement = (PhaseMovement)((int)(_phaseMovement + 1) % 4);
			if (_phaseMovement == PhaseMovement.Waiting)
			{
				StartCoroutine(startMovement());
			}
		}
	}

	private void Move()
	{
		_delta += Time.deltaTime;
		if (_delta >= MaxTimeArriveEnd / 2f)
		{
			if (sign == -1)
			{
				_phaseMovement = PhaseMovement.Desappear;
				_delta = 0f;
				base.transform.position = _startPoint;
			}
			else
			{
				sign = -1;
				_delta = 0f;
				base.transform.position = _endPoint;
			}
		}
		else if (sign > 0)
		{
			base.transform.position = Vector3.Lerp(_startPoint, _endPoint, _delta / (MaxTimeArriveEnd * 0.5f));
		}
		else
		{
			base.transform.position = Vector3.Lerp(_endPoint, _startPoint, _delta / (MaxTimeArriveEnd * 0.5f));
		}
	}

	private void Update()
	{
		base.transform.Rotate(Vector3.forward * 360f * Time.deltaTime * sign * VelocityRotation);
		switch (_phaseMovement)
		{
		case PhaseMovement.Appear:
		case PhaseMovement.Desappear:
			AppearMovement();
			break;
		case PhaseMovement.Movement:
			Move();
			break;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			Vector3 vector = base.transform.InverseTransformPoint(other.transform.position);
			Debug.LogWarning(vector);
			other.GetComponent<DragonCharacterController>().GetCollisionController().HitByTrap(Mathf.Sign(vector.z) * base.transform.forward, damage, "SawRotation");
		}
		else if (other.tag == "Enemy" && (bool)other.GetComponent<IEnemy>())
		{
			other.GetComponent<IEnemy>().InstantDeath();
		}
	}
}
