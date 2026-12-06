using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class GenericButton : MonoBehaviour
{
	private enum STATE
	{
		NONE = 0,
		GO = 1,
		WAIT = 2,
		RETROCESS = 3
	}

	private const float kTimeActivate = 1f;

	private const float kTimeWait = 1f;

	private float _deltaTime;

	private int _activatedElements;

	private STATE _state;

	public GameObject DummyCamera;

	public Renderer ground;

	public List<BaseActionTriggered> ObjectsToThrowEvents = new List<BaseActionTriggered>();

	private Material _renderMaterial;

	private Vector3 _startPosition = Vector3.zero;

	private Quaternion _startRotation = Quaternion.identity;

	private MoonBoss.AllEventsThrownCallback _callbackAllEventsThrown;

	private MoonBoss.CancelActionsBehaviour _callbackCancelActions;

	private void Start()
	{
		if (ground != null && ground.material != null)
		{
			_renderMaterial = ground.material;
			ReleaseButton();
		}
		for (int i = 0; i < ObjectsToThrowEvents.Count; i++)
		{
			if (ObjectsToThrowEvents[i] != null)
			{
				ObjectsToThrowEvents[i].AddCallbackStateButton(ActivateElement);
			}
		}
	}

	public void SetCallbackAllEventThrown(MoonBoss.AllEventsThrownCallback callback, MoonBoss.CancelActionsBehaviour callbackCancelActions)
	{
		_callbackAllEventsThrown = callback;
		_callbackCancelActions = callbackCancelActions;
	}

	private void Update()
	{
		UpdateState();
	}

	private void UpdateState()
	{
		switch (_state)
		{
		case STATE.GO:
			UpdateMovement(true);
			break;
		case STATE.WAIT:
			UpdateWait();
			break;
		case STATE.RETROCESS:
			UpdateMovement(false);
			break;
		}
	}

	private void UpdateWait()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime >= 1f)
		{
			_state = STATE.RETROCESS;
			_deltaTime = 0f;
		}
	}

	private void UpdateMovement(bool isGoing)
	{
		_deltaTime += Time.deltaTime;
		float num = HelperEaseCurves.GetLerpEaseInOut(_deltaTime, 1f);
		if (!isGoing)
		{
			num = 1f - num;
		}
		CameraController.Instance.transform.position = Vector3.Lerp(_startPosition, DummyCamera.transform.position, num);
		CameraController.Instance.transform.rotation = Quaternion.Slerp(_startRotation, DummyCamera.transform.rotation, num);
		if (_deltaTime >= 1f)
		{
			if (isGoing)
			{
				_state = STATE.WAIT;
			}
			else
			{
				_state = STATE.NONE;
				CameraController.Instance.EnabledCamera();
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonCollisionController.InfiniteInmune(false);
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonInputsController.IgnoreInput = false;
				UIController.Instance.HideTopBlockScreen();
				SharedDataDragon.Instance.CanOpenPopUpPause = true;
			}
			_deltaTime = 0f;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!other.CompareTag("Player") && !other.CompareTag("Enemy"))
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < ObjectsToThrowEvents.Count; i++)
		{
			if (ObjectsToThrowEvents[i] != null && ObjectsToThrowEvents[i].ThrowEvent())
			{
				num++;
			}
		}
		if (num > 0)
		{
			DeactivateElement();
			if (DummyCamera != null)
			{
				_startPosition = CameraController.Instance.transform.position;
				_startRotation = CameraController.Instance.transform.rotation;
				CameraController.Instance.DisableCamera();
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonCollisionController.InfiniteInmune(true);
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonInputsController.IgnoreInput = true;
				UIController.Instance.ShowTopBlockScreen();
				SharedDataDragon.Instance.CanOpenPopUpPause = false;
				_state = STATE.GO;
			}
			if (_callbackCancelActions != null)
			{
				_callbackCancelActions();
			}
		}
		if (_callbackAllEventsThrown != null)
		{
			_callbackAllEventsThrown(ObjectsToThrowEvents.Count == num);
		}
	}

	private void ActivateElement()
	{
		_activatedElements++;
		if (_activatedElements >= ObjectsToThrowEvents.Count)
		{
			PressButton();
		}
		else
		{
			PressIncompleteButton();
		}
	}

	private void DeactivateElement()
	{
		MasterAudio.PlaySoundAndForget("GPEButtonSpikes");
		_activatedElements = 0;
		ReleaseButton();
	}

	private void PressButton()
	{
		if (_renderMaterial != null)
		{
			_renderMaterial.mainTextureOffset = Vector2.zero;
		}
	}

	private void PressIncompleteButton()
	{
		if (_renderMaterial != null)
		{
			_renderMaterial.mainTextureOffset = Vector2.right * 0.5f;
		}
	}

	private void ReleaseButton()
	{
		if (_renderMaterial != null)
		{
			_renderMaterial.mainTextureOffset = Vector2.right * 0.25f;
		}
	}
}
