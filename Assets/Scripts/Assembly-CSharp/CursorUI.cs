using UnityEngine;

public class CursorUI : MonoBehaviour
{
	private static readonly float Kcursor = 6.2f;

	[HideInInspector]
	public IPadNavigationUI padNavUI;

	[HideInInspector]
	public bool CursorEnabled;

	private float _rotation;

	private void Update()
	{
		if ((bool)padNavUI && (bool)padNavUI.focusObject)
		{
			float num = ((!(GameController.instance != null)) ? Time.deltaTime : Time.fixedDeltaTime);
			base.transform.position = Vector3.Lerp(base.transform.position, padNavUI.focusObject.transform.position, num * Kcursor);
			Vector3 eulerAngles = base.transform.rotation.eulerAngles;
			Vector3 b = eulerAngles;
			b.z = _rotation;
			eulerAngles = Vector3.Lerp(eulerAngles, b, num * Kcursor);
			base.transform.rotation = Quaternion.Euler(eulerAngles);
		}
	}

	public void CheckEnabledCursor()
	{
		if (!ProxyPadController.Instance.PadControlManager.GamePadIsConnected() && (CursorEnabled || base.gameObject.activeSelf))
		{
			CursorEnabled = false;
			base.gameObject.SetActive(false);
		}
		else if (base.gameObject.activeSelf != CursorEnabled)
		{
			base.gameObject.SetActive(CursorEnabled);
		}
	}

	public void EnableArrow(bool enabled, Transform focus)
	{
		if (CursorEnabled != enabled)
		{
			CursorEnabled = enabled;
			if (enabled)
			{
				base.transform.position = focus.position;
			}
		}
	}

	public void SetRotation(float rotation, UIButton b)
	{
		UIPanel componentInParent = GetComponentInParent<UIPanel>();
		if ((bool)componentInParent)
		{
			int layer = b.gameObject.layer;
			if (LayerMask.LayerToName(layer) == "JoystickGUI" || LayerMask.LayerToName(layer) == "GUILevel2")
			{
				layer = LayerMask.NameToLayer("GUILevel9");
			}
			componentInParent.transform.ChangeLayerAndChildrens(layer);
			componentInParent.depth = 400;
		}
		_rotation = rotation;
	}
}
