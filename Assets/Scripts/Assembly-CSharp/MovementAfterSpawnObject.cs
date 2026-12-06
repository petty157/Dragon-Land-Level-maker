using System;
using System.Collections.Generic;
using UnityEngine;

public class MovementAfterSpawnObject : MonoBehaviour
{
	private enum PhaseMovement
	{
		DELAY = 0,
		MOVEMENT = 1
	}

	public float delaySpawn = 2f;

	public float timeMovement = 2f;

	public bool ApplyRotation;

	public List<Transform> points = new List<Transform>();

	private int _idPoint;

	private Vector3 _startPosition = Vector3.zero;

	private Quaternion _startRotation = Quaternion.identity;

	private PhaseMovement _phase;

	private GameObject _particleSea;

	private GameObject _particleBase;

	private Transform _parentParticles;

	private Action _callbackFinish;

	private bool _finish;

	private float _deltaTime;

	public void SetCallbackFinish(Action callback)
	{
		_callbackFinish = callback;
	}

	private void Start()
	{
		_startPosition = base.transform.position;
		_startRotation = base.transform.rotation;
		_parentParticles = base.transform.Find("wow_waterfalling_fx");
		if ((bool)_parentParticles)
		{
			_parentParticles.gameObject.SetActive(true);
		}
		if (delaySpawn == 0f)
		{
			_phase = PhaseMovement.MOVEMENT;
			if (points.Count < 2)
			{
				UnityEngine.Object.Destroy(this);
			}
			_startPosition = points[_idPoint].position;
			_idPoint = 1;
		}
	}

	private void Update()
	{
		_deltaTime += Time.deltaTime;
		switch (_phase)
		{
		case PhaseMovement.DELAY:
			CheckDelay();
			break;
		case PhaseMovement.MOVEMENT:
			CheckMovement();
			break;
		}
	}

	private void FixedUpdate()
	{
		if (_phase == PhaseMovement.MOVEMENT)
		{
			CheckMovementRigidBody();
		}
	}

	private void CheckDelay()
	{
		if (_deltaTime >= delaySpawn)
		{
			_deltaTime = 0f;
			_phase = PhaseMovement.MOVEMENT;
			if (points.Count < 2)
			{
				UnityEngine.Object.Destroy(this);
			}
			_startPosition = points[_idPoint].position;
			_idPoint = 1;
		}
	}

	private void CheckMovementRigidBody()
	{
		if (_idPoint < points.Count && (bool)base.transform.GetComponent<Rigidbody>())
		{
			base.transform.GetComponent<Rigidbody>().MovePosition(Vector3.Lerp(_startPosition, points[_idPoint].position, _deltaTime / timeMovement));
			if (ApplyRotation && (bool)base.transform.GetComponent<Rigidbody>())
			{
				base.transform.GetComponent<Rigidbody>().MoveRotation(Quaternion.Lerp(_startRotation, points[_idPoint].rotation, _deltaTime / timeMovement));
			}
		}
	}

	private void CheckMovement()
	{
		if (_deltaTime >= timeMovement && !_finish)
		{
			base.transform.position = points[_idPoint].position;
			_idPoint++;
			if (_idPoint >= points.Count)
			{
				UnityEngine.Object.DestroyImmediate(_particleBase);
				UnityEngine.Object.DestroyImmediate(_particleSea);
				for (int i = 0; i < base.transform.childCount; i++)
				{
					Transform child = base.transform.GetChild(i);
					IEnemy component = child.GetComponent<IEnemy>();
					if ((bool)component)
					{
						component.CanAffectWater = true;
					}
				}
				if (_callbackFinish != null)
				{
					_callbackFinish();
				}
				if ((bool)_parentParticles)
				{
					for (int j = 0; j < _parentParticles.childCount; j++)
					{
						ParticleSystem component2 = _parentParticles.GetChild(j).GetComponent<ParticleSystem>();
						if (component2 != null)
						{
							component2.Stop();
						}
					}
					UnityEngine.Object.Destroy(_parentParticles.gameObject, 4f);
				}
				_finish = true;
				UnityEngine.Object.Destroy(this, 4f);
			}
		}
		float num = _deltaTime / timeMovement;
		num = Mathf.Sin(num * (float)Math.PI * 0.5f);
		if (_idPoint < points.Count && !base.transform.GetComponent<Rigidbody>())
		{
			base.transform.position = Vector3.Lerp(_startPosition, points[_idPoint].position, num);
		}
		if (_idPoint < points.Count && ApplyRotation && !base.transform.GetComponent<Rigidbody>())
		{
			base.transform.rotation = Quaternion.Lerp(_startRotation, points[_idPoint].rotation, num);
		}
	}
}
