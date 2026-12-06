using UnityEngine;

public class CameraFixedOrientation : CameraDragonLand
{
	private struct Disposition
	{
		public Vector3 position;

		public Vector3 orientation;

		public float elasticityFactor;
	}

	public float Elasticity = 0.1f;

	public bool PanZoomEnabled;

	private Vector3 Offset = new Vector3(0f, 7f, -7f);

	private Vector3 _lastOrientation;

	private bool _userMovesCamera;

	private bool _userZoomsCamera;

	private Vector2 _movingCameraPivot = Vector2.zero;

	private Vector2 _deltaCameraPivot = Vector2.zero;

	private float _distanceBetweenFingers;

	private float _deltaDistanceFingers;

	private JoystickController _joysticController;

	private void Start()
	{
		Init();
	}

	public void Init()
	{
		DragonCharacterController dragon = GetDragon();
		base.transform.position = dragon.transform.position + Offset;
		base.transform.LookAt(dragon.transform.position);
		_lastOrientation = base.transform.rotation.eulerAngles;
	}

	private void Update()
	{
		if (!_joysticController)
		{
			_joysticController = Object.FindObjectOfType<JoystickController>();
		}
		if (!_joysticController)
		{
			return;
		}
		bool userMovesCamera = _userMovesCamera;
		bool userZoomsCamera = _userZoomsCamera;
		_userMovesCamera = false;
		_userZoomsCamera = false;
		Vector2 vector = Vector3.zero;
		float num = 0f;
		if (PanZoomEnabled && Input.touchCount == 2 && !_joysticController.IsAnyButtonPressed() && Input.GetTouch(0).phase != TouchPhase.Began && Input.GetTouch(0).phase != TouchPhase.Ended && Input.GetTouch(1).phase != TouchPhase.Began && Input.GetTouch(1).phase != TouchPhase.Ended)
		{
			_userMovesCamera = true;
			_userZoomsCamera = true;
			vector = (Input.GetTouch(0).position + Input.GetTouch(1).position) / 2f;
			num = Vector2.Distance(Input.GetTouch(0).position, Input.GetTouch(1).position);
		}
		if (_userMovesCamera)
		{
			if ((bool)_joysticController)
			{
				_joysticController.DeactivateCurrentJoystick();
			}
			if (userMovesCamera)
			{
				_deltaCameraPivot = vector - _movingCameraPivot;
			}
			else
			{
				_deltaCameraPivot = Vector2.zero;
			}
			if (userZoomsCamera)
			{
				_deltaDistanceFingers = num - _distanceBetweenFingers;
			}
			else
			{
				_deltaDistanceFingers = 0f;
			}
			_movingCameraPivot = vector;
			_distanceBetweenFingers = num;
		}
		else
		{
			_joysticController.ActivateCurrentJoystick();
		}
	}

	private void FixedUpdate()
	{
		ProxyPlayer proxyDragon = GetProxyDragon();
		if (proxyDragon != null)
		{
			if (_userMovesCamera)
			{
				UpdateCameraUserDisposition(proxyDragon);
			}
			else
			{
				UpdateCameraThirdPerson(proxyDragon);
			}
		}
	}

	private void UpdateCameraThirdPerson(ProxyPlayer dcc)
	{
		base.transform.position = Vector3.Lerp(base.transform.position, dcc.GetDragon().transform.position + Offset, Elasticity);
		Vector3 position = dcc.GetDragon().transform.position;
		Vector3 euler = Vector3.Lerp(_lastOrientation, position, 0.1f);
		euler.y = (euler.z = 0f);
		base.transform.rotation = Quaternion.Euler(euler);
	}

	private void UpdateCameraUserDisposition(ProxyPlayer proxyPlayer)
	{
		Disposition disposition = default(Disposition);
		if (base.transform.position.y < proxyPlayer.GetDragon().transform.position.y + 1f)
		{
			_deltaCameraPivot.y = Mathf.Min(_deltaCameraPivot.y, 0f);
		}
		float num = Vector3.Angle(base.transform.position - proxyPlayer.GetDragon().transform.position, proxyPlayer.GetDragon().transform.up);
		if (num < 5f)
		{
			_deltaCameraPivot.y = Mathf.Max(_deltaCameraPivot.y, 0f);
		}
		Vector3 axis = base.transform.right * (0f - _deltaCameraPivot.y) + base.transform.up * _deltaCameraPivot.x;
		Vector3 position = RotatePointAround(base.transform.position, proxyPlayer.GetDragon().transform.position, axis, _deltaCameraPivot.magnitude * 0.1f);
		if (Vector3.Distance(base.transform.position, proxyPlayer.GetDragon().transform.position) < 3f)
		{
			_deltaDistanceFingers = Mathf.Min(_deltaDistanceFingers, 0f);
		}
		position += base.transform.forward * _deltaDistanceFingers * 0.02f;
		disposition.position = position;
		disposition.orientation = proxyPlayer.GetDragon().transform.position;
		disposition.elasticityFactor = 0f;
		base.transform.position = disposition.position;
		base.transform.LookAt(proxyPlayer.GetDragon().transform.position);
	}

	private Vector3 RotatePointAround(Vector3 point, Vector3 center, Vector3 axis, float angle)
	{
		Quaternion quaternion = Quaternion.AngleAxis(angle, axis);
		Vector3 vector = point - center;
		vector = quaternion * vector;
		return center + vector;
	}
}
