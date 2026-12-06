using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class Cannon : MonoBehaviour
{
	private enum PhaseMovement
	{
		None = 0,
		Throw = 1,
		Retrocess = 2,
		InAir = 3
	}

	private const float kLerpElasticity = 2.8f;

	private const float kRotateXAxis = -22f;

	private const float kTimeMaxRotateReturn = 3f;

	private const float kRelativeError = 0.5f;

	public float force = 9f;

	public float TimeActivateInputs;

	public float TimeLookAtAfterShoot = 1f;

	public float TimeBeforeThrow;

	public GameObject ObjectToRotate;

	public bool DrawTrajectory;

	public float ElasticityCurve = 0.01f;

	public float velocity = 7f;

	public float gravity = -16f;

	public bool CinematicMode;

	[HideInInspector]
	public float multiplyElasticity = 0.01f;

	public GameObject EndRotation;

	private float _startRotationAngleX = 22f;

	public bool notMoveTrajectory = true;

	private ProxyPlayer DCC;

	private bool activateCannon;

	private Quaternion _startRotation;

	private PhaseMovement _rotate;

	private float _deltaRotate;

	private float _angleRotation;

	private bool _finishRotate;

	private Quaternion _startRotationC;

	private Quaternion _endRotation;

	private Quaternion _startRotationBase;

	private Transform baseMesh;

	private Transform _endRotationBase;

	private Transform _objectToRotate;

	private Transform _dummyCamera;

	private Vector3 _forward;

	private Vector3 _defaultScale;

	private bool _canThrow = true;

	private bool _canRotateCamera = true;

	private void Start()
	{
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.CANNON);
		_dummyCamera = base.transform.Find("DummyLookAt");
		_forward = EndRotation.transform.up;
		_endRotationBase = EndRotation.transform;
		baseMesh = base.transform.Find("RotateBase");
		_startRotationBase = baseMesh.rotation;
		_objectToRotate = base.transform.Find("ObjectToRotate");
		_startRotationC = _objectToRotate.rotation;
		_endRotation = EndRotation.transform.rotation;
	}

	private void Update()
	{
		if (_rotate == PhaseMovement.Throw)
		{
			_deltaRotate += Time.deltaTime;
			if (_deltaRotate > TimeBeforeThrow + 0.1f)
			{
				_deltaRotate = 0f;
				applyCanon();
				return;
			}
			_objectToRotate.rotation = Quaternion.Lerp(_startRotationC, _endRotation, _deltaRotate / TimeBeforeThrow);
			baseMesh.rotation = Quaternion.Lerp(_startRotationBase, _endRotationBase.rotation, _deltaRotate / TimeBeforeThrow);
			Vector3 eulerAngles = baseMesh.rotation.eulerAngles;
			eulerAngles.x = 0f;
			eulerAngles.z = 0f;
			baseMesh.rotation = Quaternion.Euler(eulerAngles);
			if (!_finishRotate)
			{
				RotateCamera();
			}
		}
		else if (_rotate == PhaseMovement.Retrocess)
		{
			_deltaRotate += Time.deltaTime;
			if (_deltaRotate > TimeLookAtAfterShoot)
			{
				_rotate = PhaseMovement.InAir;
				_deltaRotate = 0f;
			}
			if (_deltaRotate > TimeBeforeThrow + 0.1f)
			{
				_objectToRotate.rotation = _startRotation;
				return;
			}
			_objectToRotate.rotation = Quaternion.Lerp(_startRotationC, _endRotation, 1f - _deltaRotate / TimeBeforeThrow);
			baseMesh.rotation = Quaternion.Lerp(_startRotationBase, _endRotationBase.rotation, 1f - _deltaRotate / TimeBeforeThrow);
			Vector3 eulerAngles2 = baseMesh.rotation.eulerAngles;
			eulerAngles2.x = 0f;
			eulerAngles2.z = 0f;
			baseMesh.rotation = Quaternion.Euler(eulerAngles2);
		}
	}

	private void RotateCamera()
	{
		Vector3 up = EndRotation.transform.up;
		Vector3 forward = Camera.main.transform.forward;
		float num = Vector2.Angle(new Vector2(up.x, up.z), new Vector2(forward.x, forward.z));
		if (IGameController.IGCInstance.Is2DLevel)
		{
			_finishRotate = true;
		}
		else if (_canRotateCamera)
		{
			if (num > 0.5f)
			{
				Camera.main.transform.RotateAround(DCC.GetDragon().transform.position, Vector3.up, _angleRotation * Time.deltaTime / TimeBeforeThrow);
			}
			else
			{
				_canRotateCamera = false;
				Camera.main.transform.RotateAround(DCC.GetDragon().transform.position, Vector3.up, num * Time.deltaTime / TimeBeforeThrow);
			}
		}
		if (_deltaRotate > TimeBeforeThrow)
		{
			_finishRotate = true;
			_canRotateCamera = true;
		}
		else
		{
			Vector3 eulerAngles = Camera.main.transform.eulerAngles;
			eulerAngles.x = Mathf.Lerp(_startRotationAngleX, -22f, _deltaRotate / TimeBeforeThrow);
			Camera.main.transform.rotation = Quaternion.Euler(eulerAngles);
		}
	}

	private void FixedUpdate()
	{
		if (_rotate != PhaseMovement.InAir)
		{
			return;
		}
		_deltaRotate += Time.deltaTime;
		if (DCC != null && !DCC.GetDragon().IsGrounded)
		{
			if (_dummyCamera == null)
			{
				Vector3 eulerAngles = Camera.main.transform.eulerAngles;
				eulerAngles.x = Mathf.Lerp(_startRotationAngleX, -22f, 1f - _deltaRotate / 3f);
				Camera.main.transform.rotation = Quaternion.Euler(eulerAngles);
			}
			else
			{
				Quaternion rotation = Camera.main.transform.rotation;
				Camera.main.transform.LookAt(_dummyCamera);
				Camera.main.transform.rotation = Quaternion.Lerp(rotation, Camera.main.transform.rotation, Time.deltaTime * 2.8f);
			}
		}
		if (_deltaRotate >= 3f)
		{
			_deltaRotate = 0f;
			_rotate = PhaseMovement.None;
			if (!activateCannon)
			{
				_deltaRotate = 0f;
				DCC = null;
			}
		}
	}

	private void LateUpdate()
	{
		if (DCC == null)
		{
			return;
		}
		DragonCharacterController dragon = DCC.GetDragon();
		if (activateCannon && IGameController.IGCInstance.Is2DLevel && !dragon.IsGrounded)
		{
			dragon.transform.forward = base.transform.forward;
		}
		if (dragon.IsGrounded && activateCannon)
		{
			Camera.main.GetComponent<CameraOrientativeTrigger>().CanApplyKinematic = true;
			CameraHelper.UpdateTriggersCamera(true);
			dragon.GetInputController().IgnoreInput = false;
			dragon.GetInputController().IgnoreJump = false;
			dragon.GetInputController().GetJoystickController().EnableGlideButton();
			dragon.GetInputController().GetJoystickController().EnableJumpButton();
			dragon.ChangeAnimationGrounded(true);
			if (UserState.Instance.CurrentDragonID == 1 && dragon.PowerUpDragonController.HasPowerUpAttack())
			{
				dragon.GetInputController().GetJoystickController().EnableAttackButton();
			}
			UIController.Instance.HideBlockScreen();
			dragon.GetGamePlayController().DisableForce();
			activateCannon = false;
			if (_rotate == PhaseMovement.None)
			{
				DCC = null;
				_deltaRotate = 0f;
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && _canThrow)
		{
			UIController.Instance.ShowBlockScreen(false);
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			DCC = IGameController.IGCInstance.GetProxyPlayer(component);
			if (CinematicMode)
			{
				GameController.instance.GuiMain.EnableKinematic();
			}
			_startRotationAngleX = Camera.main.transform.eulerAngles.x;
			component.GetComponent<DragonCollisionController>().IsInmune = true;
			StartCoroutine(rotateCannon());
			component.GetInputController().IgnoreInput = true;
			Vector3 eulerAngles = base.transform.rotation.eulerAngles;
			eulerAngles.x = 0f;
			_deltaRotate = 0f;
			_startRotation = _objectToRotate.rotation;
			Camera.main.GetComponent<CameraOrientativeTrigger>().CanApplyKinematic = false;
			if ((bool)Camera.main.GetComponent<CameraThirdPerson>() && Camera.main.GetComponent<CameraThirdPerson>().enabled)
			{
				Camera.main.GetComponent<CameraThirdPerson>().setKinematic(true);
			}
			CameraHelper.UpdateTriggersCamera(false);
			_finishRotate = false;
			_canThrow = false;
			component.transform.rotation = Quaternion.Euler(eulerAngles);
			_defaultScale = component.transform.localScale;
			component.transform.localScale = Vector3.zero;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, base.transform.position + Vector3.up * 2.25f);
			component.GetInputController().GetJoystickController().DisableGlideButton();
			component.GetInputController().GetJoystickController().DisableJumpButton();
			if (UserState.Instance.CurrentDragonID == 1 && component.PowerUpDragonController.HasPowerUpAttack())
			{
				component.GetInputController().GetJoystickController().DisableAttackButton();
			}
		}
	}

	private void ThrowParticle()
	{
		GameObject gameObject = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, base.transform.position + Vector3.up * 2.25f);
		gameObject.transform.parent = ObjectToRotate.transform.Find("pivotMortar");
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.transform.forward = ObjectToRotate.transform.up;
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
		Vector3 up = _objectToRotate.up;
		dragon.GetGamePlayController().ThrowCannon(up, force, ElasticityCurve, multiplyElasticity, velocity, gravity);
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
		yield return new WaitForSeconds(TimeActivateInputs);
		_rotate = PhaseMovement.Retrocess;
		activateCannon = true;
		_canThrow = true;
	}

	private IEnumerator rotateCannon()
	{
		yield return new WaitForSeconds(0.5f);
		_rotate = PhaseMovement.Throw;
		Vector3 forwardCannon = EndRotation.transform.up;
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
		if (!DrawTrajectory)
		{
			return;
		}
		if (notMoveTrajectory)
		{
			_forward = EndRotation.transform.up;
		}
		Vector3 vector = base.transform.position;
		Vector3 vector2 = base.transform.position;
		Vector3 vector3 = force * _forward;
		int num = 0;
		Vector3 b = vector3 * multiplyElasticity;
		bool flag = force >= 0f && force <= 1000000f;
		bool flag2 = ElasticityCurve >= 0f && ElasticityCurve <= 10000f;
		bool flag3 = velocity >= 0f && velocity <= 100000f;
		bool flag4 = gravity >= -10f && gravity <= -0.5f;
		if (!flag || !flag2 || !flag4 || !flag3)
		{
			return;
		}
		while (vector.y > base.transform.position.y - 0.01f)
		{
			vector3 = Vector3.Lerp(vector3, b, ElasticityCurve);
			vector3.y += gravity * Time.fixedDeltaTime;
			Vector3 vector4 = vector + vector3 * velocity * Time.fixedDeltaTime;
			if (num % 5 == 0 || vector4.y <= base.transform.position.y - 0.01f)
			{
				Gizmos.DrawLine(vector2, vector4);
				vector2 = vector4;
			}
			vector = vector4;
			num++;
		}
	}
}
