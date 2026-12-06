using System.Collections.Generic;
using UnityEngine;

public class CircleButtonController : MonoBehaviour
{
	public Camera InterfaceCamera;

	private Dictionary<int, CircleButtonExtended> _fingerReferences;

	private void Start()
	{
		_fingerReferences = new Dictionary<int, CircleButtonExtended>();
	}

	private void Update()
	{
		ProcessTouches();
	}

	public void ResetButtons()
	{
		foreach (KeyValuePair<int, CircleButtonExtended> fingerReference in _fingerReferences)
		{
			fingerReference.Value.OnButtonInteraction(false);
		}
		_fingerReferences.Clear();
	}

	private void ProcessTouches()
	{
		Touch[] touches = Input.touches;
		Touch[] array = touches;
		for (int i = 0; i < array.Length; i++)
		{
			Touch touch = array[i];
			if (touch.phase == TouchPhase.Began)
			{
				CircleButtonExtended circleButtonExtended = ProcessTouchBegan(touch.position);
				if (circleButtonExtended != null)
				{
					circleButtonExtended.OnButtonInteraction(true);
					_fingerReferences[touch.fingerId] = circleButtonExtended;
				}
			}
			if (touch.phase == TouchPhase.Ended && _fingerReferences.ContainsKey(touch.fingerId) && _fingerReferences[touch.fingerId] != null)
			{
				_fingerReferences[touch.fingerId].OnButtonInteraction(false);
				_fingerReferences.Remove(touch.fingerId);
			}
		}
	}

	private CircleButtonExtended ProcessTouchBegan(Vector2 screenPosition)
	{
		float num = float.PositiveInfinity;
		CircleButtonExtended result = null;
		int layerMask = (1 << LayerMask.NameToLayer("JoystickGUI")) | (1 << LayerMask.NameToLayer("GUILevel7"));
		Ray ray = InterfaceCamera.ScreenPointToRay(screenPosition);
		Debug.DrawRay(ray.origin, ray.direction * 100f, Color.red, 1000f);
		RaycastHit[] array = Physics.RaycastAll(ray, 100f, layerMask);
		RaycastHit[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			RaycastHit raycastHit = array2[i];
			CircleButtonExtended component = raycastHit.collider.GetComponent<CircleButtonExtended>();
			if ((bool)component)
			{
				Vector3 position = raycastHit.collider.transform.position;
				Vector3 point = raycastHit.point;
				float num2 = Vector2.Distance(new Vector2(position.x, position.y), new Vector2(point.x, point.y)) - component.ButtonRadius;
				if (num2 < num)
				{
					num = num2;
					result = component;
				}
			}
		}
		return result;
	}
}
