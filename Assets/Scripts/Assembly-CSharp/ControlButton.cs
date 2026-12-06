using UnityEngine;

public class ControlButton : MonoBehaviour
{
	private bool _pressed;

	private void OnPress(bool isDown)
	{
		if (!_pressed && isDown)
		{
			TouchDown();
		}
		_pressed = isDown;
	}

	public virtual void TouchDown()
	{
	}

	public bool isPressed()
	{
		return _pressed;
	}
}
