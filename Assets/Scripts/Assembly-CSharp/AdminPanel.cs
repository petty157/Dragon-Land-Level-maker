using System.Collections;
using SocialPoint.Utils;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AdminPanel : MonoBehaviour
{
	public GeneralSharing generalSharing;

	public GameObject background;

	public GameObject buttonCleanCache;

	private bool _active;

	private Vector2 _consoleSize;

	private Vector2 _adminPanelScroll = Vector2.zero;

	private Vector3 _lastPosition = Vector3.zero;

	private Rect _consoleRect;

	private IDebugPanel _currentPanel;

	private DebugMainPanel _mainPanel;

	private void Start()
	{
		_consoleSize = new Vector2(640f, 640f * ((float)Screen.height / (float)Screen.width));
		_consoleRect = new Rect(0f, 0f, 300f, 300f);
		_mainPanel = new DebugMainPanel(this, null);
		_mainPanel.Start();
		SetCurrentPanel(_mainPanel);
	}

	public void CleanCache()
	{
		if (!Caching.CleanCache())
		{
			Debug.Log("Clean failed");
		}
		else
		{
			Debug.Log("Clean success");
		}
	}

	public void SetCurrentPanel(IDebugPanel panel)
	{
		if (_currentPanel != null)
		{
			_currentPanel.OnDisable();
		}
		panel.OnEnable();
		_currentPanel = panel;
		ResetScroll();
	}

	private void ResetScroll()
	{
		_adminPanelScroll = Vector2.zero;
	}

	private void OnLevelWasLoaded(int level)
	{
		_active = false;
		if (buttonCleanCache != null && buttonCleanCache.activeSelf && UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex > 1)
		{
			buttonCleanCache.SetActive(false);
		}
		if (_mainPanel != null)
		{
			_mainPanel.OnLevelWasLoaded();
		}
		SetBackgroundActive();
	}

	private void OnDestroy()
	{
		if (_mainPanel != null)
		{
			_mainPanel.OnDestroy();
		}
	}

	public void AdminButtonPressed()
	{
		_active = !_active;
		SetBackgroundActive();
	}

	public void CloseAdminPanel()
	{
		_active = false;
		SetBackgroundActive();
	}

	private void SetBackgroundActive()
	{
		if (background != null)
		{
			background.SetActive(_active);
		}
	}

	private void Back()
	{
		if (_currentPanel != null)
		{
			_currentPanel.Back();
		}
	}

	private void OnDisable()
	{
		if (_mainPanel != null)
		{
			_mainPanel.OnDisable();
		}
	}

	private void Update()
	{
		if (_currentPanel != null)
		{
			_currentPanel.Update();
		}
		Scroll();
	}

	private void Scroll()
	{
		if (_active)
		{
			ScrollMobile();
		}
	}

	private void ScrollMobile()
	{
		if (Input.touchCount == 1)
		{
			Touch touch = Input.GetTouch(0);
			if (touch.phase != TouchPhase.Moved)
			{
				_lastPosition = touch.position;
			}
			else if (touch.phase == TouchPhase.Moved)
			{
				Vector3 vector = new Vector3(touch.position.x, touch.position.y, 0f);
				Vector3 vector2 = vector - _lastPosition;
				_adminPanelScroll -= new Vector2(vector2.x, vector2.y);
				_lastPosition = vector;
			}
		}
	}

	private void ScrollEditor()
	{
		if (Input.GetMouseButtonDown(0))
		{
			_lastPosition = Input.mousePosition;
		}
		if (Input.GetMouseButton(0))
		{
			Vector3 vector = Input.mousePosition - _lastPosition;
			_lastPosition = Input.mousePosition;
			_adminPanelScroll -= new Vector2(vector.x, vector.y);
		}
	}

	private void OnGUI()
	{
		Vector3 s = new Vector3((float)Screen.width / 640f, (float)Screen.width / 640f, 1f);
		GUI.matrix = Matrix4x4.TRS(new Vector3(s.x, s.y, 0f), Quaternion.identity, s);
		if (_active)
		{
			_consoleRect = GUILayout.Window(50, _consoleRect, RenderWindow, "Admin Panel", GUILayout.Width(0f), GUILayout.Height(0f));
		}
	}

	private void RenderWindow(int id)
	{
		GUILayout.BeginHorizontal();
		if (GUILayout.Button("Back"))
		{
			Back();
		}
		GUILayout.EndHorizontal();
		if (_currentPanel != null && _currentPanel.RequiresScrollView())
		{
			_adminPanelScroll = GUILayout.BeginScrollView(_adminPanelScroll, GUILayout.Width(_consoleSize.x - 24f), GUILayout.Height(_consoleSize.y - 64f));
			_currentPanel.OnGUI();
			GUILayout.EndScrollView();
		}
		else
		{
			_currentPanel.OnGUI();
		}
	}

	public void RestartApp(float timeOffset)
	{
		StartCoroutine(RestartAppAfterTimeOffset(timeOffset));
	}

	private IEnumerator RestartAppAfterTimeOffset(float timeOffset)
	{
		yield return StartCoroutine(CoroutineUtils.WaitForRealSeconds(timeOffset));
		ServiceLocator.Instance.RestartApp();
	}
}
