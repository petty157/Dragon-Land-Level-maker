using UnityEngine;

public class GenericTrapAction : MonoBehaviour
{
	protected SwitchGenericButton.GetStateSwitchCallback _getSwitchState;

	public virtual void Execute(STATE_SWITCH stateSwitch)
	{
	}

	public void SetCallbackStateSwitch(SwitchGenericButton.GetStateSwitchCallback _callback)
	{
		_getSwitchState = _callback;
	}
}
