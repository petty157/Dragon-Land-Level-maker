using System;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
	public enum TypeCamera
	{
		CAMERA_THIRD_PERSON_FIXED = 0,
		CAMERA_FORWARD_ELASTICITY = 1,
		CAMERA_ON_RAILS = 2,
		CAMERA_ON_RAILS_AUTO = 3,
		CAMERA_ON_RAILS_BASIC = 4,
		CAMERA_HIDDEN_SPACES = 5,
		CAMERA_HIDDEN_SPACES_RESTRICTED_FORWARD = 6
	}

	private const float kMaxTimeEndPointAnimation = 3f;

	private const float kMaxTimeAfterEndPointAnimation = 3f;

	private const float kMaxTimeLookAt = 1f;

	public GameObject DummyPointEndAnimation;

	private static readonly Vector3 kStartForwardToDistance = new Vector3(-0.2f, -0.4f, 0.9f);

	private static readonly Vector3 kStartEulerAngles2DLevel = Vector3.right;

	private static readonly float kDistanceCameraPlayerInit = 14f;

	private static CameraController instance = null;

	private CameraFollowOnVolume[] _cameraForwardElasticity;

	private CameraBlockedDepthTrigger[] _cameraBlockedDepth;

	private CameraOrientativeThirdPerson[] _camerasOrientativeThirdPerson;

	private bool _dragonIsInsideVolume;

	private Transform _dummyPoint;

	private float _previousFov = -1f;

	private Vector3 _previousPositionCamera = Vector3.zero;

	private Quaternion _previousRotationCamera = Quaternion.identity;

	private bool _makeLookAt;

	private float _deltaTimeLookAt;

	private bool _haveSetPreviousRotation;

	private Vector3 _endPointCamera = Vector3.zero;

	private Quaternion _endRotationCamera = Quaternion.identity;

	private Action _callbackEndPositionCamera;

	private Vector3 _startEndAnimationPoint = Vector3.zero;

	private Quaternion _startEndAnimationRotation = Quaternion.identity;

	private Camera _mainCamera;

	private bool _endAnimationEnabled;

	private float _deltaTime;

	private TypeCamera _typeCamera;

	private Dictionary<TypeCamera, CameraDragonLand> _camerasBehaviour = new Dictionary<TypeCamera, CameraDragonLand>();

	private float _refreshTime;

	public static CameraController Instance
	{
		get
		{
			return instance;
		}
	}

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
		_cameraForwardElasticity = UnityEngine.Object.FindObjectsOfType<CameraFollowOnVolume>();
		_cameraBlockedDepth = UnityEngine.Object.FindObjectsOfType<CameraBlockedDepthTrigger>();
		_camerasOrientativeThirdPerson = UnityEngine.Object.FindObjectsOfType<CameraOrientativeThirdPerson>();
		if ((bool)GameController.instance && GameController.instance.Is2DLevel)
		{
			GameObject gameObject = GameObject.Find("SpawnPlayer");
			base.transform.rotation = Quaternion.Euler(kStartEulerAngles2DLevel);
			base.transform.position = -kStartForwardToDistance * kDistanceCameraPlayerInit + gameObject.transform.position;
		}
		_mainCamera = Camera.main;
		if (UnityEngine.Object.FindObjectOfType<AudioListener>() == null)
		{
			if (_mainCamera != null && _mainCamera.GetComponent<AudioListener>() == null)
			{
				_mainCamera.gameObject.AddComponent<AudioListener>();
			}
			else if (GetComponent<AudioListener>() == null)
			{
				gameObject.AddComponent<AudioListener>();
			}
		}
	}

	private void Update()
	{
		switch (_typeCamera)
		{
		case TypeCamera.CAMERA_FORWARD_ELASTICITY:
			UpdateDragonIsInside();
			break;
		}
		if (_makeLookAt)
		{
			MakeLookAt();
		}
		if (IGameController.IGCInstance != null && IGameController.IGCInstance.LevelStarted && _typeCamera == TypeCamera.CAMERA_THIRD_PERSON_FIXED)
		{
			_refreshTime += Time.deltaTime;
			if (_refreshTime > 1f || !_camerasBehaviour.ContainsKey(_typeCamera))
			{
				Vector3 position = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position;
				if (_camerasBehaviour.ContainsKey(_typeCamera))
				{
					CameraOrientativeTrigger cameraOrientativeTrigger = _camerasBehaviour[_typeCamera] as CameraOrientativeTrigger;
					if (cameraOrientativeTrigger.CameraVolume != null && !cameraOrientativeTrigger.CameraVolume.GetComponent<Collider>().bounds.Contains(position))
					{
						SwitchToBoundedCameraTrigger();
					}
				}
				else
				{
					SwitchToBoundedCameraTrigger();
				}
				_refreshTime = 0f;
			}
		}
		if (_endAnimationEnabled)
		{
			CheckAnimation();
		}
	}

	private void CheckAnimation()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime > 3f)
		{
			base.transform.position = _endPointCamera;
			base.transform.rotation = _endRotationCamera;
			if (_deltaTime >= 3f)
			{
				_endAnimationEnabled = false;
				if (_callbackEndPositionCamera != null)
				{
					_callbackEndPositionCamera();
				}
			}
		}
		else
		{
			base.transform.position = Vector3.Lerp(_startEndAnimationPoint, _endPointCamera, HelperEaseCurves.GetLerpEaseOut(_deltaTime / 3f));
			base.transform.rotation = Quaternion.Slerp(_startEndAnimationRotation, _endRotationCamera, HelperEaseCurves.GetLerpEaseOut(_deltaTime / 3f));
		}
	}

	public void Shake(float time, Vector3 localMovement, bool isLocal)
	{
		iTween.ShakePosition(_mainCamera.gameObject, iTween.Hash("amount", localMovement, "time", time, "islocal", isLocal, "oncomplete", "UnlockCamera", "oncompletetarget", base.gameObject));
		if (_typeCamera == TypeCamera.CAMERA_THIRD_PERSON_FIXED)
		{
			CameraOrientativeTrigger cameraOrientativeTrigger = _camerasBehaviour[_typeCamera] as CameraOrientativeTrigger;
			cameraOrientativeTrigger.SetFreezeCamera(true);
		}
	}

	public void UnlockCamera()
	{
		if (_typeCamera == TypeCamera.CAMERA_THIRD_PERSON_FIXED)
		{
			CameraOrientativeTrigger cameraOrientativeTrigger = _camerasBehaviour[_typeCamera] as CameraOrientativeTrigger;
			cameraOrientativeTrigger.SetFreezeCamera(false);
		}
	}

	public void SetEndCamera(Action callbackEndMovement)
	{
		_endPointCamera = DummyPointEndAnimation.transform.position;
		_endRotationCamera = DummyPointEndAnimation.transform.rotation;
		_callbackEndPositionCamera = callbackEndMovement;
		_startEndAnimationPoint = base.transform.position;
		_startEndAnimationRotation = base.transform.rotation;
		_endAnimationEnabled = true;
	}

	public void SwitchToBoundedCameraTrigger()
	{
		Vector3 position = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position;
		if (_camerasOrientativeThirdPerson == null || _camerasOrientativeThirdPerson.Length == 0)
		{
			_camerasOrientativeThirdPerson = UnityEngine.Object.FindObjectsOfType<CameraOrientativeThirdPerson>();
		}
		if (_camerasOrientativeThirdPerson != null)
		{
			for (int i = 0; i < _camerasOrientativeThirdPerson.Length; i++)
			{
				if (_camerasOrientativeThirdPerson[i] != null && _camerasOrientativeThirdPerson[i].GetComponent<Collider>() != null && _camerasOrientativeThirdPerson[i].GetComponent<Collider>().bounds.Contains(position))
				{
					_camerasOrientativeThirdPerson[i].PlayerEntersTrigger();
				}
			}
		}
	}

	private DragonCharacterController GetDragon()
	{
		return IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
	}

	private void MakeLookAt()
	{
		_deltaTimeLookAt += Time.deltaTime;
		if (_deltaTimeLookAt > 1f)
		{
			_makeLookAt = false;
			_deltaTimeLookAt = 0f;
		}
		else
		{
			Camera.main.transform.LookAt(GetDragon().transform.position);
		}
	}

	public void SetCameraDead(bool isEndLevel, EventDelegate.Callback callback = null)
	{
		CameraDragonLand value;
		if (_camerasBehaviour != null && _typeCamera == TypeCamera.CAMERA_ON_RAILS_AUTO && _camerasBehaviour.TryGetValue(_typeCamera, out value) && value != null)
		{
			CameraRailAutomatic cameraRailAutomatic = (CameraRailAutomatic)value;
			cameraRailAutomatic.StopCamera = true;
			if (!isEndLevel)
			{
				FadeOut(0.5f, callback);
			}
		}
	}

	public void PrepareCameraDead(ProxyPlayer player)
	{
		bool isEndLevel = false;
		if (player.GetDragon() != null && player.GetDragon().GetComponent<LifePlayer>() != null)
		{
			isEndLevel = player.GetDragon().GetComponent<LifePlayer>().GetHP() <= 0;
		}
		Instance.SetCameraDead(isEndLevel);
	}

	public void SavePositionDead()
	{
		_previousRotationCamera = base.transform.rotation;
		_haveSetPreviousRotation = true;
		CameraDragonLand value;
		if (_camerasBehaviour != null && _typeCamera == TypeCamera.CAMERA_THIRD_PERSON_FIXED && _camerasBehaviour.TryGetValue(_typeCamera, out value) && value != null)
		{
			CameraOrientativeTrigger cameraOrientativeTrigger = (CameraOrientativeTrigger)value;
			cameraOrientativeTrigger.CanApplyKinematic = false;
		}
	}

	private void RestoreRotationDead()
	{
		if (_haveSetPreviousRotation)
		{
			Vector3 eulerAngles = _previousRotationCamera.eulerAngles;
			eulerAngles.z = 0f;
			_previousRotationCamera = Quaternion.Euler(eulerAngles);
			base.transform.rotation = _previousRotationCamera;
			_previousRotationCamera = Quaternion.identity;
		}
	}

	public void RestorePositionDead(bool takeDamage)
	{
		CameraDragonLand value;
		if (_typeCamera != TypeCamera.CAMERA_ON_RAILS_AUTO)
		{
			RestoreRotationDead();
		}
		else if (_camerasBehaviour != null && _camerasBehaviour.TryGetValue(_typeCamera, out value) && value != null)
		{
			CameraRailAutomatic cRA = (CameraRailAutomatic)value;
			cRA.RestoreCameraToPlayerPosition();
			FadeIn(0.5f, null);
			WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
			waitForSecondsUpdate.MaxTime = 0.5f;
			waitForSecondsUpdate.Callback = delegate
			{
				cRA.RestoreMovementCamera(takeDamage);
			};
		}
		CameraDragonLand value2;
		if (_typeCamera == TypeCamera.CAMERA_THIRD_PERSON_FIXED && _camerasBehaviour != null && _camerasBehaviour.TryGetValue(_typeCamera, out value2) && value2 != null)
		{
			CameraOrientativeTrigger cameraOrientativeTrigger = (CameraOrientativeTrigger)value2;
			cameraOrientativeTrigger.CanApplyKinematic = true;
		}
	}

	public void EnabledCamera(TypeCamera type)
	{
		SwitchCamera(type);
	}

	public void EnabledCamera()
	{
		if (_camerasBehaviour != null && _camerasBehaviour.ContainsKey(_typeCamera))
		{
			_camerasBehaviour[_typeCamera].enabled = true;
		}
	}

	public float AddOffsetHeight(float offset)
	{
		if (_typeCamera == TypeCamera.CAMERA_FORWARD_ELASTICITY)
		{
			CameraForwardElasticity cameraForwardElasticity = _camerasBehaviour[_typeCamera] as CameraForwardElasticity;
			if ((bool)cameraForwardElasticity)
			{
				return cameraForwardElasticity.AddOffsetHeight(offset);
			}
		}
		return 0f;
	}

	private void SwitchAddCamera(TypeCamera type)
	{
		CameraDragonLand cameraDragonLand = null;
		switch (type)
		{
		case TypeCamera.CAMERA_FORWARD_ELASTICITY:
			cameraDragonLand = Camera.main.transform.gameObject.AddComponent<CameraForwardElasticity>();
			break;
		case TypeCamera.CAMERA_ON_RAILS:
			cameraDragonLand = Camera.main.transform.gameObject.AddComponent<CameraRail>();
			break;
		case TypeCamera.CAMERA_ON_RAILS_AUTO:
			cameraDragonLand = Camera.main.transform.gameObject.AddComponent<CameraRailAutomatic>();
			break;
		case TypeCamera.CAMERA_THIRD_PERSON_FIXED:
			cameraDragonLand = Camera.main.transform.gameObject.AddComponent<CameraOrientativeTrigger>();
			break;
		case TypeCamera.CAMERA_ON_RAILS_BASIC:
			cameraDragonLand = Camera.main.transform.gameObject.AddComponent<CameraRailBasic>();
			break;
		case TypeCamera.CAMERA_HIDDEN_SPACES:
			cameraDragonLand = Camera.main.transform.gameObject.AddComponent<StaticCamera>();
			break;
		case TypeCamera.CAMERA_HIDDEN_SPACES_RESTRICTED_FORWARD:
			cameraDragonLand = Camera.main.transform.gameObject.AddComponent<CameraFollowInsideVolume>();
			break;
		}
		if (cameraDragonLand != null)
		{
			_camerasBehaviour[type] = cameraDragonLand;
		}
	}

	public CameraDragonLand GetCamera(TypeCamera type)
	{
		if (_camerasBehaviour != null && _camerasBehaviour.ContainsKey(type))
		{
			return _camerasBehaviour[type];
		}
		return null;
	}

	public MonoBehaviour SwitchCamera(TypeCamera type)
	{
		_typeCamera = type;
		foreach (KeyValuePair<TypeCamera, CameraDragonLand> item in _camerasBehaviour)
		{
			item.Value.enabled = false;
		}
		if (!_camerasBehaviour.ContainsKey(type))
		{
			SwitchAddCamera(type);
		}
		else
		{
			_camerasBehaviour[type].enabled = true;
		}
		return _camerasBehaviour[type];
	}

	public void SaveState()
	{
		_previousPositionCamera = base.transform.position;
		_previousRotationCamera = base.transform.rotation;
	}

	public void ForceEndPosition(ref Vector3 outPosition, ref Quaternion rotation)
	{
		if (_camerasBehaviour != null && _camerasBehaviour.ContainsKey(_typeCamera))
		{
			_camerasBehaviour[_typeCamera].ForceEndPosition(ref outPosition, ref rotation);
		}
	}

	public void MoveCamera(Transform dummyCamera)
	{
		if ((bool)dummyCamera)
		{
			_dummyPoint = dummyCamera;
			base.transform.position = dummyCamera.position;
			base.transform.rotation = dummyCamera.rotation;
			_previousFov = base.transform.GetComponent<Camera>().fieldOfView;
			base.transform.GetComponent<Camera>().fieldOfView = dummyCamera.GetComponent<Camera>().fieldOfView;
		}
	}

	public Transform GetDummyPoint()
	{
		return _dummyPoint;
	}

	public void EnabledTriggersCamera(bool enabled)
	{
		GameObject gameObject = GameObject.FindGameObjectWithTag("TriggersCamera");
		for (int i = 0; i < gameObject.transform.childCount; i++)
		{
			if ((bool)gameObject.transform.GetChild(i) && (bool)gameObject.transform.GetChild(i).GetComponent<Collider>())
			{
				gameObject.transform.GetChild(i).GetComponent<Collider>().enabled = enabled;
			}
			else if ((bool)gameObject.transform.GetChild(i) && gameObject.transform.GetChild(i).childCount > 0 && (bool)gameObject.transform.GetChild(i).GetChild(0).GetComponent<Collider>())
			{
				gameObject.transform.GetChild(i).GetChild(0).GetComponent<Collider>()
					.enabled = enabled;
			}
		}
	}

	public void RestoreFov()
	{
		if (_previousFov != -1f)
		{
			_dummyPoint = null;
			base.transform.GetComponent<Camera>().fieldOfView = _previousFov;
			_previousFov = -1f;
		}
	}

	public void RestoreCamera()
	{
		if (_typeCamera == TypeCamera.CAMERA_ON_RAILS_BASIC)
		{
			base.transform.position = _previousPositionCamera;
			base.transform.rotation = _previousRotationCamera;
		}
	}

	public bool DragonIsInside()
	{
		return _dragonIsInsideVolume;
	}

	private void UpdateDragonIsInsideOnRailBasic()
	{
		_dragonIsInsideVolume = false;
		for (int i = 0; i < _cameraBlockedDepth.Length; i++)
		{
			_dragonIsInsideVolume = _cameraBlockedDepth[i].GetDragonIsInside();
			if (_dragonIsInsideVolume)
			{
				break;
			}
		}
	}

	private void UpdateDragonIsInside()
	{
		_dragonIsInsideVolume = false;
		for (int i = 0; i < _cameraForwardElasticity.Length; i++)
		{
			_dragonIsInsideVolume = _cameraForwardElasticity[i].GetDragonIsInside();
			if (_dragonIsInsideVolume)
			{
				break;
			}
		}
	}

	public void FadeOut(float timeFade, EventDelegate.Callback callback)
	{
		GameController.instance.GuiMain.SpriteFadePanel.alpha = 0f;
		GameController.instance.GuiMain.SpriteFade.enabled = true;
		TweenAlpha tweenAlpha = TweenAlpha.Begin(GameController.instance.GuiMain.SpriteFadePanel.gameObject, timeFade, 1f);
		tweenAlpha.ignoreTimeScale = true;
		if (callback != null)
		{
			tweenAlpha.SetOnFinished(callback);
		}
	}

	public void FadeIn(float timeFade, EventDelegate.Callback callback)
	{
		WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
		waitForSecondsUpdate.MaxTime = timeFade + 0.1f;
		waitForSecondsUpdate.Callback = FinishTransitionFade;
		TweenAlpha tweenAlpha = TweenAlpha.Begin(GameController.instance.GuiMain.SpriteFadePanel.gameObject, timeFade, 0f);
		tweenAlpha.ignoreTimeScale = true;
		if (callback != null)
		{
			tweenAlpha.SetOnFinished(callback);
		}
	}

	public void RestoreParameters()
	{
		_camerasBehaviour[_typeCamera].RestoreParameters();
	}

	public void DisableCamera()
	{
		if (_camerasBehaviour != null && _camerasBehaviour.ContainsKey(_typeCamera))
		{
			_camerasBehaviour[_typeCamera].enabled = false;
		}
	}

	public bool IsCameraScroll()
	{
		return _typeCamera == TypeCamera.CAMERA_ON_RAILS_AUTO;
	}

	public bool IsDeadByCamera()
	{
		return _typeCamera == TypeCamera.CAMERA_ON_RAILS_AUTO && ((CameraRailAutomatic)_camerasBehaviour[_typeCamera]).IsDead;
	}

	public void SetDeadByCamera()
	{
		((CameraRailAutomatic)_camerasBehaviour[_typeCamera]).IsDead = true;
	}

	public bool IsCameraScrollTakingDamage()
	{
		return _camerasBehaviour[_typeCamera] is CameraRailAutomatic && ((CameraRailAutomatic)_camerasBehaviour[_typeCamera]).IsTakingDamage;
	}

	public void StopCameraScroll()
	{
		if (_typeCamera == TypeCamera.CAMERA_ON_RAILS_AUTO)
		{
			((CameraRailAutomatic)_camerasBehaviour[_typeCamera]).StopCameraDead();
		}
	}

	private void FinishTransitionFade()
	{
		if ((bool)GUIMain.Instance)
		{
			GUIMain.Instance.ResetFadePanel();
		}
	}

	public void EnableCameraController(bool enabled)
	{
		if (_camerasBehaviour.ContainsKey(_typeCamera))
		{
			_camerasBehaviour[_typeCamera].enabled = enabled;
			base.enabled = enabled;
		}
	}
}
