using UnityEngine;

public class CoordsHudOverlay : MonoBehaviour
{
	private static CoordsHudOverlay _inst;

	public static bool ShowCoords;

	private GUIStyle _style;

	private Texture2D _bg;

	public static void Toggle()
	{
		ShowCoords = !ShowCoords;
	}

	private void Awake()
	{
		if (!(_inst == null))
		{
			Object.Destroy(this);
		}
		else
		{
			_inst = this;
		}
	}

	private void OnGUI()
	{
		if (!ShowCoords)
		{
			return;
		}
		if (_style == null)
		{
			_bg = new Texture2D(1, 1);
			_bg.SetPixel(0, 0, new Color(0f, 0f, 0f, 1f));
			_bg.Apply();
			_style = new GUIStyle();
			_style.fontSize = 24;
			_style.padding = new RectOffset(12, 12, 10, 10);
			GUIStyleState normal = _style.normal;
			normal.background = _bg;
			normal.textColor = new Color(1f, 1f, 0f, 1f);
		}
		GUI.depth = -1000;
		GUI.color = new Color(1f, 1f, 1f, 1f);
		string text = "X: ?\nY: ?\nZ: ?";
		if (IGameController.IGCInstance != null)
		{
			ProxyPlayer playerControllerProxyRef = IGameController.IGCInstance.PlayerControllerProxyRef;
			if (playerControllerProxyRef != null && playerControllerProxyRef.IsValidDragon())
			{
				DragonCharacterController dragon = playerControllerProxyRef.GetDragon();
				Vector3 position = dragon.transform.position;
				text = string.Format("X: {0:F1}\nY: {1:F1}\nZ: {2:F1}", position.x, position.y, position.z);
			}
		}
		GUI.Label(new Rect(16f, 260f, 280f, 140f), text, _style);
	}
}
