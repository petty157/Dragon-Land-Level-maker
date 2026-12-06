using System;
using System.Collections.Generic;
using UnityEngine;

public class DragonSwordTrigger : MonoBehaviour
{
	private const float kMaxDistanceVisiblity = 50f;

	private const float kMaxHeight = 4f;

	private const float kMaxAngle = 75f;

	private const float KAngleCircular = 25f;

	private const float kSpeed = 20f;

	private const float kMaxDistance = 10f;

	private ParticleSystem[] m_particleSystems;

	private GameObject _targetEnemy;

	private float _distance;

	private float _time;

	private int _sign = 1;

	private float _deltaTime;

	private float _maxDistance;

	private float _distanceCircular;

	private Vector3 _previousPosition = Vector3.zero;

	private Vector3 _startPosition = Vector3.zero;

	private Vector3 _localRight = Vector3.right;

	private Vector3 _endPosition = Vector3.zero;

	private Vector3 _previousOffset = Vector3.zero;

	private bool _isEnd;

	public GameObject parentSword;

	public GameObject mesh;

	private void OnEnable()
	{
		Apk03SettingsRuntime.EnsurePirateSwordPhysics(this);
		m_particleSystems = base.gameObject.GetComponentsInChildren<ParticleSystem>();
		_distance = 0f;
		_time = 0f;
		_sign = 1;
		_deltaTime = 0f;
		_maxDistance = 0f;
		_startPosition = parentSword.transform.position;
		_previousPosition = _startPosition;
		ChooseEnemy();
		_sign = (int)Mathf.Sign(UnityEngine.Random.Range(-10, 10));
		InitTrajectory();
		Vector3 localScale = mesh.transform.localScale;
		localScale.x = _sign;
		mesh.transform.localScale = localScale;
		_previousOffset = Vector3.zero;
		_isEnd = false;
	}

	private void ChooseEnemy()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("Enemy");
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < array.Length; i++)
		{
			list.Add(array[i]);
		}
		_targetEnemy = PrototypeHelper.ChooseEnemy(list, parentSword.transform, 75f, 4f, 50f);
		InitTrajectory();
	}

	private void OnTriggerEnter(Collider other)
	{
		Apk03SettingsRuntime.OnPirateSwordTriggerEnter(this, other);
		if (other.gameObject.tag == "Enemy" && PrototypeHelper.IsEnemy(other.gameObject) && !other.GetComponent<IEnemy>().IsDead() && !_isEnd)
		{
			GetComponent<DragonPirateDeath>().OnFlameEnemy(other);
			ChooseEnemy();
			return;
		}
		if (other.tag == "Boxes" && !_isEnd)
		{
			GetComponent<DragonPirateDeath>().OnFlameBoxes(other);
			_targetEnemy = null;
			return;
		}
		if (other.gameObject.layer == LayerMask.NameToLayer("Ground") && !_isEnd)
		{
			_isEnd = true;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, base.transform.position, Quaternion.LookRotation(Vector3.up));
			UnityEngine.Object.Destroy(parentSword);
			return;
		}
		DestroyableObject component = other.GetComponent<DestroyableObject>();
		if ((bool)component)
		{
			GetComponent<DragonPirateDeath>().OnIceDestroyableElement(component);
		}
	}

	private void InitTrajectory()
	{
		_deltaTime = 0f;
		_previousOffset = Vector3.zero;
		_localRight = parentSword.transform.right;
		_startPosition = parentSword.transform.position;
		if ((bool)_targetEnemy)
		{
			_endPosition = _targetEnemy.transform.position;
			_endPosition.y = _startPosition.y;
			_maxDistance = Vector3.Distance(_startPosition, _endPosition);
		}
		else
		{
			_endPosition = _startPosition + parentSword.transform.forward * 10f;
			_endPosition.y = _startPosition.y;
			_maxDistance = Vector3.Distance(_startPosition, _endPosition);
		}
		_time = _maxDistance / 20f;
		_time = Mathf.Max(0f, _time);
		_distanceCircular = Mathf.Tan(0.43633232f) * (_maxDistance / 2f);
	}

	private void UpdateTrajectory()
	{
		_deltaTime += Time.deltaTime;
		Vector3 b = ((!(_targetEnemy != null)) ? _endPosition : _targetEnemy.transform.position);
		_previousOffset = ((!_targetEnemy && !(_deltaTime < _time)) ? _previousOffset : (Mathf.Sin((float)Math.PI * _deltaTime / _time) * _localRight * _sign * _distanceCircular));
		Vector3 position = Vector3.Lerp(_startPosition, b, _deltaTime / _time) + _previousOffset;
		if (_deltaTime >= _time)
		{
			position = Time.deltaTime * 20f * parentSword.transform.forward + parentSword.transform.position;
		}
		position.y = _startPosition.y;
		parentSword.transform.position = position;
	}

	private void Update()
	{
		Apk03SettingsRuntime.TickPirateSwordDamage(this);
		if (!_isEnd)
		{
			UpdateTrajectory();
			_distance += Vector3.SqrMagnitude(parentSword.transform.position - _previousPosition);
			Vector3 normalized = (parentSword.transform.position - _previousPosition).normalized;
			parentSword.transform.forward = ((normalized.sqrMagnitude != 0f) ? normalized : parentSword.transform.forward);
			_previousPosition = parentSword.transform.position;
			if (_distance >= (float)Math.PI * 5f)
			{
				_isEnd = true;
				ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, base.transform.position, Quaternion.LookRotation(Vector3.up));
				ParticleManager.Instance.StopParticles(m_particleSystems);
				UnityEngine.Object.Destroy(parentSword);
			}
		}
	}
}
