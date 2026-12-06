using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class SmashingLog : DamageObject
{
	public enum SmashingLogState
	{
		StateUp = 0,
		StateShaking = 1,
		StateMovingDown = 2,
		StateDown = 3,
		StateMovingUp = 4
	}

	public SmashingLogState StartingState;

	public GameObject LogMesh;

	public float Height = 5f;

	public float Delay;

	public float TimeUp = 2f;

	public float ShakeTime = 1f;

	public float TimeTransitionDown = 0.5f;

	public float TimeDown = 2f;

	public float TimeTransitionUp = 2f;

	public bool ShadowScale;

	public bool AccelerateMovementDown;

	public bool SpawnParticles = true;

	public PlayerTriggerZone ActivationZoneTrigger;

	private GameObject _shadow;

	private Vector3 _shadowInitialScale;

	private Collider _myCollider;

	private Vector3 DownPos;

	private Vector3 UpPos;

	private bool _shaking;

	private bool _networkStarted;

	private bool _started;

	private SmashingLogState _state;

	private float _timeCounter;

	private List<DragonCharacterController> _dragonsInside = new List<DragonCharacterController>();

	public override void Start()
	{
		base.Start();
		_myCollider = GetComponent<Collider>();
		DownPos = base.transform.position;
		UpPos = base.transform.position + Vector3.up * Height;
		InitStartPos();
	}

	private void OnEnable()
	{
		InitStartPos();
		if (!ActivationZoneTrigger && !NetworkGameController.instance)
		{
			StartCoroutine(WaitAndStart());
		}
	}

	private void OnDisable()
	{
		StopAllCoroutines();
	}

	private void InitStartPos()
	{
		ChangeState(StartingState);
		if (_state == SmashingLogState.StateUp || _state == SmashingLogState.StateShaking || _state == SmashingLogState.StateMovingDown)
		{
			GetComponent<Rigidbody>().MovePosition(UpPos);
		}
		else
		{
			GetComponent<Rigidbody>().MovePosition(DownPos);
		}
		_timeCounter = 0f;
	}

	private void Update()
	{
		CheckTriggerOrCollision();
		if (!_started && ActivationZoneTrigger != null && ActivationZoneTrigger.IsPlayerInside)
		{
			StartCoroutine(WaitAndStart());
		}
		if (!_started && (bool)NetworkGameController.instance && !_networkStarted && NetworkGameController.instance.LevelStarted)
		{
			StartCoroutine(WaitAndStart());
		}
		if (!_started || !ShadowScale)
		{
			return;
		}
		if (!_shadow)
		{
			_shadow = GetComponent<Shadow>().MyShadow;
			if ((bool)_shadow)
			{
				_shadowInitialScale = _shadow.transform.localScale;
			}
		}
		if ((bool)_shadow)
		{
			float num = Mathf.InverseLerp(UpPos.y, DownPos.y, GetComponent<Rigidbody>().position.y);
			_shadow.transform.localScale = _shadowInitialScale * (0.5f + num / 2f);
		}
	}

	private void FixedUpdate()
	{
		if (!_started)
		{
			return;
		}
		_timeCounter += Time.deltaTime;
		if (_state == SmashingLogState.StateUp && _timeCounter >= TimeUp)
		{
			ChangeState(SmashingLogState.StateShaking);
		}
		else if (_state == SmashingLogState.StateShaking)
		{
			if (!_shaking)
			{
				iTween.ShakePosition(LogMesh, iTween.Hash("amount", Vector3.one * 0.1f, "time", (double)ShakeTime - 0.05));
				_shaking = true;
			}
			if (_timeCounter > ShakeTime)
			{
				ChangeState(SmashingLogState.StateMovingDown);
				_shaking = false;
			}
		}
		else if (_state == SmashingLogState.StateMovingDown)
		{
			if (AccelerateMovementDown)
			{
				float t = Mathf.Pow(_timeCounter / TimeTransitionDown, 3f);
				GetComponent<Rigidbody>().MovePosition(Vector3.Lerp(UpPos, DownPos, t));
			}
			else
			{
				GetComponent<Rigidbody>().MovePosition(Vector3.Lerp(UpPos, DownPos, _timeCounter / TimeTransitionDown));
			}
			if (_timeCounter >= TimeTransitionDown)
			{
				MasterAudio.PlaySound3DAtVector3AndForget("GPElementWoodPillar", base.transform.position);
				if (SpawnParticles)
				{
					Object.Destroy(Object.Instantiate(Resources.Load("Particle log smash"), base.transform.position + Vector3.up * 0.1f, base.transform.rotation), 2f);
				}
				ChangeState(SmashingLogState.StateDown);
			}
		}
		else if (_state == SmashingLogState.StateDown && _timeCounter >= TimeDown)
		{
			ChangeState(SmashingLogState.StateMovingUp);
		}
		else if (_state == SmashingLogState.StateMovingUp)
		{
			GetComponent<Rigidbody>().MovePosition(Vector3.Lerp(DownPos, UpPos, _timeCounter / TimeTransitionUp));
			if (_timeCounter >= TimeTransitionUp)
			{
				ChangeState(SmashingLogState.StateUp);
			}
		}
	}

	private void ChangeState(SmashingLogState state)
	{
		if (_state != SmashingLogState.StateShaking && LogMesh != null)
		{
			LogMesh.transform.localPosition = Vector3.zero;
		}
		if (ActivationZoneTrigger != null && !ActivationZoneTrigger.IsPlayerInside && state == StartingState)
		{
			_state = state;
			_timeCounter = 0f;
			_started = false;
		}
		else
		{
			_state = state;
			_timeCounter = 0f;
		}
	}

	private IEnumerator WaitAndStart()
	{
		yield return new WaitForSeconds(Delay);
		_started = true;
	}

	private void CheckTriggerOrCollision()
	{
		if (_started)
		{
			if (_state == SmashingLogState.StateMovingDown)
			{
				_myCollider.isTrigger = true;
			}
			else if (_dragonsInside.Count == 0)
			{
				_myCollider.isTrigger = false;
			}
		}
	}

	private void CheckHitPlayer(DragonCharacterController dcc)
	{
		if (_state == SmashingLogState.StateMovingDown || _state == SmashingLogState.StateDown)
		{
			dcc.DragonCollisionController.HitByTrap(base.transform.position, AttackPower, "SmashingLog");
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			_dragonsInside.Add(component);
			CheckHitPlayer(component);
		}
		else if (other.CompareTag("Enemy") && (bool)other.GetComponent<IEnemy>())
		{
			other.GetComponent<IEnemy>().InstantDeath();
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			if (_dragonsInside.Contains(component))
			{
				_dragonsInside.Remove(component);
			}
		}
	}

	public override void OnTriggerStay(Collider other)
	{
	}

	public override bool IsSafe()
	{
		return _state == SmashingLogState.StateMovingUp || _state == SmashingLogState.StateUp;
	}
}
