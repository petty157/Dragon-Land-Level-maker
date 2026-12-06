using System.Collections;
using UnityEngine;

public class NodeMapCameraEffects : MonoBehaviour
{
	private const float kStartBadPosition = -5000f;

	private const float kFactorStartZoom = 1.5f;

	private const float kStopElasticity = 0f;

	private const float kFactorSpeedMinPan = 0.15f;

	private float _maxScaleZoom = 1f;

	private float _minScaleZoom = 0.8f;

	private float _defaultScaleZoom = 1f;

	private float _orthoZoomSpeed = 0.1f;

	private float _speedPanZoomIn = 0.0635f;

	private float _speedPanZoomOut = 0.189f;

	private float _elasticity = 0.1f;

	private float _elasticityPan = 0.4f;

	private float _marginThreshold = 0.85f;

	private bool _applyZoom;

	private bool _ignoreInput;

	public Camera MainCamera;

	private Vector3 _offsetElasticity = Vector3.zero;

	private Vector3 _maxOffsetElasticity = Vector3.zero;

	private Vector3 _restorePosition;

	private Vector3 _newPosition;

	private Camera _camera3d;

	private Camera _camera2dTop;

	private bool _walk;

	private bool _firtsTimetutorial;

	private bool _openplay;

	private bool _openNoLives;

	private Vector3 _lastPosition = Vector3.one * -10000f;

	private bool _applyPan;

	private Vector3 prevPosition;

	private float prevSize = 1f;

	private float _marginLeftZoomOut = -1000f;

	private float _marginRightZoomOut = 1000f;

	private float _marginTopZoomOut = 1000f;

	private float _marginBottomZoomOut = -1000f;

	private float _marginLeftZoomIn = -1000f;

	private float _marginRightZoomIn = 1000f;

	private float _marginTopZoomIn = -1000f;

	private float _marginBottomZoomIn = 1000f;

	private GameObject _player;

	public GameObject _boss;

	public bool FirtsTimetutorial
	{
		get
		{
			return _firtsTimetutorial;
		}
		set
		{
			_firtsTimetutorial = value;
		}
	}

	public bool IgnoreInput
	{
		get
		{
			return _ignoreInput;
		}
		set
		{
			_ignoreInput = value;
		}
	}

	private void OnDestroy()
	{
		if (UIController.Instance != null)
		{
			UIController.Instance.OnLockCamera -= SetLockCamera;
		}
	}

	private void OnEnable()
	{
		_firtsTimetutorial = false;
	}

	private IEnumerator ApplyPan()
	{
		_applyPan = false;
		yield return new WaitForSeconds(0.2f);
		_offsetElasticity = Vector3.zero;
		_maxOffsetElasticity = Vector3.zero;
		_applyPan = true;
	}

	public void Init()
	{
		UIController.Instance.OnLockCamera -= SetLockCamera;
		UIController.Instance.OnLockCamera += SetLockCamera;
		string empty = string.Empty;
		if (ScreenResolution.Instance.IsAspectRatioBaseMobile)
		{
			_maxScaleZoom = GameData.Instance.GetGlobalNodeMapByKey("nodemap_zoom_out", _maxScaleZoom);
			_minScaleZoom = GameData.Instance.GetGlobalNodeMapByKey("nodemap_zoom_in", _minScaleZoom);
			_defaultScaleZoom = GameData.Instance.GetGlobalNodeMapByKey("nodemap_zoom_default", _defaultScaleZoom);
			empty = "_mobile";
		}
		else
		{
			_maxScaleZoom = GameData.Instance.GetGlobalNodeMapByKey("nodemap_zoom_out_ipad", _maxScaleZoom);
			_minScaleZoom = GameData.Instance.GetGlobalNodeMapByKey("nodemap_zoom_in_ipad", _minScaleZoom);
			_defaultScaleZoom = GameData.Instance.GetGlobalNodeMapByKey("nodemap_zoom_default_ipad", _defaultScaleZoom);
			empty = "_tablet";
		}
		_orthoZoomSpeed = GameData.Instance.GetGlobalNodeMapByKey("speed_zoom_nodemap_camera", _orthoZoomSpeed);
		_orthoZoomSpeed = ((!RenderData.IsLowDevice) ? GameData.Instance.GetGlobalNodeMapByKey("speed_zoom_nodemap_camera_hd", _orthoZoomSpeed) : _orthoZoomSpeed);
		_speedPanZoomIn = GameData.Instance.GetGlobalNodeMapByKey("speed_pan_zoom_in_nodemap_camera", _speedPanZoomIn);
		_speedPanZoomOut = GameData.Instance.GetGlobalNodeMapByKey("speed_pan_zoom_out_nodemap_camera", _speedPanZoomOut);
		_elasticity = GameData.Instance.GetGlobalNodeMapByKey("elasticity_spring_nodemap_camera", _elasticity);
		_elasticityPan = GameData.Instance.GetGlobalNodeMapByKey("elasticity_pan_nodemap_camera", _elasticityPan);
		_marginThreshold = GameData.Instance.GetGlobalNodeMapByKey("elasticity_spring_pan", _marginThreshold);
		prevSize = ((!LoadCinematicBoss() && !ProxyPadController.Instance.PadControlManager.GamePadIsConnected()) ? _defaultScaleZoom : _maxScaleZoom);
		_offsetElasticity = Vector3.zero;
		_maxOffsetElasticity = Vector3.zero;
		_lastPosition = Vector3.one * -10000f;
		StartCoroutine(ApplyPan());
		_camera3d = base.transform.GetChild(0).GetComponent<Camera>();
		_camera2dTop = base.transform.GetChild(1).GetComponent<Camera>();
		AssignMargins(empty);
		InitPlayer();
		InitCamera();
		CheckPrioritiesInNodeMap();
		if (LoadCinematicBoss())
		{
			UIController.Instance.LockCamera(false);
		}
		else if (!UIController.Instance.HasViewControllersOpeneded())
		{
			UIController.Instance.UnlockCamera(false);
		}
		else
		{
			UIController.Instance.LockCamera(false);
		}
	}

	private void InitPlayer()
	{
		if (SharedDataDragon.Instance.nodeMapController != null)
		{
			_player = SharedDataDragon.Instance.nodeMapController.Player;
		}
	}

	private void InitCamera()
	{
		MainCamera.orthographicSize = _defaultScaleZoom;
		_camera3d.orthographicSize = _defaultScaleZoom;
		_camera2dTop.orthographicSize = _defaultScaleZoom;
		if (_player != null)
		{
			if (SharedDataDragon.Instance.nodeMapController.NodemapUnlocked)
			{
				MainCamera.transform.position = _player.transform.position;
			}
			else
			{
				MainCamera.transform.position = SharedDataDragon.Instance.nodeMapController.nodemapContainer.transform.position;
			}
			float marginLeft = 0f;
			float marginRight = 0f;
			float marginTop = 0f;
			float marginBottom = 0f;
			GetMaxPositionsCameraWithZooms(ref marginLeft, ref marginRight, ref marginTop, ref marginBottom);
			Vector3 localPosition = MainCamera.transform.localPosition;
			localPosition.x = Mathf.Min(localPosition.x, marginRight + marginRight * _marginThreshold);
			localPosition.x = Mathf.Max(localPosition.x, marginLeft + marginLeft * _marginThreshold);
			localPosition.y = Mathf.Min(localPosition.y, marginTop + marginTop * _marginThreshold);
			localPosition.y = Mathf.Max(localPosition.y, marginBottom + marginBottom * _marginThreshold);
			MainCamera.transform.localPosition = localPosition;
		}
	}

	private void AssignMargins(string suffix)
	{
		_marginLeftZoomIn = GameData.Instance.GetGlobalNodeMapByKey("nodemap_margin_left_zoom_in" + suffix, 0f);
		_marginRightZoomIn = GameData.Instance.GetGlobalNodeMapByKey("nodemap_margin_right_zoom_in" + suffix, 0f);
		_marginTopZoomIn = GameData.Instance.GetGlobalNodeMapByKey("nodemap_margin_top_zoom_in" + suffix, 0f);
		_marginBottomZoomIn = GameData.Instance.GetGlobalNodeMapByKey("nodemap_margin_down_zoom_in" + suffix, 0f);
		_marginLeftZoomOut = GameData.Instance.GetGlobalNodeMapByKey("nodemap_margin_left_zoom_out" + suffix, 0f);
		_marginRightZoomOut = GameData.Instance.GetGlobalNodeMapByKey("nodemap_margin_right_zoom_out" + suffix, 0f);
		_marginTopZoomOut = GameData.Instance.GetGlobalNodeMapByKey("nodemap_margin_top_zoom_out" + suffix, 0f);
		_marginBottomZoomOut = GameData.Instance.GetGlobalNodeMapByKey("nodemap_margin_down_zoom_out" + suffix, 0f);
	}

	private bool LoadCinematicBoss()
	{
		if (UserState.Instance == null || GameData.Instance == null || string.IsNullOrEmpty(GameData.Instance.CurrentEpisodeId)) return false;
		return UserState.Instance.IsCinematicActive(GameData.Instance.CurrentEpisodeId);
	}

	private void CheckPrioritiesInNodeMap()
	{
		if (!TutorialManager.Instance)
		{
			return;
		}
		if (TutorialManager.Instance.IsTutorialActive())
		{
			if (TutorialManager.Instance.GetTypeTutorial() == TutorialManager.Tutorials.DRAGON_BUY)
			{
				TutorialManager.Instance.ThrowEvent();
			}
			return;
		}
		SharedDataDragon instance = SharedDataDragon.Instance;
		NodemapScenesController instance2 = NodemapScenesController.Instance;
		if (instance.HasMoveOn)
		{
			if (!_walk && !_openplay)
			{
				_walk = true;
				instance.nodeMapController.StartWalkDragon();
			}
		}
		else if (!_walk && !_openplay && LoadCinematicBoss())
		{
			_openplay = true;
			_firtsTimetutorial = true;
			_ignoreInput = true;
			instance.nodeMapController.ExecuteCinematic(delegate
			{
				_openplay = false;
				_firtsTimetutorial = false;
				_ignoreInput = false;
				CheckPrioritiesInNodeMap();
			});
		}
		else if (NodeMapHelper.ContinuingCampaign)
		{
			OpenLevelPopup(NodeMapHelper.OverrideCurrentLevel);
			NodeMapHelper.ContinuingCampaign = false;
		}
		else if (!_openplay && !_openNoLives && (_walk || (instance.GoToCampaignData && NodeMapHelper.IsFirstSessionEpisodes())) && instance2 != null && instance2.CanShowPopup() == null)
		{
			if (UserState.Instance.HasNoLives && ServiceLocator.Instance.VideoAdMgr.IsVideoAdRewardLivesAvaliable(UserState.Instance.Lives))
			{
				_openNoLives = true;
				PopupEffectNoLivesWatchVideoAd popupEffectNoLivesWatchVideoAd = instance.nodeMapPopUpController.ShowPopUpNoLivesWatchVideo();
				popupEffectNoLivesWatchVideoAd.SetOnCloseDelegate(delegate(bool openedVideo)
				{
					if (!openedVideo && SharedDataDragon.Instance.CanRecommendFacebookConnect())
					{
						UserState.Instance.ShowFacebookGift(PopupFacebookGiftController.Mode.Recommendation);
					}
				});
			}
			else
			{
				CampaignPhaseUserState currentCampaign = UserState.Instance.GetCurrentCampaign();
				if (currentCampaign != null && !currentCampaign.IsLocked)
				{
					int clickedLevel = instance.nodeMapController.GetClickedLevel();
					OpenLevelPopup(clickedLevel);
				}
			}
		}
		else if (!NodeMapHelper.IsFirstSessionEpisodes() && instance.CanOpenPopupAfterEvent() && (!_openplay || !_openNoLives))
		{
			GameData.Instance.GetPriorityPopupData().OpenPopups();
		}
	}

	public void OpenLevelPopup(int level)
	{
		SharedDataDragon instance = SharedDataDragon.Instance;
		OpenedPlay();
		instance.OpenPopupAfterEvent(false);
		instance.nodeMapPopUpController.OpenPlay(level);
	}

	public void OpenedPlay()
	{
		_openplay = true;
		_walk = false;
		SharedDataDragon.Instance.GoToCampaignData = false;
	}

	private void CheckFollowDragon()
	{
		if (SharedDataDragon.Instance != null && SharedDataDragon.Instance.nodeMapController != null && SharedDataDragon.Instance.nodeMapController.MovingPlayer() && (bool)_player)
		{
			MainCamera.transform.position = Vector3.Lerp(MainCamera.transform.position, _player.transform.position, 0.99f);
		}
	}

	private void CheckFollowBoss()
	{
		if (SharedDataDragon.Instance != null && SharedDataDragon.Instance.nodeMapController != null && (bool)_boss)
		{
			MainCamera.transform.position = Vector3.Lerp(MainCamera.transform.position, _boss.transform.position + Vector3.up, 0.9f);
		}
	}

	private void Update()
	{
		CheckPrioritiesInNodeMap();
		CheckFollowDragon();
		CheckFollowBoss();
		if (!_ignoreInput && base.enabled)
		{
			CheckZoom();
			if (!_applyZoom)
			{
				CheckPan();
			}
			CheckSpring();
		}
		CheckFollowPointer();
		LimitsCamera();
	}

	private void CheckFollowPointer()
	{
		if (ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
		{
			IPadNavigationUI padNavigation = ProxyPadController.Instance.PadNavigation;
			if (padNavigation.highlightController.TypeHightLight == TypeHightLightEnum.NODE && padNavigation.focusObject != null)
			{
				MainCamera.transform.position = Vector3.Lerp(MainCamera.transform.position, padNavigation.focusObject.transform.position, 0.01f);
			}
		}
	}

	public void SetZoom(float lerp)
	{
		MainCamera.orthographicSize = Mathf.Lerp(_minScaleZoom, _maxScaleZoom, lerp);
		_camera3d.orthographicSize = MainCamera.orthographicSize;
		_camera2dTop.orthographicSize = MainCamera.orthographicSize;
	}

	public void SetDirectZoom(float zoom)
	{
		MainCamera.orthographicSize = zoom;
		_camera3d.orthographicSize = MainCamera.orthographicSize;
		_camera2dTop.orthographicSize = MainCamera.orthographicSize;
	}

	public void FreezeCameraInCinematic()
	{
		_ignoreInput = true;
	}

	public float GetLerpSizeOrthographicCamera()
	{
		float orthographicSize = MainCamera.orthographicSize;
		return 1f - (orthographicSize - _maxScaleZoom) / (_minScaleZoom - _maxScaleZoom);
	}

	public void SetBoss(GameObject boss)
	{
		_boss = boss;
	}

	private void ZoomInEditor()
	{
		if (Input.GetKeyDown(KeyCode.Minus))
		{
			float a = 0.1f + MainCamera.GetComponent<Camera>().orthographicSize;
			a = Mathf.Max(a, _minScaleZoom);
			a = Mathf.Min(a, _maxScaleZoom);
			SetZoom(a);
			StopCoroutine(CanApplyPan());
			_applyZoom = true;
		}
		else if (Input.GetKeyDown(KeyCode.Plus))
		{
			float a2 = MainCamera.GetComponent<Camera>().orthographicSize - 0.1f;
			a2 = Mathf.Max(a2, _minScaleZoom);
			a2 = Mathf.Min(a2, _maxScaleZoom);
			SetZoom(a2);
			_applyZoom = true;
			StopCoroutine(CanApplyPan());
		}
		else if (_applyZoom)
		{
			StartCoroutine(CanApplyPan());
		}
	}

	private void ZoomMobile()
	{
		if (Input.touchCount == 2)
		{
			Touch touch = Input.GetTouch(0);
			Touch touch2 = Input.GetTouch(1);
			if (touch.phase == TouchPhase.Moved && touch2.phase == TouchPhase.Moved)
			{
				Vector2 vector = touch.position - touch.deltaPosition;
				Vector2 vector2 = touch2.position - touch2.deltaPosition;
				float magnitude = (vector - vector2).magnitude;
				float magnitude2 = (touch.position - touch2.position).magnitude;
				float num = magnitude - magnitude2;
				float orthographicSize = MainCamera.orthographicSize;
				orthographicSize += num * _orthoZoomSpeed * Time.deltaTime;
				orthographicSize = Mathf.Max(orthographicSize, _minScaleZoom);
				orthographicSize = Mathf.Min(orthographicSize, _maxScaleZoom);
				SetDirectZoom(orthographicSize);
				_applyZoom = true;
				StopCoroutine(CanApplyPan());
			}
			else if (touch.phase == TouchPhase.Ended || touch2.phase == TouchPhase.Ended)
			{
				StartCoroutine(CanApplyPan());
			}
		}
		else if (_applyZoom)
		{
			StartCoroutine(CanApplyPan());
		}
	}

	private void CheckZoom()
	{
		ZoomMobile();
	}

	private IEnumerator CanApplyPan()
	{
		yield return new WaitForSeconds(0.1f);
		if (_applyZoom)
		{
			_applyZoom = false;
		}
	}

	private void MovePan(Vector3 delta)
	{
		if (_lastPosition.x > -5000f && _applyPan)
		{
			_offsetElasticity += getNewMovement(delta * -1f);
			_maxOffsetElasticity = _offsetElasticity;
		}
	}

	public void LimitsCamera()
	{
		float marginLeft = 0f;
		float marginRight = 0f;
		float marginTop = 0f;
		float marginBottom = 0f;
		GetMaxPositionsCameraWithZooms(ref marginLeft, ref marginRight, ref marginTop, ref marginBottom);
		Vector3 localPosition = MainCamera.transform.localPosition;
		localPosition.x = Mathf.Min(localPosition.x, marginRight + marginRight * _marginThreshold);
		localPosition.x = Mathf.Max(localPosition.x, marginLeft + marginLeft * _marginThreshold);
		localPosition.y = Mathf.Min(localPosition.y, marginTop + marginTop * _marginThreshold);
		localPosition.y = Mathf.Max(localPosition.y, marginBottom + marginBottom * _marginThreshold);
		MainCamera.transform.localPosition = localPosition;
	}

	private Vector3 getNewMovement(Vector3 deltaNormalized)
	{
		Vector3 result = Vector4.zero;
		float lerpSizeOrthographicCamera = GetLerpSizeOrthographicCamera();
		lerpSizeOrthographicCamera = Mathf.Lerp(_speedPanZoomOut, _speedPanZoomIn, lerpSizeOrthographicCamera);
		result.x = deltaNormalized.x * lerpSizeOrthographicCamera * ScreenResolution.Instance.GetFactorToMoveInScreenWidth();
		result.y = deltaNormalized.y * lerpSizeOrthographicCamera * ScreenResolution.Instance.GetFactorToMoveInScreenHeight();
		return result;
	}

	private void CheckPanInMobile()
	{
		if (Input.touchCount == 1)
		{
			Touch touch = Input.GetTouch(0);
			if (touch.phase != TouchPhase.Moved)
			{
				_lastPosition = touch.position;
			}
			else if (touch.phase == TouchPhase.Moved)
			{
				Vector3 vector = touch.deltaPosition;
				Vector3 vector2 = new Vector3(touch.position.x, touch.position.y, 0f);
				vector = vector2 - _lastPosition;
				MovePan(vector);
				_lastPosition = vector2;
			}
		}
	}

	private void CheckPanInEditor()
	{
		if (Input.GetMouseButtonDown(0))
		{
			_lastPosition = Input.mousePosition;
		}
		if (Input.GetMouseButton(0))
		{
			Vector3 zero = Vector3.zero;
			zero = Input.mousePosition - _lastPosition;
			MovePan(zero);
			_lastPosition = Input.mousePosition;
		}
	}

	private void CheckPan()
	{
		CheckPanInMobile();
#if UNITY_EDITOR || DL_PC_RESTORE
		CheckPanInEditor();
#endif
		if (_maxOffsetElasticity.sqrMagnitude > 0f)
		{
			MainCamera.transform.localPosition += _offsetElasticity;
			_offsetElasticity = Vector3.Lerp(_offsetElasticity, Vector3.zero, _elasticityPan * Mathf.Max(0.15f, _offsetElasticity.sqrMagnitude / _maxOffsetElasticity.sqrMagnitude));
		}
	}

	private void GetMaxPositionsCameraWithZooms(ref float marginLeft, ref float marginRight, ref float marginTop, ref float marginBottom)
	{
		float lerpSizeOrthographicCamera = GetLerpSizeOrthographicCamera();
		float num = 1f - _marginThreshold;
		marginLeft = Mathf.Lerp(_marginLeftZoomIn, _marginLeftZoomOut, lerpSizeOrthographicCamera) * num;
		marginRight = Mathf.Lerp(_marginRightZoomIn, _marginRightZoomOut, lerpSizeOrthographicCamera) * num;
		marginTop = Mathf.Lerp(_marginTopZoomIn, _marginTopZoomOut, lerpSizeOrthographicCamera) * num;
		marginBottom = Mathf.Lerp(_marginBottomZoomIn, _marginBottomZoomOut, lerpSizeOrthographicCamera) * num;
	}

	private void CheckSpring()
	{
		Vector3 localPosition = MainCamera.transform.localPosition;
		float marginLeft = 0f;
		float marginRight = 0f;
		float marginTop = 0f;
		float marginBottom = 0f;
		GetMaxPositionsCameraWithZooms(ref marginLeft, ref marginRight, ref marginTop, ref marginBottom);
		if (localPosition.x < marginLeft)
		{
			localPosition.x = Mathf.Lerp(localPosition.x, marginLeft, _elasticity);
		}
		else if (localPosition.x > marginRight)
		{
			localPosition.x = Mathf.Lerp(localPosition.x, marginRight, _elasticity);
		}
		if (localPosition.y > marginTop)
		{
			localPosition.y = Mathf.Lerp(localPosition.y, marginTop, _elasticity);
		}
		else if (localPosition.y < marginBottom)
		{
			localPosition.y = Mathf.Lerp(localPosition.y, marginBottom, _elasticity);
		}
		MainCamera.transform.localPosition = localPosition;
	}

	private void SetLockCamera(bool value, bool disableCamera, bool resetPos)
	{
		if (IgnoreInput == value || base.transform == null)
		{
			return;
		}
		if (!value && resetPos)
		{
			base.transform.localPosition = prevPosition;
			SetDirectZoom(prevSize);
		}
		else
		{
			prevSize = GetComponent<Camera>().orthographicSize;
			prevPosition = base.transform.localPosition;
			if (resetPos)
			{
				SetDirectZoom(_defaultScaleZoom);
				base.transform.localPosition = Vector3.zero;
			}
		}
		IgnoreInput = value;
		if (disableCamera)
		{
			base.enabled = !value;
		}
	}
}
