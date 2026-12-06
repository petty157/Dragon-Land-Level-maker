using UnityEngine;

public class ProxyPadController : MonoBehaviour
{
	public CursorUI cursor;
	public HighlightButtonController highlightController;
	private IPadControlInputManager _ipCI;
	private IPadNavigationUI _ipUI;
	private static ProxyPadController _instance;

	public IPadControlInputManager PadControlManager
	{
		get
		{
			if (_ipCI == null)
			{
				_ipCI = base.gameObject.GetComponent<AndroidPadInputController>();
				if (_ipCI == null)
				{
					_ipCI = base.gameObject.AddComponent<AndroidPadInputController>();
				}
			}
			return _ipCI;
		}
	}

	public IPadNavigationUI PadNavigation
	{
		get
		{
			if (_ipUI == null)
			{
				_ipUI = base.gameObject.GetComponent<MockPadNavigationUI>();
				if (_ipUI == null)
				{
					_ipUI = base.gameObject.AddComponent<MockPadNavigationUI>();
				}
			}
			return _ipUI;
		}
	}

	public static ProxyPadController Instance
	{
		get
		{
			if (_instance == null)
			{
				ProxyPadController found = Object.FindObjectOfType<ProxyPadController>();
				if (found != null)
				{
					_instance = found;
				}
				else
				{
					GameObject go = new GameObject("ProxyPadController_AutoFallback");
					_instance = go.AddComponent<ProxyPadController>();
					Object.DontDestroyOnLoad(go);
				}
			}
			return _instance;
		}
	}

	private void Awake()
	{
		_instance = this;
		if (_ipCI == null)
		{
			_ipCI = base.gameObject.AddComponent<AndroidPadInputController>();
		}
		if (_ipUI == null)
		{
			_ipUI = base.gameObject.AddComponent<MockPadNavigationUI>();
		}
		_ipUI.cursor = cursor;
		_ipUI.highlightController = highlightController;
		Object.DontDestroyOnLoad(base.gameObject);
	}
}
