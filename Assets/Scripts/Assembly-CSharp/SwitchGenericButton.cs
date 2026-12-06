using DarkTonic.MasterAudio;
using UnityEngine;

public class SwitchGenericButton : MonoBehaviour
{
	private enum PhaseSwitchMovement
	{
		NONE = 0,
		UP = 1,
		DOWN = 2
	}

	public delegate STATE_SWITCH GetStateSwitchCallback();

	private const float kMaxTimeMovement = 0.3f;

	private const float kOffsetHeight = 0.075f;

	private float _deltaTime;

	public GameObject ground;

	public SwitchGenericButtonTrigger SwitchTrigger;

	public GenericTrapAction TrapAction;

	private PhaseSwitchMovement _phase;

	private Vector3 _startPosition = Vector3.zero;

	private Vector3 _endPosition = Vector3.zero;

	private Material _renderMaterial;

	private STATE_SWITCH _stateSwitch = STATE_SWITCH.OFF;

	private void Start()
	{
		if (ground != null)
		{
			_startPosition = ground.transform.position;
			_endPosition = _startPosition - Vector3.up * 0.075f;
			SwitchTrigger.CalbackEnter = PressButton;
			SwitchTrigger.CallbackRelease = ReleaseButton;
			Renderer component = ground.GetComponent<Renderer>();
			if (component != null && component.material != null)
			{
				_renderMaterial = component.material;
			}
		}
		if ((bool)IGameController.IGCInstance)
		{
			IGameController.IGCInstance.AddSwitchButton(this);
		}
		if (TrapAction != null)
		{
			TrapAction.SetCallbackStateSwitch(GetStateSwitch);
		}
	}

	private void OnEnable()
	{
		if ((bool)IGameController.IGCInstance)
		{
			IGameController.IGCInstance.AddSwitchButton(this);
		}
	}

	private void OnDisable()
	{
		if ((bool)IGameController.IGCInstance)
		{
			IGameController.IGCInstance.RemoveSwitchButton(this);
		}
	}

	private void Update()
	{
		if (_phase == PhaseSwitchMovement.DOWN && (bool)ground)
		{
			_deltaTime += Time.deltaTime;
			ground.transform.position = Vector3.Lerp(_startPosition, _endPosition, _deltaTime / 0.3f);
			if (_deltaTime > 0.3f)
			{
				_deltaTime = 0f;
				_phase = PhaseSwitchMovement.NONE;
			}
		}
		else if (_phase == PhaseSwitchMovement.UP && (bool)ground)
		{
			_deltaTime += Time.deltaTime;
			ground.transform.position = Vector3.Lerp(_endPosition, _startPosition, _deltaTime / 0.3f);
			if (_deltaTime > 0.3f)
			{
				_deltaTime = 0f;
				_phase = PhaseSwitchMovement.NONE;
			}
		}
	}

	private STATE_SWITCH GetStateSwitch()
	{
		return _stateSwitch;
	}

	private void PressButton()
	{
		MasterAudio.PlaySoundAndForget("GPEButtonSpikes");
		if (_renderMaterial != null)
		{
			_renderMaterial.mainTextureOffset = Vector2.right * 0.5f;
		}
		_stateSwitch = STATE_SWITCH.ON;
		TrapAction.Execute(_stateSwitch);
	}

	private void ReleaseButton()
	{
		if (_renderMaterial != null)
		{
			_renderMaterial.mainTextureOffset = Vector2.zero;
		}
		_stateSwitch = STATE_SWITCH.OFF;
		TrapAction.Execute(_stateSwitch);
	}

	public void CheckEnemyInButton(GameObject enemy)
	{
		SwitchTrigger.CheckDeathEnemies(enemy);
	}
}
