using UnityEngine;

public class FireRing : DamageObject
{
	public enum PhaseRing
	{
		DELAY = 0,
		IDLE = 1,
		SHAKING = 2,
		THROWING = 3
	}

	private const float kTimeShaking = 1f;

	public float TimeIdle = 2f;

	public float Delay = 2f;

	public float FactoryRing = 4f;

	public float TimeShockWave = 3f;

	public float DamageZone = 1f;

	private Renderer _renderObject;

	private SphereCollider _sphere;

	private GameObject _dummyScale;

	private float _startRadius = 1.66f;

	private float _endRadius = 1.66f;

	private PhaseRing _phase;

	private float _deltaTime;

	private Vector3 _localScaleStart = Vector3.one;

	private Vector3 _localScaleEnd = Vector3.one;

	private GameObject _particleRing;

	public PhaseRing Phase
	{
		get
		{
			return _phase;
		}
	}

	public override void Start()
	{
		base.Start();
		_dummyScale = base.transform.Find("DummyFireRing").gameObject;
		_dummyScale.GetComponent<FireRingTrigger>().Damage = AttackPower;
		_renderObject = _dummyScale.transform.Find("PFX_FireRing_A_01").GetComponent<Renderer>();
		TimeIdle -= 1f;
		_sphere = GetComponentInChildren<SphereCollider>();
		_startRadius = _sphere.radius;
		_endRadius = _startRadius * FactoryRing;
		_localScaleStart = _dummyScale.transform.localScale;
		_localScaleEnd = _localScaleStart * FactoryRing;
		_localScaleEnd.y = _localScaleStart.y;
		_renderObject.GetComponent<ParticleSystem>().Stop();
		_particleRing = base.transform.Find("PFX_FireRing_A_02").gameObject;
		_particleRing.GetComponent<ParticleSystem>().Stop();
	}

	private void CheckStateIdle()
	{
		if (_deltaTime > TimeIdle)
		{
			_deltaTime = 0f;
			_phase = PhaseRing.SHAKING;
			base.transform.GetComponent<Animator>().SetTrigger("Fire");
			WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
			waitForSecondsUpdate.MaxTime = 0.5f;
			waitForSecondsUpdate.Callback = delegate
			{
				_particleRing.GetComponent<ParticleSystem>().Play();
			};
		}
	}

	private void CheckStateShaking()
	{
		if (_deltaTime > 1f)
		{
			_deltaTime = 0f;
			_phase = PhaseRing.THROWING;
			_renderObject.GetComponent<ParticleSystem>().Play();
			_sphere.enabled = true;
			_sphere.radius = _startRadius;
			_sphere.transform.localScale = _localScaleStart;
			_particleRing.GetComponent<ParticleSystem>().Stop();
		}
	}

	private void CheckStateThrowing()
	{
		if (_deltaTime < TimeShockWave)
		{
			_sphere.radius = Mathf.Lerp(_startRadius, _endRadius, _deltaTime / TimeShockWave);
			_dummyScale.transform.localScale = Vector3.Lerp(_localScaleStart, _localScaleEnd, _deltaTime / TimeShockWave);
			return;
		}
		_renderObject.GetComponent<ParticleSystem>().Stop();
		_dummyScale.transform.localScale = _localScaleStart;
		_sphere.radius = _startRadius;
		_deltaTime = 0f;
		_phase = PhaseRing.IDLE;
	}

	private void CheckStateRing()
	{
		switch (_phase)
		{
		case PhaseRing.IDLE:
			CheckStateIdle();
			break;
		case PhaseRing.SHAKING:
			CheckStateShaking();
			break;
		case PhaseRing.THROWING:
			CheckStateThrowing();
			break;
		}
	}

	private void Update()
	{
		_deltaTime += Time.deltaTime;
		if (_phase == PhaseRing.DELAY)
		{
			if (_deltaTime < Delay)
			{
				return;
			}
			_phase = PhaseRing.IDLE;
			_deltaTime = 0f;
		}
		CheckStateRing();
	}
}
