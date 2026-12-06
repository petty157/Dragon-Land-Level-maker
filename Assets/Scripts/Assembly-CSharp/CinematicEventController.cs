using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class CinematicEventController : MonoBehaviour
{
	public enum EASE
	{
		LINEAL = 0,
		EASE_OUT = 1,
		EASE_IN = 2,
		EASE_IN_OUT = 3,
		EASE_IN_OUT_ELASTIC = 4,
		EASE_IN_OUT_SMOOTH = 5,
		EASE_EXPONENTIAL = 6
	}

	public enum TYPE_INIT_MOVEMENT
	{
		START_AND_END = 0,
		ONLY_END = 1
	}

	public enum TRIGGER
	{
		ACTIVATION = 0,
		DESTRUCTION = 1
	}

	private enum STATE
	{
		NONE = 0,
		CHECKING_CONDITIONS = 1,
		NEXT_EVENT = 2,
		DELAY = 3,
		START_ACTION = 4,
		IN_ACTION = 5,
		END_ACTION = 6
	}

	public enum TYPE_EVENT
	{
		MOVEMENT = 0,
		ANIMATION = 1,
		SHAKE_CAMERA = 2,
		INSTANTIATE_OBJECT = 3,
		ENABLE_OBJECT = 4,
		DISABLE_OBJECT = 5,
		DESTROY_OBJECT = 6,
		FLASH_UI = 7,
		DISABLE_SCRIPT = 8,
		ENABLE_SCRIPT = 9,
		SAVE_POINT = 10,
		RESTORE_POINT = 11,
		RESTORE_POINT_MOVEMENT = 12,
		SOUND = 13,
		WAIT = 14,
		SEND_FUNNEL = 15,
		MESH_TEXTURE_OFFSET = 16
	}

	public enum TYPE_ANIMATION
	{
		BOOL = 0,
		INT = 1,
		FLOAT = 2,
		TRIGGER = 3
	}

	public enum TYPE_ACTIVATION
	{
		PLAYER = 0,
		ENEMY = 1,
		BOTH = 2
	}

	public enum TYPE_SPAWN
	{
		INSTANTIATE = 0,
		CLONE = 1
	}

	public enum TYPE_MOVEMENT
	{
		POSITION_AND_ROTATION = 0,
		POSITION = 1,
		ROTATION = 2
	}

	public class PositionAndRotation
	{
		public Vector3 Position { get; private set; }

		public Quaternion Rotation { get; private set; }

		public PositionAndRotation(Vector3 position, Quaternion rotation)
		{
			Position = position;
			Rotation = rotation;
		}
	}

	private static readonly Vector3 kOffsetShake = Vector3.one * 0.1f;

	public List<CinematicEvent> CinematicEvents = new List<CinematicEvent>();

	private CinematicEvent _cinematicCurrentEvent;

	public TYPE_ACTIVATION TypeActivation;

	public bool CinematicMode;

	public bool DisableInputs;

	public bool IsMainCinematic = true;

	public TRIGGER Trigger;

	public Transform parent;

	private STATE _state;

	private Dictionary<GameObject, PositionAndRotation> _saveStates = new Dictionary<GameObject, PositionAndRotation>();

	private Rigidbody _rigidBodyObjectToMove;

	private int _eventId;

	private bool _finish;

	private bool _enter;

	private float _delay;

	private float _deltaTime;

	private Action _endCallback;

	private Vector3 _startPosition = Vector3.zero;

	private Quaternion _startRotation = Quaternion.identity;

	private bool NeedSetPosition
	{
		get
		{
			return _cinematicCurrentEvent != null && (_cinematicCurrentEvent.TypeMovement == TYPE_MOVEMENT.POSITION || _cinematicCurrentEvent.TypeMovement == TYPE_MOVEMENT.POSITION_AND_ROTATION);
		}
	}

	private bool NeedSetRotation
	{
		get
		{
			return _cinematicCurrentEvent != null && (_cinematicCurrentEvent.TypeMovement == TYPE_MOVEMENT.ROTATION || _cinematicCurrentEvent.TypeMovement == TYPE_MOVEMENT.POSITION_AND_ROTATION);
		}
	}

	private void Start()
	{
		SortListEvents();
		CheckInitConditions();
	}

	public void SortListEvents()
	{
		CinematicEvents.Sort((CinematicEvent x, CinematicEvent y) => x.ExecutionOrder.CompareTo(y.ExecutionOrder));
	}

	public void SetEndCallback(Action callback)
	{
		_endCallback = callback;
	}

	private void CheckInitConditions()
	{
		switch (Trigger)
		{
		case TRIGGER.ACTIVATION:
			_state = STATE.NONE;
			break;
		case TRIGGER.DESTRUCTION:
			_state = STATE.CHECKING_CONDITIONS;
			break;
		}
	}

	private void Update()
	{
		if (!_finish)
		{
			UpdateStates();
		}
	}

	public void ForceStartAnimation()
	{
		StartCinematic();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (Trigger == TRIGGER.ACTIVATION && !_finish && !_enter)
		{
			bool flag = other.CompareTag("Player") && (TypeActivation == TYPE_ACTIVATION.BOTH || TypeActivation == TYPE_ACTIVATION.PLAYER);
			bool flag2 = other.CompareTag("Enemy") && (TypeActivation == TYPE_ACTIVATION.BOTH || TypeActivation == TYPE_ACTIVATION.ENEMY);
			if (flag || flag2)
			{
				StartCinematic();
			}
		}
	}

	private void CheckConditionDestroyElement()
	{
		if (parent == null || parent.childCount == 0)
		{
			StartCinematic();
		}
	}

	private void UpdateStates()
	{
		switch (_state)
		{
		case STATE.CHECKING_CONDITIONS:
			CheckConditionDestroyElement();
			break;
		case STATE.NEXT_EVENT:
			NextEvent();
			break;
		case STATE.DELAY:
			WaitTime();
			break;
		case STATE.START_ACTION:
			ActivateAction();
			break;
		case STATE.IN_ACTION:
			UpdateAction();
			break;
		case STATE.END_ACTION:
			FinishAction();
			break;
		}
	}

	private void NextEvent()
	{
		if (_eventId == CinematicEvents.Count)
		{
			Finish();
			return;
		}
		_cinematicCurrentEvent = CinematicEvents[_eventId];
		_delay = (_deltaTime = 0f);
		if (_cinematicCurrentEvent == null)
		{
			EndAction();
		}
		else if (_cinematicCurrentEvent.DelayInit > 0f)
		{
			_state = STATE.DELAY;
		}
		else
		{
			_state = STATE.START_ACTION;
		}
	}

	private void EndAction()
	{
		_state = STATE.END_ACTION;
	}

	private void ActivateAction()
	{
		if (_cinematicCurrentEvent == null)
		{
			EndAction();
			return;
		}
		switch (_cinematicCurrentEvent.TypeEvent)
		{
		case TYPE_EVENT.ANIMATION:
			UpdateAnimation();
			break;
		case TYPE_EVENT.DISABLE_OBJECT:
			DisableObject();
			break;
		case TYPE_EVENT.DESTROY_OBJECT:
			DestroyObject();
			break;
		case TYPE_EVENT.ENABLE_OBJECT:
			EnableObject();
			break;
		case TYPE_EVENT.INSTANTIATE_OBJECT:
			InstantiateObject();
			break;
		case TYPE_EVENT.MOVEMENT:
			PrepareMovement();
			break;
		case TYPE_EVENT.SHAKE_CAMERA:
			ShakeCamera();
			break;
		case TYPE_EVENT.FLASH_UI:
			DoFlash();
			break;
		case TYPE_EVENT.DISABLE_SCRIPT:
			CheckAllScripts(false);
			break;
		case TYPE_EVENT.ENABLE_SCRIPT:
			CheckAllScripts(true);
			break;
		case TYPE_EVENT.SAVE_POINT:
			SavePoint();
			break;
		case TYPE_EVENT.RESTORE_POINT:
			RestorePoint();
			break;
		case TYPE_EVENT.RESTORE_POINT_MOVEMENT:
			RestorePointMovement();
			break;
		case TYPE_EVENT.SOUND:
			TriggerSound();
			break;
		case TYPE_EVENT.WAIT:
			Wait();
			break;
		case TYPE_EVENT.SEND_FUNNEL:
			SendFunnel();
			break;
		case TYPE_EVENT.MESH_TEXTURE_OFFSET:
			MeshTextureOffset();
			break;
		}
	}

	private void MeshTextureOffset()
	{
		if (_cinematicCurrentEvent == null || _cinematicCurrentEvent.Mesh == null || _cinematicCurrentEvent.Mesh.material == null)
		{
			EndAction();
			return;
		}
		_cinematicCurrentEvent.Mesh.material.mainTextureOffset = _cinematicCurrentEvent.OffsetTile;
		EndAction();
	}

	private void SendFunnel()
	{
		if (_cinematicCurrentEvent == null || string.IsNullOrEmpty(_cinematicCurrentEvent.NamePrefabToInstantiate))
		{
			EndAction();
			return;
		}
		EventTrackerHelper.Funnel("GameEvent", _cinematicCurrentEvent.NamePrefabToInstantiate);
		EndAction();
	}

	private void Wait()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= _cinematicCurrentEvent.TimeAction)
		{
			_deltaTime = 0f;
			EndAction();
		}
	}

	private void TriggerSound()
	{
		if (_cinematicCurrentEvent == null || string.IsNullOrEmpty(_cinematicCurrentEvent.NamePrefabToInstantiate))
		{
			EndAction();
			return;
		}
		MasterAudio.PlaySoundAndForget(_cinematicCurrentEvent.NamePrefabToInstantiate);
		EndAction();
	}

	private void SavePoint()
	{
		if (_cinematicCurrentEvent == null || _cinematicCurrentEvent.Target == null)
		{
			EndAction();
			return;
		}
		_saveStates[_cinematicCurrentEvent.Target] = new PositionAndRotation(_cinematicCurrentEvent.Target.transform.position, _cinematicCurrentEvent.Target.transform.rotation);
		EndAction();
	}

	private void SetPositionAndRotation(Vector3 position, Quaternion rotation)
	{
		if ((bool)_rigidBodyObjectToMove)
		{
			if (NeedSetPosition)
			{
				_rigidBodyObjectToMove.MovePosition(position);
			}
			if (NeedSetRotation)
			{
				_rigidBodyObjectToMove.MoveRotation(rotation);
			}
		}
		else
		{
			if (NeedSetPosition)
			{
				_cinematicCurrentEvent.Target.transform.position = position;
			}
			if (NeedSetRotation)
			{
				_cinematicCurrentEvent.Target.transform.rotation = rotation;
			}
		}
	}

	private void EndRestoreMovement()
	{
		if (_cinematicCurrentEvent.Target != null)
		{
			EndMovement(_saveStates[_cinematicCurrentEvent.Target].Position, _saveStates[_cinematicCurrentEvent.Target].Rotation);
			_saveStates.Remove(_cinematicCurrentEvent.Target);
		}
	}

	private void RestorePointMovement()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= _cinematicCurrentEvent.TimeAction || _cinematicCurrentEvent.Target == null || !_saveStates.ContainsKey(_cinematicCurrentEvent.Target))
		{
			EndRestoreMovement();
			return;
		}
		float lerp = GetLerp(_cinematicCurrentEvent.EaseType, _deltaTime, _cinematicCurrentEvent.TimeAction);
		Vector3 position = ((!NeedSetPosition) ? Vector3.zero : Vector3.Lerp(_startPosition, _saveStates[_cinematicCurrentEvent.Target].Position, lerp));
		Quaternion rotation = ((!NeedSetRotation) ? Quaternion.identity : Quaternion.Slerp(_startRotation, _saveStates[_cinematicCurrentEvent.Target].Rotation, lerp));
		SetPositionAndRotation(position, rotation);
	}

	private void RestorePoint()
	{
		if (_cinematicCurrentEvent == null || _cinematicCurrentEvent.Target == null || !_saveStates.ContainsKey(_cinematicCurrentEvent.Target))
		{
			EndAction();
			return;
		}
		_startPosition = _cinematicCurrentEvent.Target.transform.position;
		_startRotation = _cinematicCurrentEvent.Target.transform.rotation;
		_rigidBodyObjectToMove = _cinematicCurrentEvent.Target.GetComponent<Rigidbody>();
		_cinematicCurrentEvent.TypeEvent = TYPE_EVENT.RESTORE_POINT_MOVEMENT;
	}

	private void CheckAllScripts(bool enable)
	{
		if (_cinematicCurrentEvent == null || _cinematicCurrentEvent.Target == null)
		{
			EndAction();
			return;
		}
		MonoBehaviour[] components = _cinematicCurrentEvent.Target.GetComponents<MonoBehaviour>();
		for (int i = 0; i < components.Length; i++)
		{
			components[i].enabled = enable;
		}
		EndAction();
	}

	private void PrepareMovement()
	{
		if (_cinematicCurrentEvent == null || _cinematicCurrentEvent.Target == null || _cinematicCurrentEvent.EndPoint == null || (_cinematicCurrentEvent.TypeInitMovement == TYPE_INIT_MOVEMENT.START_AND_END && _cinematicCurrentEvent.StartPoint == null))
		{
			EndAction();
			return;
		}
		_rigidBodyObjectToMove = _cinematicCurrentEvent.Target.GetComponent<Rigidbody>();
		if (_cinematicCurrentEvent.TypeInitMovement == TYPE_INIT_MOVEMENT.START_AND_END)
		{
			_startPosition = _cinematicCurrentEvent.StartPoint.transform.position;
			_startRotation = _cinematicCurrentEvent.StartPoint.transform.rotation;
		}
		else
		{
			_startPosition = _cinematicCurrentEvent.Target.transform.position;
			_startRotation = _cinematicCurrentEvent.Target.transform.rotation;
		}
		SetPositionAndRotation(_startPosition, _startRotation);
		_state = STATE.IN_ACTION;
	}

	private void EndMovement(Vector3 position, Quaternion rotation)
	{
		_deltaTime = 0f;
		SetPositionAndRotation(position, rotation);
		_rigidBodyObjectToMove = null;
		EndAction();
	}

	private void UpdateMovement()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= _cinematicCurrentEvent.TimeAction)
		{
			EndMovement(_cinematicCurrentEvent.EndPoint.transform.position, _cinematicCurrentEvent.EndPoint.transform.rotation);
			return;
		}
		float lerp = GetLerp(_cinematicCurrentEvent.EaseType, _deltaTime, _cinematicCurrentEvent.TimeAction);
		Vector3 position = ((!NeedSetPosition) ? Vector3.zero : Vector3.Lerp(_startPosition, _cinematicCurrentEvent.EndPoint.transform.position, lerp));
		Quaternion rotation = ((!NeedSetRotation) ? Quaternion.identity : Quaternion.Slerp(_startRotation, _cinematicCurrentEvent.EndPoint.transform.rotation, lerp));
		SetPositionAndRotation(position, rotation);
	}

	private float GetLerp(EASE ease, float delta, float max)
	{
		float result = 0f;
		switch (ease)
		{
		case EASE.EASE_EXPONENTIAL:
			result = HelperEaseCurves.GetLerpExponential(delta, max);
			break;
		case EASE.EASE_IN:
			result = HelperEaseCurves.GetLerpEaseIn(delta, max);
			break;
		case EASE.EASE_IN_OUT:
			result = HelperEaseCurves.GetLerpEaseInOut(delta, max);
			break;
		case EASE.EASE_IN_OUT_SMOOTH:
			result = HelperEaseCurves.GetLerpSmootherInOut(delta, max);
			break;
		case EASE.EASE_OUT:
			result = HelperEaseCurves.GetLerpEaseOut(delta, max);
			break;
		case EASE.LINEAL:
			result = HelperEaseCurves.GetLerpLinear(delta, max);
			break;
		}
		return result;
	}

	private void UpdateAnimation()
	{
		if (_cinematicCurrentEvent == null)
		{
			EndAction();
			return;
		}
		if ((bool)_cinematicCurrentEvent.TargetAnimator)
		{
			switch (_cinematicCurrentEvent.TypeAnimation)
			{
			case TYPE_ANIMATION.BOOL:
				_cinematicCurrentEvent.TargetAnimator.SetBool(_cinematicCurrentEvent.AnimationToTrigger, _cinematicCurrentEvent.BoolValueAnimator);
				break;
			case TYPE_ANIMATION.FLOAT:
				_cinematicCurrentEvent.TargetAnimator.SetFloat(_cinematicCurrentEvent.AnimationToTrigger, _cinematicCurrentEvent.FloatValueAnimator);
				break;
			case TYPE_ANIMATION.INT:
				_cinematicCurrentEvent.TargetAnimator.SetInteger(_cinematicCurrentEvent.AnimationToTrigger, _cinematicCurrentEvent.IntValueAnimator);
				break;
			case TYPE_ANIMATION.TRIGGER:
				_cinematicCurrentEvent.TargetAnimator.SetTrigger(_cinematicCurrentEvent.AnimationToTrigger);
				break;
			}
		}
		EndAction();
	}

	private void DoFlash()
	{
		if (_cinematicCurrentEvent == null || GUIMain.Instance == null)
		{
			EndAction();
			return;
		}
		GUIMain.Instance.DoFlash();
		EndAction();
	}

	private void ShakeCamera()
	{
		if (_cinematicCurrentEvent == null)
		{
			EndAction();
			return;
		}
		CameraController.Instance.Shake(_cinematicCurrentEvent.TimeAction, kOffsetShake, false);
		EndAction();
	}

	private void EnableObject()
	{
		if (_cinematicCurrentEvent == null || !_cinematicCurrentEvent.Target)
		{
			EndAction();
			return;
		}
		_cinematicCurrentEvent.Target.SetActive(true);
		EndAction();
	}

	private void DisableObject()
	{
		if (_cinematicCurrentEvent == null || !_cinematicCurrentEvent.Target)
		{
			EndAction();
			return;
		}
		_cinematicCurrentEvent.Target.SetActive(false);
		EndAction();
	}

	private void DestroyObject()
	{
		if (_cinematicCurrentEvent == null || !_cinematicCurrentEvent.Target)
		{
			EndAction();
			return;
		}
		UnityEngine.Object.Destroy(_cinematicCurrentEvent.Target);
		EndAction();
	}

	private void InstantiateObject()
	{
		if (_cinematicCurrentEvent == null)
		{
			EndAction();
			return;
		}
		bool flag = _cinematicCurrentEvent.TypeSpawn == TYPE_SPAWN.INSTANTIATE && string.IsNullOrEmpty(_cinematicCurrentEvent.NamePrefabToInstantiate);
		if ((_cinematicCurrentEvent.TypeSpawn == TYPE_SPAWN.CLONE && _cinematicCurrentEvent.Target == null) || flag)
		{
			EndAction();
			return;
		}
		if (_cinematicCurrentEvent.TypeSpawn == TYPE_SPAWN.INSTANTIATE)
		{
			UnityEngine.Object.Instantiate(Resources.Load(_cinematicCurrentEvent.NamePrefabToInstantiate), _cinematicCurrentEvent.StartPoint.transform.position, _cinematicCurrentEvent.StartPoint.transform.rotation);
		}
		else
		{
			UnityEngine.Object.Instantiate(_cinematicCurrentEvent.Target, _cinematicCurrentEvent.StartPoint.transform.position, _cinematicCurrentEvent.StartPoint.transform.rotation);
		}
		EndAction();
	}

	private void WaitTime()
	{
		_delay += Time.deltaTime;
		if (_cinematicCurrentEvent == null || _delay >= _cinematicCurrentEvent.DelayInit)
		{
			_state = STATE.START_ACTION;
		}
	}

	private void FinishAction()
	{
		_eventId++;
		_state = STATE.NEXT_EVENT;
	}

	private void UpdateAction()
	{
		if (_cinematicCurrentEvent == null)
		{
			EndAction();
		}
		else if (_cinematicCurrentEvent.TypeEvent == TYPE_EVENT.MOVEMENT)
		{
			UpdateMovement();
		}
	}

	private void Finish()
	{
		SharedDataDragon.Instance.CanOpenPopUpPause = true;
		_finish = true;
		if (_endCallback != null)
		{
			_endCallback();
		}
		DisableCinematic();
		UnityEngine.Object.Destroy(this);
	}

	private void OnDestroy()
	{
		_saveStates.Clear();
	}

	private void StartCinematic()
	{
		SharedDataDragon.Instance.CanOpenPopUpPause = false;
		_state = STATE.NEXT_EVENT;
		_enter = true;
		EnableCinematic();
	}

	private void EnableCinematic()
	{
		if (IsMainCinematic)
		{
			if (CinematicMode)
			{
				GameController.instance.GuiMain.EnableKinematic();
			}
			if (DisableInputs)
			{
				GameController.instance.JoystickControllerRef.DeactivateCurrentJoystick();
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
			}
			UIController.Instance.ShowTopBlockScreen();
		}
	}

	private void DisableCinematic()
	{
		if (IsMainCinematic)
		{
			if (CinematicMode)
			{
				SharedDataDragon.Instance.CanOpenPopUpPause = true;
				GameController.instance.GuiMain.DisableKinematic();
			}
			if (DisableInputs)
			{
				GameController.instance.JoystickControllerRef.ActivateCurrentJoystick();
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
			}
			UIController.Instance.HideTopBlockScreen();
		}
	}
}
