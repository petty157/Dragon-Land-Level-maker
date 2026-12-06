using UnityEngine;

public class JoystickControlInput
{
	private string _axisXName;

	private string _axisYName;

	public JoystickControlInput(string axisXName, string axisYName)
	{
		_axisXName = axisXName;
		_axisYName = axisYName;
	}

	private float GetAxisX()
	{
		if (CFInput.GetAxis(_axisXName) != 0f)
		{
			return CFInput.GetAxis(_axisXName);
		}
		return cInput.GetAxis(_axisXName);
	}

	private float GetAxisY()
	{
		if (CFInput.GetAxis(_axisYName) != 0f)
		{
			return CFInput.GetAxis(_axisYName);
		}
		return cInput.GetAxis(_axisYName);
	}

	public bool Pressed()
	{
		return GetAxisX() != 0f || GetAxisY() != 0f;
	}

	public Vector2 GetVec()
	{
		return new Vector2(GetAxisX(), GetAxisY());
	}

	public float GetAngle()
	{
		float num = Vector2.Angle(Vector2.up, GetVec());
		if (Vector3.Cross(Vector2.up, GetVec()).z > 0f)
		{
			num = 360f - num;
		}
		return num;
	}
}
