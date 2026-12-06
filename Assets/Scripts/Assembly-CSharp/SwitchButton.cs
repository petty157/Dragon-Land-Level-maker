using System.Collections.Generic;
using UnityEngine;

public class SwitchButton : MonoBehaviour
{
	private enum PhaseSwitchMovement
	{
		NONE = 0,
		UP = 1,
		DOWN = 2
	}

	private const float kMaxTimeMovement = 0.3f;

	private const float kOffsetHeight = 0.075f;

	private float _deltaTime;

	private bool _pressed;

	private Collider ground;

	public List<EventDelegate> OnToggleDown;

	public List<EventDelegate> OnToggleUp;

	private PhaseSwitchMovement _phase;

	private Vector3 _startPosition = Vector3.zero;

	private Vector3 _endPosition = Vector3.zero;

	private void Start()
	{
		ground = base.transform.GetChild(0).GetComponent<Collider>();
		_startPosition = base.transform.GetChild(0).transform.position;
		_endPosition = _startPosition - Vector3.up * 0.075f;
	}

	private void FixedUpdate()
	{
		if (_phase == PhaseSwitchMovement.DOWN)
		{
			_deltaTime += Time.deltaTime;
			ground.GetComponent<Rigidbody>().MovePosition(Vector3.Lerp(_startPosition, _endPosition, _deltaTime / 0.3f));
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetComponent<CharacterController>().Move(Vector3.down * Time.deltaTime);
			if (_deltaTime > 0.3f)
			{
				_deltaTime = 0f;
				_phase = PhaseSwitchMovement.NONE;
			}
		}
		else if (_phase == PhaseSwitchMovement.UP)
		{
			_deltaTime += Time.deltaTime;
			ground.GetComponent<Rigidbody>().MovePosition(Vector3.Lerp(_endPosition, _startPosition, _deltaTime / 0.3f));
			if (_deltaTime > 0.3f)
			{
				_deltaTime = 0f;
				_phase = PhaseSwitchMovement.NONE;
			}
		}
	}

	public void OnTriggerEnterButton(Collider other)
	{
		_pressed = !_pressed;
		if (_pressed)
		{
			ground.GetComponent<Renderer>().material.mainTextureOffset = new Vector2(0.5f, 0f);
			EventDelegate.Execute(OnToggleDown);
		}
		else
		{
			ground.GetComponent<Renderer>().material.mainTextureOffset = Vector2.zero;
			EventDelegate.Execute(OnToggleUp);
		}
		_phase = PhaseSwitchMovement.DOWN;
	}

	public void OnTriggerExitButton(Collider other)
	{
		_phase = PhaseSwitchMovement.UP;
	}
}
