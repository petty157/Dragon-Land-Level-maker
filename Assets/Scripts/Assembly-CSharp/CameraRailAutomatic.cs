using UnityEngine;

public class CameraRailAutomatic : CameraDragonLand
{
	private const string CameraRailDamageSource = "CameraRailAutomatic";

	private static readonly float kMaxTimeAppearDragon = 2f;

	private float _damage = 20f;

	private Transform _route;

	private Transform _currentPointInRail;

	private Transform _nextPointInRail;

	private Vector3 _dummyEndPosition = Vector3.zero;

	private Quaternion _dummyEndRotation = Quaternion.identity;

	private bool _isInDeadMode;

	private bool _configurationReady;

	private bool _leftDead = true;

	private bool _rightDead;

	private bool _upDead;

	private bool _downDead;

	private Vector3 _endPoint = Vector3.zero;

	private Vector3 _startPositionCamera = Vector3.zero;

	private Quaternion _startRotationCamera = Quaternion.identity;

	private float _elasticityCamera = 0.01f;

	private bool _kinematicActive;

	private float _distanceForward;

	private Vector3 _positionCamera = Vector3.zero;

	private int _index = 1;

	private float _deltaTime;

	private float _maxTime;

	private float _velocity;

	private bool _takesDamage;

	private bool _canFreezeFinalCoin;

	private float _maxTimeBetweenPoints;

	private float _deltaTimeBetweenPoints;

	private Vector3 _localPositionByCamera = Vector3.one;

	private Vector3 _forwardDirection = Vector3.zero;

	private bool _stopCamera;

	public bool StopCamera
	{
		get
		{
			return _stopCamera;
		}
		set
		{
			_stopCamera = value;
		}
	}

	public bool IsDead
	{
		get
		{
			return _isInDeadMode;
		}
		set
		{
			_isInDeadMode = value;
		}
	}

	public bool IsTakingDamage
	{
		get
		{
			return _canFreezeFinalCoin;
		}
	}

	private void Start()
	{
		_damage = GameData.Instance.GetTrapValues(GameData.Instance.GameMode, UserState.Instance.CurrentLevel, "AUTO_SCROLL", base.gameObject.name).Damage;
	}

	private Transform GetMinDistance(Transform route, DragonCharacterController dcc)
	{
		float num = 1000f;
		Transform result = null;
		for (int i = 0; i < route.childCount; i++)
		{
			float num2 = Vector3.Magnitude(dcc.transform.position - route.GetChild(i).position);
			if (num2 < num)
			{
				result = route.GetChild(i);
				num = num2;
				_index = i + 1;
			}
		}
		return result;
	}

	private void TakesDamage()
	{
		UIController.Instance.ShowBlockScreen(false);
		DragonCharacterController dragon = GetDragon();
		dragon.GetInputController().IgnoreInput = true;
		_endPoint = PhysicsHelper.GetGroundCollision(Camera.main.transform.position, Camera.main.transform.forward);
		dragon.transform.LookAt(_endPoint);
		dragon.DisableShadow();
		GameController.instance.GuiMain.DoFlash();
		_takesDamage = true;
		_canFreezeFinalCoin = true;
		_deltaTime = 0f;
		if (!IGameController.IGCInstance.IsMicroLevel())
		{
			DragonAnimationDeadCameraScroll dragonAnimationDeadCameraScroll = dragon.gameObject.AddComponent<DragonAnimationDeadCameraScroll>();
			dragonAnimationDeadCameraScroll.MaxTimeAnimation = kMaxTimeAppearDragon;
			dragonAnimationDeadCameraScroll.endPoint = _endPoint;
		}
		else
		{
			dragon.GetLifePlayer().TakesDamage(dragon.GetLifePlayer().GetHP(), "CameraRailAutomatic");
			GameModeMicro gameModeMicro = (GameModeMicro)GameController.instance.GameMode;
			gameModeMicro.SetDeathSource("CameraRailAutomatic");
			gameModeMicro.GameLose();
			_stopCamera = true;
			IsDead = true;
			_takesDamage = false;
			_canFreezeFinalCoin = false;
		}
		dragon.GetCollisionController().TemporallyInmuneInGUIScene(2f);
	}

	public void StopCameraDead()
	{
		_stopCamera = true;
		IsDead = true;
		_takesDamage = false;
		_canFreezeFinalCoin = false;
	}

	private void UpdateAnimationDeadDragon(ProxyPlayer dcc)
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime > kMaxTimeAppearDragon * 0.5f && !GameController.instance.LevelEnded)
		{
			if (dcc.GetDragon().GetLifePlayer().GetHP() <= 0)
			{
				GameController.instance.LevelEnded = true;
				GameController.instance.PlayerControllerProxyRef.GetDragon().DragonMovementController.DisablePad();
				GameController.instance.GameMode.GameLose(false);
				dcc.GetDragon().Dead();
			}
			else
			{
				_takesDamage = false;
				_deltaTime = 0f;
				_stopCamera = true;
				CameraController.Instance.SetCameraDead(false);
				WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
				waitForSecondsUpdate.Callback = RestorePlayer;
				waitForSecondsUpdate.MaxTime = 0.5f;
			}
		}
	}

	public void RestorePlayer()
	{
		UIController.Instance.HideBlockScreen();
		DragonCharacterController dragon = GetDragon();
		DragonAnimationDeadCameraScroll component = dragon.GetComponent<DragonAnimationDeadCameraScroll>();
		if ((bool)component)
		{
			component.InstantDestroy = true;
		}
		IGameController.IGCInstance.RestartController.ResetPosition();
		GameObject gRespawn = Object.Instantiate(ResourcesEx.Load("tornado_spawn"), dragon.transform.position, Quaternion.identity) as GameObject;
		_canFreezeFinalCoin = false;
		WaitForSecondsUpdate waitForSecondsUpdate = gRespawn.AddComponent<WaitForSecondsUpdate>();
		waitForSecondsUpdate.MaxTime = 1f;
		waitForSecondsUpdate.Callback = delegate
		{
			gRespawn.GetComponentInChildren<ParticleSystem>().Stop();
			Object.Destroy(gRespawn, 1f);
		};
		CameraController.Instance.RestorePositionDead(true);
	}

	public void ConfigureParameters(Transform route, float ElasticityCamera, Transform dummy, float timeBetweenNodes)
	{
		DragonCharacterController dragon = GetDragon();
		if (!_configurationReady)
		{
			_maxTimeBetweenPoints = timeBetweenNodes;
			_deltaTime = 0f;
			_route = route;
			_startPositionCamera = Camera.main.transform.position;
			_startRotationCamera = Camera.main.transform.rotation;
			_currentPointInRail = GetMinDistance(route, dragon);
			if (_index < _route.childCount - 1)
			{
				_nextPointInRail = _route.GetChild(_index);
			}
			else
			{
				_nextPointInRail = _currentPointInRail;
			}
			float num = Vector3.Distance(_nextPointInRail.position, _currentPointInRail.position);
			_velocity = num / _maxTimeBetweenPoints;
			_dummyEndPosition = dummy.position;
			_dummyEndRotation = dummy.rotation;
			_endPoint = _currentPointInRail.position;
			_elasticityCamera = ElasticityCamera;
			_kinematicActive = true;
			_distanceForward = Vector3.Distance(dragon.transform.position, _dummyEndPosition);
			_forwardDirection = (dragon.transform.position - _dummyEndPosition).normalized;
			_configurationReady = true;
		}
	}

	public void ConfigureDeadZones(bool leftDead, bool upDead, bool rightDead, bool downDead)
	{
		_leftDead = leftDead;
		_upDead = upDead;
		_rightDead = rightDead;
		_downDead = downDead;
	}

	public void RestoreMovementCamera(bool takeDamage)
	{
		bool isMicroLevel = IGameController.IGCInstance.IsMicroLevel();
		WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
		DragonCharacterController dcc = GetDragon();
		if (takeDamage && !isMicroLevel)
		{
			dcc.GetLifePlayer().TakesDamage((int)_damage, "CameraRailAutomatic");
		}
		waitForSecondsUpdate.MaxTime = 1f;
		waitForSecondsUpdate.Callback = delegate
		{
			if (dcc.GetLifePlayer().GetHP() > 0 || isMicroLevel)
			{
				IsDead = false;
				StopCamera = false;
				dcc.GetInputController().IgnoreInput = false;
				ReloadPositionInViewportPoint();
				dcc.EnableShadow();
			}
			else
			{
				IsDead = false;
				GameController.instance.GameMode.GameLose(false);
			}
		};
	}

	public void RestoreCameraToPlayerPosition()
	{
		_currentPointInRail = GetMinDistance(_route, GetDragon());
		_index = Mathf.Min(_index, _route.childCount - 1);
		_nextPointInRail = _route.GetChild(_index);
		float num = Vector3.Distance(_nextPointInRail.position, _currentPointInRail.position);
		_deltaTimeBetweenPoints = 0f;
		_maxTimeBetweenPoints = num / _velocity;
		_endPoint = _currentPointInRail.position;
		base.transform.rotation = _dummyEndRotation;
		base.transform.position = _endPoint - _forwardDirection * _distanceForward;
	}

	private void DisableKinematic()
	{
		_kinematicActive = false;
		_endPoint = Camera.main.transform.position;
	}

	private bool IsOutsideCamera()
	{
		return (false || (_leftDead && _localPositionByCamera.x < -0.05f) || (_rightDead && _localPositionByCamera.x > 1.05f) || (_upDead && _localPositionByCamera.y > 1.05f) || (_downDead && _localPositionByCamera.y < -0.05f)) && !_takesDamage;
	}

	public void ReloadPositionInViewportPoint()
	{
		_localPositionByCamera = base.transform.GetComponent<Camera>().WorldToViewportPoint(IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position);
	}

	private void FixedUpdate()
	{
		if (_stopCamera)
		{
			return;
		}
		ProxyPlayer proxyDragon = GetProxyDragon();
		if (proxyDragon == null || !proxyDragon.IsValidDragon())
		{
			return;
		}
		if ((bool)GameController.instance && !GameController.instance.LevelEnded && IsOutsideCamera() && !IsDead)
		{
			TakesDamage();
		}
		_localPositionByCamera = base.transform.GetComponent<Camera>().WorldToViewportPoint(proxyDragon.GetDragon().transform.position);
		if (!_takesDamage)
		{
			if (_kinematicActive)
			{
				CheckTransitionCamera();
			}
			else
			{
				CheckCameraRail();
			}
		}
		else
		{
			UpdateAnimationDeadDragon(proxyDragon);
		}
	}

	public override void RestoreParameters()
	{
		_takesDamage = false;
	}

	private void CheckTransitionCamera()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= _maxTime)
		{
			base.transform.rotation = _dummyEndRotation;
			DisableKinematic();
		}
		else
		{
			Camera.main.transform.position = Vector3.Lerp(_startPositionCamera, _dummyEndPosition, _deltaTime / _maxTime);
			Camera.main.transform.rotation = Quaternion.Slerp(_startRotationCamera, _dummyEndRotation, _deltaTime / _maxTime);
		}
	}

	private void CheckCameraRail()
	{
		_positionCamera = Camera.main.transform.position;
		Quaternion rotation = Camera.main.transform.rotation;
		float x = rotation.eulerAngles.x;
		Vector3 eulerAngles = Quaternion.LookRotation(-_currentPointInRail.right).eulerAngles;
		eulerAngles.x = x;
		Quaternion b = Quaternion.Euler(eulerAngles);
		eulerAngles = Quaternion.Slerp(rotation, b, _elasticityCamera * 0.1f * PrototypeHelper.GetDeltaTimeToLerp()).eulerAngles;
		eulerAngles.x = x;
		rotation = Quaternion.Euler(eulerAngles);
		Camera.main.transform.rotation = rotation;
		_dummyEndRotation = base.transform.rotation;
		_deltaTimeBetweenPoints += Time.deltaTime;
		if (_deltaTimeBetweenPoints >= _maxTimeBetweenPoints)
		{
			_index++;
			if (_index < _route.childCount - 1)
			{
				_deltaTimeBetweenPoints = 0f;
				_currentPointInRail = _nextPointInRail;
				_nextPointInRail = _route.GetChild(_index);
				float num = Vector3.Distance(_nextPointInRail.position, _currentPointInRail.position);
				_maxTimeBetweenPoints = num / _velocity;
			}
		}
		_endPoint = Vector3.Lerp(_currentPointInRail.position, _nextPointInRail.position, _deltaTimeBetweenPoints / _maxTimeBetweenPoints);
		Camera.main.transform.position = Vector3.Lerp(_positionCamera, _endPoint - _forwardDirection * _distanceForward, _elasticityCamera * PrototypeHelper.GetDeltaTimeToLerp());
	}
}
