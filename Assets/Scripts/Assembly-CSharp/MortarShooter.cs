using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

public class MortarShooter : BaseActionTriggered
{
	private enum STATE
	{
		NONE = 0,
		ROTATING = 1,
		IDLE = 2,
		THROWING = 3,
		RETROCESS = 4,
		WAITING = 5
	}

	private const float kDistanceFake = 30f;

	private const float kInvalidShootParameter = 0f;

	private const float kFactorAnticipateBall = 0.35f;

	public float kTimeMovementCannon = 1f;

	public bool Simulate = true;

	public int NumberGizmos = 20;

	public float BlastRadius = 3f;

	public bool StartInInitPosition;

	public GameObject EndPointBall;

	public GameObject StartPoint;

	public GameObject ObjectToMove;

	public GameObject EndPointRotation;

	public GameObject Cannon;

	public GameObject PivotToShoot;

	public ButtonAction ButtonActivateMortar;

	public bool DisableWithTime;

	public float TimeWaiting = 2f;

	public string NameObjectToShoot = "MortarBall";

	public float TimeMovementBall = 3f;

	public float Height = 5f;

	private bool _canShoot = true;

	private Quaternion _startRotation = Quaternion.identity;

	private Quaternion _endRotation = Quaternion.identity;

	private Quaternion _localRotation = Quaternion.identity;

	private STATE _state;

	private float _deltaTime;

	private MoonBoss.CheckBlocksCallback _callbackFromBoss;

	private Vector3 _startPointMovement = Vector3.zero;

	private Vector3 _endPointMovement = Vector3.zero;

	private GameObject Ball;

	private void Start()
	{
		_startRotation = Cannon.transform.rotation;
		_endRotation = EndPointRotation.transform.rotation;
		if (ButtonActivateMortar != null)
		{
			ButtonActivateMortar.CallbackAction = PreparingShoot;
		}
		Ball = Resources.Load(ResourcesFolderPathHelper.GetFullPath(NameObjectToShoot, ResourcesFolderPathHelper.PROJECTILES)) as GameObject;
		Ball.CreatePool(1);
		if (ObjectToMove != null)
		{
			_startPointMovement = StartPoint.transform.position;
			_endPointMovement = ObjectToMove.transform.position;
			if (!StartInInitPosition)
			{
				ObjectToMove.transform.position = _startPointMovement;
			}
		}
	}

	public void AddCallbackFromBoss(MoonBoss.CheckBlocksCallback callback)
	{
		_callbackFromBoss = callback;
	}

	private void Update()
	{
		UpdateStates();
	}

	public override bool ThrowEvent()
	{
		bool result = false;
		if (_state == STATE.ROTATING || _state == STATE.RETROCESS || _state == STATE.NONE)
		{
			ThrowProjectile(true);
		}
		if (_state == STATE.IDLE || _state == STATE.WAITING)
		{
			_state = STATE.THROWING;
			_deltaTime = 0f;
			result = true;
		}
		else if (_state == STATE.ROTATING)
		{
			Release();
			_deltaTime = 0f;
		}
		return result;
	}

	private void UpdateStates()
	{
		switch (_state)
		{
		case STATE.IDLE:
			break;
		case STATE.ROTATING:
			UpdateMovementToShoot();
			break;
		case STATE.THROWING:
			ThrowProjectile(false);
			break;
		case STATE.RETROCESS:
			UpdateRetrocess();
			break;
		case STATE.WAITING:
			Waiting();
			break;
		}
	}

	private void UpdateRetrocess()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= kTimeMovementCannon)
		{
			_deltaTime = 0f;
			_state = STATE.NONE;
			_canShoot = true;
			SetPosition(_startRotation);
		}
		else
		{
			LerpPosition(_localRotation, _startRotation, _endPointMovement, _startPointMovement);
		}
	}

	private void UpdateMovementToShoot()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= kTimeMovementCannon)
		{
			_deltaTime = 0f;
			_canShoot = true;
			CheckDisableTime();
			SetPosition(_endRotation);
		}
		else
		{
			LerpPosition(_localRotation, _endRotation, _startPointMovement, _endPointMovement);
		}
	}

	private void CheckDisableTime()
	{
		_state = ((!DisableWithTime) ? STATE.IDLE : STATE.WAITING);
	}

	private void LerpPosition(Quaternion startRotation, Quaternion endRotation, Vector3 startPointToMovement, Vector3 endPointToMovement)
	{
		float lerpLinear = HelperEaseCurves.GetLerpLinear(_deltaTime, kTimeMovementCannon);
		Cannon.transform.rotation = Quaternion.Slerp(startRotation, endRotation, lerpLinear);
		if ((bool)ObjectToMove)
		{
			ObjectToMove.transform.position = HelperEaseCurves.GetLerpEaseInOutElastic(startPointToMovement, endPointToMovement, _deltaTime, kTimeMovementCannon);
		}
	}

	private void SetInitPosition()
	{
		_localRotation = Cannon.transform.rotation;
	}

	private void PreparingShoot()
	{
		if (_state == STATE.NONE)
		{
			_state = STATE.ROTATING;
			if (ObjectToMove != null)
			{
				MasterAudio.PlaySoundAndForget("GPERaiseCannon");
			}
			if (_activateStateButtonCallback != null)
			{
				_activateStateButtonCallback();
			}
			ButtonActivateMortar.PressButton();
			SetInitPosition();
		}
	}

	private void Waiting()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= TimeWaiting)
		{
			Release();
			_deltaTime = 0f;
		}
	}

	private void SetPosition(Quaternion rotation)
	{
		Cannon.transform.rotation = rotation;
	}

	private void ThrowProjectile(bool isFake)
	{
		if (!_canShoot)
		{
			return;
		}
		MasterAudio.PlaySoundAndForget("GPElementWallCannon");
		_canShoot = true;
		GameObject gameObject = Ball.Spawn(PivotToShoot.transform.position);
		MortarBall component = gameObject.GetComponent<MortarBall>();
		MortarBallBoss component2 = gameObject.GetComponent<MortarBallBoss>();
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN_SHORT, PivotToShoot.transform.position, Quaternion.LookRotation(PivotToShoot.transform.up));
		if ((bool)component && (bool)EndPointBall)
		{
			component.gameObject.SetActive(true);
			Vector3 targetPoint = EndPointBall.transform.position;
			if (isFake)
			{
				targetPoint = PivotToShoot.transform.position + 30f * PivotToShoot.transform.forward;
			}
			component.Init(TimeMovementBall, (!isFake) ? Height : 0f, (!isFake) ? BlastRadius : 0f, targetPoint, PivotToShoot.transform.position);
		}
		if (_state == STATE.THROWING)
		{
			if ((bool)component2)
			{
				component2.Init(TimeMovementBall * 0.35f, _callbackFromBoss);
				component2.enabled = true;
			}
			Release();
		}
	}

	private void Release()
	{
		SetInitPosition();
		_state = STATE.RETROCESS;
		ButtonActivateMortar.ReleaseButton();
	}
}
