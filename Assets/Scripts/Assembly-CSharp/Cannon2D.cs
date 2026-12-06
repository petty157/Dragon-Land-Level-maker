using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class Cannon2D : MonoBehaviour
{
	private enum PhaseMovement
	{
		None = 0,
		Throw = 1,
		Retrocess = 2
	}

	private const float kRelativeError = 0.5f;

	public float force = 9f;

	public float TimeActivateInputs;

	public float TimeBeforeThrow;

	public GameObject ObjectToRotate;

	public bool DrawTrajectory;

	public float ElasticityCurve = 0.01f;

	public float velocity = 7f;

	public float gravity = -16f;

	[HideInInspector]
	public float multiplyElasticity = 0.01f;

	public GameObject EndRotation;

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

	private Vector3 _forward;

	private Vector3 _defaultScale;

	private bool _canThrow = true;

	private void Start()
	{
		_forward = EndRotation.transform.up;
		_endRotationBase = EndRotation.transform;
		baseMesh = base.transform.Find("RotateBase");
		_startRotationBase = baseMesh.rotation;
		_startRotationC = base.transform.Find("ObjectToRotate").rotation;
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
				_rotate = PhaseMovement.None;
				applyCanon();
				return;
			}
			Transform transform = base.transform.Find("ObjectToRotate");
			transform.rotation = Quaternion.Lerp(_startRotationC, _endRotation, _deltaRotate / TimeBeforeThrow);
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
			if (_deltaRotate > TimeBeforeThrow + 0.1f)
			{
				_deltaRotate = 0f;
				_rotate = PhaseMovement.None;
				Transform transform2 = base.transform.Find("ObjectToRotate");
				transform2.rotation = _startRotation;
			}
			else
			{
				Transform transform3 = base.transform.Find("ObjectToRotate");
				transform3.rotation = Quaternion.Lerp(_startRotationC, _endRotation, 1f - _deltaRotate / TimeBeforeThrow);
				baseMesh.rotation = Quaternion.Lerp(_startRotationBase, _endRotationBase.rotation, 1f - _deltaRotate / TimeBeforeThrow);
				Vector3 eulerAngles2 = baseMesh.rotation.eulerAngles;
				eulerAngles2.x = 0f;
				eulerAngles2.z = 0f;
				baseMesh.rotation = Quaternion.Euler(eulerAngles2);
			}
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
			return;
		}
		if (num > 0.5f)
		{
			Camera.main.transform.RotateAround(DCC.GetDragon().transform.position, Vector3.up, _angleRotation * Time.deltaTime / TimeBeforeThrow);
			return;
		}
		Camera.main.transform.RotateAround(DCC.GetDragon().transform.position, Vector3.up, num * Time.deltaTime / TimeBeforeThrow);
		_finishRotate = true;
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
			dragon.DragonMovementController.Apply2DMovementInDepth = true;
			dragon.GetInputController().IgnoreInput = false;
			dragon.GetInputController().IgnoreJump = false;
			dragon.GetInputController().GetJoystickController().EnableGlideButton();
			dragon.GetInputController().GetJoystickController().EnableJumpButton();
			if (UserState.Instance.CurrentDragonID == 1 && dragon.PowerUpDragonController.HasPowerUpAttack())
			{
				dragon.GetInputController().GetJoystickController().EnableAttackButton();
			}
			UIController.Instance.HideBlockScreen();
			dragon.GetGamePlayController().DisableForce();
			if (GameController.instance.Is2DLevel && !(dragon.transform.forward == Vector3.right) && !(dragon.transform.forward == Vector3.left))
			{
				dragon.transform.forward = Vector3.right;
			}
			DCC = null;
			activateCannon = false;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && _canThrow)
		{
			UIController.Instance.ShowBlockScreen(false);
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			DCC = IGameController.IGCInstance.GetProxyPlayer(component);
			component.GetComponent<DragonCollisionController>().IsInmune = true;
			StartCoroutine(rotateCannon());
			component.GetInputController().IgnoreInput = true;
			Vector3 eulerAngles = base.transform.rotation.eulerAngles;
			eulerAngles.x = 0f;
			_deltaRotate = 0f;
			Transform transform = base.transform.Find("ObjectToRotate");
			_startRotation = transform.rotation;
			if ((bool)Camera.main.GetComponent<CameraThirdPerson>() && Camera.main.GetComponent<CameraThirdPerson>().enabled)
			{
				Camera.main.GetComponent<CameraThirdPerson>().setKinematic(true);
			}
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
		DragonCharacterController dragon = DCC.GetDragon();
		float elasticity = Camera.main.GetComponent<CameraOrientativeTrigger>().GetElasticity();
		Camera.main.GetComponent<CameraOrientativeTrigger>().SetElasticity(0f);
		ThrowParticle();
		dragon.transform.position = base.transform.Find("ObjectToRotate").position;
		dragon.GetInputController().IgnoreInput = false;
		dragon.GetInputController().IgnoreJump = true;
		Vector3 up = base.transform.Find("ObjectToRotate").up;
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
