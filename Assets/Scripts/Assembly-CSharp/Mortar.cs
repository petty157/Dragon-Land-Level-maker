using System;
using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class Mortar : MonoBehaviour
{
	private enum PhaseMovement
	{
		None = 0,
		Throw = 1,
		InAir = 2
	}

	private const float kRotationStart = 0f;

	private const float kRotationEnd = 45f;

	private const float kLerpElasticity = 2.8f;

	private const float kTimeBeforeThrow = 2f;

	private const float kTimeActivateInputs = 2f;

	private const float kRotateXAxis = -30f;

	private const float kTimeMaxRotateReturn = 3f;

	private const float kRelativeError = 0.5f;

	public float velocityDragon = 5f;

	public float MaxHeight = 20f;

	public bool DrawTrajectory;

	public bool ShowTimeTrajectory;

	public GameObject dummyEndPoint;

	[Tooltip("This variable is not used at the moment, but in 2d level with depth, it will be necessary")]
	public bool MortarForCave;

	public bool CinematicMode;

	private float _startRotationAngleX = 22f;

	private float _distance;

	private float _time;

	private ProxyPlayer DCC;

	private bool activateCannon;

	private Quaternion _startRotation;

	private PhaseMovement _rotate;

	private float _deltaRotate;

	private float _angleRotation;

	private bool _finishRotate;

	private Quaternion _endRotation;

	private Quaternion _endRotationBase;

	private Transform _objectToRotate;

	private Vector3 _defaultScale;

	private bool _canThrow = true;

	private bool _canRotateCamera = true;

	private float _deltaTimeEditor;

	private Vector3 _startPosition = Vector3.zero;

	private Vector3 _startRotationDragon = Vector3.zero;

	private void Start()
	{
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.CANNON);
		_objectToRotate = base.transform.Find("ObjectToRotate");
		_distance = Vector3.Distance(base.transform.position, dummyEndPoint.transform.position);
		_time = _distance / velocityDragon;
		_objectToRotate.LookAt(dummyEndPoint.transform.position);
		Vector3 eulerAngles = _objectToRotate.transform.rotation.eulerAngles;
		eulerAngles.x = (eulerAngles.z = 0f);
		_startRotationDragon = eulerAngles;
		_objectToRotate.transform.rotation = Quaternion.Euler(eulerAngles);
	}

	private void RotationAroundMortar()
	{
		Vector3 eulerAngles = _objectToRotate.rotation.eulerAngles;
		eulerAngles.x = Mathf.Lerp(0f, 45f, _deltaRotate / 2f);
		_objectToRotate.rotation = Quaternion.Euler(eulerAngles);
		if (!_finishRotate)
		{
			RotateCamera();
		}
	}

	private void Update()
	{
		if (_rotate == PhaseMovement.Throw)
		{
			_deltaRotate += Time.deltaTime;
			if (_deltaRotate > 2.1f)
			{
				_deltaRotate = 0f;
				applyCanon();
			}
			else
			{
				RotationAroundMortar();
			}
		}
	}

	private bool BlockRotationCamera()
	{
		return IGameController.IGCInstance.Is2DLevel || MortarForCave;
	}

	private void RotateCamera()
	{
		Vector3 vector = Quaternion.AngleAxis(-30f, -base.transform.right) * base.transform.up;
		Vector3 forward = Camera.main.transform.forward;
		float num = Vector2.Angle(new Vector2(vector.x, vector.z), new Vector2(forward.x, forward.z));
		if (BlockRotationCamera())
		{
			_finishRotate = true;
		}
		else if (_canRotateCamera)
		{
			if (num > 0.5f)
			{
				Camera.main.transform.RotateAround(DCC.GetDragon().transform.position, Vector3.up, _angleRotation * Time.deltaTime / 2f);
			}
			else
			{
				_canRotateCamera = false;
				Camera.main.transform.RotateAround(DCC.GetDragon().transform.position, Vector3.up, num * Time.deltaTime / 2f);
			}
		}
		if (!BlockRotationCamera())
		{
			if (_deltaRotate > 2f)
			{
				_finishRotate = true;
				_canRotateCamera = true;
			}
			else
			{
				Vector3 eulerAngles = Camera.main.transform.eulerAngles;
				eulerAngles.x = Mathf.Lerp(_startRotationAngleX, -30f, _deltaRotate / 2f);
				Camera.main.transform.rotation = Quaternion.Euler(eulerAngles);
			}
		}
	}

	private void FixedUpdate()
	{
		if (_rotate != PhaseMovement.InAir)
		{
			return;
		}
		_deltaRotate += Time.deltaTime;
		if (DCC != null && !DCC.GetDragon().IsGrounded && !BlockRotationCamera())
		{
			Vector3 eulerAngles = Camera.main.transform.eulerAngles;
			eulerAngles.x = Mathf.Lerp(_startRotationAngleX, -30f, 1f - _deltaRotate / 3f);
			Camera.main.transform.rotation = Quaternion.Euler(eulerAngles);
		}
		Vector3 position = Vector3.Lerp(_startPosition, dummyEndPoint.transform.position, _deltaRotate / _time);
		position += Mathf.Sin((float)Math.PI * _deltaRotate / _time) * Vector3.up * MaxHeight;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position = position;
		if (_deltaRotate > 3f)
		{
			_objectToRotate.rotation = _startRotation;
		}
		else if (_deltaRotate > 1f)
		{
			Vector3 eulerAngles2 = _objectToRotate.rotation.eulerAngles;
			eulerAngles2.x = Mathf.Lerp(0f, 45f, 1f - _deltaRotate / 2f);
			_objectToRotate.rotation = Quaternion.Euler(eulerAngles2);
		}
		if (_deltaRotate >= _time)
		{
			DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
			dragon.DragonMovementController.SetFreeze(false);
			dragon.ChangeAnimationGrounded(true);
			_deltaRotate = 0f;
			_rotate = PhaseMovement.None;
			SharedDataDragon.Instance.CanOpenPopUpPause = true;
			Camera.main.GetComponent<CameraOrientativeTrigger>().CanApplyKinematic = true;
			CameraHelper.UpdateTriggersCamera(true);
			dragon.GetInputController().IgnoreInput = false;
			dragon.GetInputController().IgnoreJump = false;
			dragon.GetInputController().GetJoystickController().EnableGlideButton();
			dragon.GetInputController().GetJoystickController().EnableJumpButton();
			dragon.PowerUpDragonController.DisableForceMaxVelocityParticle();
			UIController.Instance.HideBlockScreen();
			if (UserState.Instance.CurrentDragonID == 1 && dragon.PowerUpDragonController.HasPowerUpAttack())
			{
				dragon.GetInputController().GetJoystickController().EnableAttackButton();
			}
			dragon.GetGamePlayController().DisableForce();
			activateCannon = false;
			DCC = null;
			_deltaRotate = 0f;
		}
	}

	private void LateUpdate()
	{
		if (DCC != null)
		{
			DragonCharacterController dragon = DCC.GetDragon();
			if (activateCannon && IGameController.IGCInstance.Is2DLevel && !dragon.IsGrounded)
			{
				dragon.transform.rotation = Quaternion.Euler(_startRotationDragon);
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && _canThrow)
		{
			UIController.Instance.ShowBlockScreen(false);
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			DCC = IGameController.IGCInstance.GetProxyPlayer(component);
			if (CinematicMode)
			{
				GameController.instance.GuiMain.EnableKinematic();
			}
			_startRotationAngleX = Camera.main.transform.eulerAngles.x;
			StartCoroutine(CalculateParametersToRotateCamera());
			_deltaRotate = 0f;
			_startRotation = _objectToRotate.rotation;
			PrepareCamera();
			_finishRotate = false;
			_canThrow = false;
			PrepareDragon(component);
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, base.transform.position + Vector3.up * 2.25f);
		}
	}

	private void PrepareDragon(DragonCharacterController dragon)
	{
		dragon.GetInputController().IgnoreInput = true;
		dragon.GetComponent<DragonCollisionController>().IsInmune = true;
		Vector3 eulerAngles = _objectToRotate.transform.rotation.eulerAngles;
		eulerAngles.x = (eulerAngles.z = 0f);
		dragon.transform.rotation = Quaternion.Euler(eulerAngles);
		_defaultScale = dragon.transform.localScale;
		dragon.transform.localScale = Vector3.zero;
		dragon.GetInputController().GetJoystickController().DisableGlideButton();
		dragon.GetInputController().GetJoystickController().DisableJumpButton();
		if (UserState.Instance.CurrentDragonID == 1 && dragon.PowerUpDragonController.HasPowerUpAttack())
		{
			dragon.GetInputController().GetJoystickController().DisableAttackButton();
		}
	}

	private void PrepareCamera()
	{
		Camera.main.GetComponent<CameraOrientativeTrigger>().CanApplyKinematic = false;
		if ((bool)Camera.main.GetComponent<CameraThirdPerson>() && Camera.main.GetComponent<CameraThirdPerson>().enabled)
		{
			Camera.main.GetComponent<CameraThirdPerson>().setKinematic(true);
		}
		CameraHelper.UpdateTriggersCamera(false);
	}

	private void ThrowParticle()
	{
		GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.EXPLOSION_CANNON, base.transform.position);
		gameObject.transform.parent = _objectToRotate.transform;
		gameObject.transform.localPosition = _objectToRotate.transform.forward;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.transform.forward = _objectToRotate.transform.forward;
		gameObject.transform.localScale *= 2f;
	}

	private IEnumerator throwDragon()
	{
		float elasticity = Camera.main.GetComponent<CameraOrientativeTrigger>().GetElasticity();
		Camera.main.GetComponent<CameraOrientativeTrigger>().SetElasticity(0f);
		ThrowParticle();
		DragonCharacterController dragon = DCC.GetDragon();
		if (CinematicMode)
		{
			GameController.instance.GuiMain.DisableKinematic();
		}
		dragon.transform.position = _objectToRotate.position;
		dragon.GetComponent<DragonCollisionController>().IsInmune = false;
		if ((bool)Camera.main.GetComponent<CameraThirdPerson>() && Camera.main.GetComponent<CameraThirdPerson>().enabled)
		{
			Camera.main.GetComponent<CameraThirdPerson>().setKinematic(false);
		}
		MasterAudio.PlaySoundAndForget("GPElementMortar");
		yield return new WaitForSeconds(0.2f);
		dragon.transform.localScale = _defaultScale;
		Camera.main.GetComponent<CameraOrientativeTrigger>().SetElasticity(elasticity);
		MasterAudio.PlaySoundAndForget("GPElementMortarDragon");
		_rotate = PhaseMovement.InAir;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().PowerUpDragonController.ForceMaxVelocityParticle();
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonMovementController.SetFreeze(true);
		_startPosition = base.transform.position;
		activateCannon = true;
		yield return new WaitForSeconds(2f);
		_canThrow = true;
	}

	private IEnumerator CalculateParametersToRotateCamera()
	{
		yield return new WaitForSeconds(0.5f);
		_rotate = PhaseMovement.Throw;
		Vector3 forwardCannon = Quaternion.AngleAxis(-30f, -base.transform.right) * base.transform.up;
		Vector3 forwardCamera = Camera.main.transform.forward;
		float angle = Vector2.Angle(new Vector2(forwardCannon.x, forwardCannon.z), new Vector2(forwardCamera.x, forwardCamera.z));
		int signCross = ((Vector3.Cross(forwardCannon, forwardCamera).y < 0f) ? 1 : (-1));
		_angleRotation = angle * (float)signCross;
	}

	private void applyCanon()
	{
		StartCoroutine(throwDragon());
	}

	private void OnDrawGizmos()
	{
		if (DrawTrajectory && (bool)dummyEndPoint)
		{
			_distance = Vector3.Distance(base.transform.position, dummyEndPoint.transform.position);
			_time = _distance / velocityDragon;
			if (ShowTimeTrajectory)
			{
				Debug.Log(_time);
			}
			_deltaTimeEditor = 0f;
			Vector3 position = base.transform.position;
			Vector3 vector = base.transform.position;
			while (_deltaTimeEditor < _time)
			{
				_deltaTimeEditor += Time.fixedDeltaTime;
				position = vector;
				vector = Vector3.Lerp(base.transform.position, dummyEndPoint.transform.position, _deltaTimeEditor / _time);
				vector += Mathf.Sin((float)Math.PI * _deltaTimeEditor / _time) * Vector3.up * MaxHeight;
				Gizmos.DrawLine(vector, position);
			}
		}
	}
}
