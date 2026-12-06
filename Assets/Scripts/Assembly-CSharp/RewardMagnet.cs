using System;
using UnityEngine;

public class RewardMagnet : MonoBehaviour
{
	private enum PhaseMovement
	{
		WAIT = 0,
		BOUNCING_DOWN = 1,
		BOUNCING_UP = 2,
		GO_TARGET = 3,
		END = 4
	}

	private const float kTimeMoveToPlayer = 0.5f;

	private const float kTimeWaiting = 0.5f;

	private const float kTimeBouncingDown = 0.25f;

	private const float kTimeBouncingUp = 0.25f;

	private const float kOffsetParabole = 2f;

	private const float kOffsetBouncingDown = -0.25f;

	private const float kOffsetBouncingUp = 1f;

	private const float kVelocityRotation = 3600f;

	private const float kMaxAccelRotation = 1f;

	private float _time;

	private PhaseMovement _phase;

	private Vector3 _startPosition = Vector3.zero;

	private Vector3 _localScale = Vector3.zero;

	private float _accelerationRotation;

	public Action CallbackEnd;

	private void Start()
	{
		Shadow shadow = base.gameObject.AddComponent<Shadow>();
		shadow.Scale = 0.5f;
		shadow.HaveToUpdateFloor = true;
		shadow.AttachToParent = true;
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.COIN, base.transform.position);
		_startPosition = base.transform.position;
		_localScale = base.transform.localScale;
	}

	private void UpdateWaiting()
	{
		_time += Time.deltaTime;
		if (_time > 0.5f)
		{
			_time = 0f;
			_phase = PhaseMovement.BOUNCING_DOWN;
			_startPosition = base.transform.position;
		}
	}

	private void UpdateBouncingDown()
	{
		_time += Time.deltaTime;
		if (_time > 0.25f)
		{
			_time = 0f;
			_phase = PhaseMovement.BOUNCING_UP;
			_startPosition = base.transform.position;
		}
		else
		{
			Vector3 position = Vector3.Lerp(_startPosition, _startPosition + Vector3.up * -0.25f, _time / 0.25f * (_time / 0.25f));
			base.transform.position = position;
			_accelerationRotation += Time.deltaTime;
			base.transform.Rotate(Vector3.up * Mathf.Min(_accelerationRotation * _accelerationRotation * _accelerationRotation, 1f) * 3600f * Time.deltaTime);
		}
	}

	private void UpdateBouncingUp()
	{
		_time += Time.deltaTime;
		if (_time > 0.25f)
		{
			_time = 0f;
			_phase = PhaseMovement.GO_TARGET;
			_startPosition = base.transform.position;
		}
		else
		{
			Vector3 position = Vector3.Lerp(_startPosition, _startPosition + Vector3.up * 1f, _time / 0.25f * (_time / 0.25f));
			base.transform.position = position;
			_accelerationRotation += Time.deltaTime;
			base.transform.Rotate(Vector3.up * Mathf.Min(_accelerationRotation * _accelerationRotation * _accelerationRotation, 1f) * 3600f * Time.deltaTime);
		}
	}

	private void UpdateGoTarget()
	{
		Vector3 vector = Mathf.Sin((float)Math.PI * _time / 0.5f) * Vector3.up * 2f;
		Vector3 vector2 = Vector3.Lerp(_startPosition, IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position, _time / 0.5f);
		base.transform.position = vector2 + vector;
		base.transform.localScale = Vector3.Lerp(_localScale, Vector3.zero, _time / 0.5f * (_time / 0.5f));
		_accelerationRotation += Time.deltaTime;
		base.transform.Rotate(Vector3.up * Mathf.Min(_accelerationRotation * _accelerationRotation * _accelerationRotation, 1f) * 3600f * Time.deltaTime);
		if (_time < 0.5f)
		{
			_time += Time.deltaTime;
			return;
		}
		UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("PFX_giftbox_take"), base.transform.position, Quaternion.identity), 3f);
		_phase = PhaseMovement.END;
		if (CallbackEnd != null)
		{
			CallbackEnd();
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	private void UpdateState()
	{
		switch (_phase)
		{
		case PhaseMovement.WAIT:
			UpdateWaiting();
			break;
		case PhaseMovement.BOUNCING_DOWN:
			UpdateBouncingDown();
			break;
		case PhaseMovement.BOUNCING_UP:
			UpdateBouncingUp();
			break;
		case PhaseMovement.GO_TARGET:
			UpdateGoTarget();
			break;
		case PhaseMovement.END:
			break;
		}
	}

	private void Update()
	{
		if (_phase != PhaseMovement.END)
		{
			UpdateState();
		}
	}
}
