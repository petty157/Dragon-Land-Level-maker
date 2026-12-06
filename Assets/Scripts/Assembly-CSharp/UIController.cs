using System;
using System.Collections.Generic;
using UnityEngine;

public class UIController : MonoBehaviour
{
	private static UIController instance;

	private static bool isShuttingDown;

	public GameObject sceneParent;

	public GameObject popupParent;
	public GameObject PopupParentSafe
	{
		get
		{
			if (popupParent == null)
			{
				Transform t = transform.Find("PopupParent");
				if (t != null) popupParent = t.gameObject;
				else
				{
					popupParent = new GameObject("PopupParent");
					popupParent.transform.SetParent(this.transform, false);
				}
			}
			return popupParent;
		}
	}

	public GameObject SceneParentSafe
	{
		get
		{
			if (sceneParent == null)
			{
				Transform t = transform.Find("SceneParent");
				if (t != null) sceneParent = t.gameObject;
				else
				{
					sceneParent = new GameObject("SceneParent");
					sceneParent.transform.SetParent(this.transform, false);
				}
			}
			return sceneParent;
		}
	}

	public GameObject popupTouchBackground;

	public GameObject popupTouchBackgroundTop;

	public GameObject notificationObject;

	protected ScreenController _currentScreenController;

	protected Dictionary<int, ViewController> _createdViews = new Dictionary<int, ViewController>();

	protected Stack<POPUP_TYPE> _viewStack = new Stack<POPUP_TYPE>();

	private POPUP_TYPE _checkPoint;

	public ConnectivityIconController ConnectivityController;

	public static UIController Instance
	{
		get
		{
			if (isShuttingDown)
			{
				return null;
			}
			if (instance == null)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load("UIController") as GameObject);
				instance = gameObject.GetComponent<UIController>();
				if (Application.isPlaying)
					UnityEngine.Object.DontDestroyOnLoad(instance.gameObject);
			}
			return instance;
		}
	}

	public static bool IsValid
	{
		get
		{
			return instance != null && !isShuttingDown;
		}
	}

	public event LockCamera OnLockCamera;

	private void OnApplicationQuit()
	{
		isShuttingDown = true;
	}

	private void OnDestroy()
	{
		UnRegisterBackButton();
	}

	public ViewController GetTopView()
	{
		if (_createdViews.Count > 0)
		{
			return _createdViews[_createdViews.Count];
		}
		return null;
	}

	public void LockBackButton()
	{
		ProxyPadController.Instance.PadControlManager.LockPressed();
	}

	public void UnLockBackButton()
	{
		ProxyPadController.Instance.PadControlManager.UnlockPressed();
	}

	public void RegisterBackButtonToUIController()
	{
		LockBackButton();
		UnRegisterBackButton();
		ProxyPadController.Instance.PadControlManager.RegisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.BACK, CloseCurrentScreenController);
		UnLockBackButton();
	}

	public void RegisterBackButtonToSpecialUse(Action callbackAction, bool unlockBack = true)
	{
		LockBackButton();
		UnRegisterBackButton();
		ProxyPadController.Instance.PadControlManager.RegisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.BACK, callbackAction);
		if (unlockBack)
		{
			UnLockBackButton();
		}
	}

	public void UnRegisterBackButton()
	{
		ProxyPadController.Instance.PadControlManager.UnregisterSpecialEvent(IPadControlInputManager.TypeSpecialEventPad.BACK);
	}

	public ViewController Push(POPUP_TYPE aType, bool enableBlocScreen = true)
	{
		LockCamera(true);
		ViewController viewController = null;
		while (_viewStack.Count > 0 && !_createdViews.ContainsKey(_viewStack.Count))
		{
			_viewStack.Pop();
		}
		if (_viewStack.Count > 0)
		{
			_createdViews[_viewStack.Count].Show(false);
		}
		_viewStack.Push(aType);
		if (!_createdViews.ContainsKey(_viewStack.Count))
		{
			viewController = CreateViewController(aType);
			_createdViews.Add(_viewStack.Count, viewController);
		}
		EnableBlockScreen(enableBlocScreen);
		if (enableBlocScreen)
		{
			UnLockBackButton();
		}
		return viewController;
	}

	public ViewController PopAndPush(POPUP_TYPE aType)
	{
		Pop(true);
		return Push(aType);
	}

	protected virtual ViewController CreateViewController(POPUP_TYPE aType)
	{
		return null;
	}

	public void Pop(bool notShowNextPopup = false)
	{
		if (_viewStack.Count == 0)
		{
			return;
		}
		POPUP_TYPE pOPUP_TYPE = _viewStack.Pop();
		ViewController viewController = _createdViews[_viewStack.Count + 1];
		_createdViews.Remove(_viewStack.Count + 1);
		if (viewController != null)
		{
			viewController.Close();
		}
		if (_viewStack.Count == 0)
		{
			EnableBlockScreen(false);
			UnlockCamera(false);
			if (_currentScreenController != null)
			{
				_currentScreenController.PreActiveObjectReload();
				_currentScreenController.ReloadData();
			}
			UnLockBackButton();
		}
		else if (!notShowNextPopup)
		{
			if (!_createdViews.ContainsKey(_viewStack.Count))
			{
				Debug.LogError(string.Concat(pOPUP_TYPE, " should be in the dictionary! It has been removed or not pushed into it!"));
			}
			_createdViews[_viewStack.Count].ReloadData();
			_createdViews[_viewStack.Count].Show(true);
			if (_currentScreenController != null)
			{
				_currentScreenController.PreActiveObjectReload();
				_currentScreenController.ReloadData();
			}
			UnLockBackButton();
		}
	}

	public void PopUntil(POPUP_TYPE aType)
	{
		if (_viewStack.Count > 0)
		{
			do
			{
				if (_createdViews.ContainsKey(_viewStack.Count))
				{
					if (_createdViews[_viewStack.Count] != null)
					{
						_createdViews[_viewStack.Count].Close();
					}
					_createdViews.Remove(_viewStack.Count);
				}
			}
			while (_viewStack.Pop() != aType && _viewStack.Count > 0);
		}
		if (_viewStack.Count == 0)
		{
			EnableBlockScreen(false);
			UnlockCamera();
			if (_currentScreenController != null)
			{
				_currentScreenController.PreActiveObjectReload();
				_currentScreenController.ReloadData();
			}
			UnLockBackButton();
		}
		else
		{
			_createdViews[_viewStack.Count].ReloadData();
			_createdViews[_viewStack.Count].Show(true);
			if (_currentScreenController != null)
			{
				_currentScreenController.PreActiveObjectReload();
				_currentScreenController.ReloadData();
			}
			UnLockBackButton();
		}
	}

	public void SetInitialScreen(ScreenController screenController)
	{
		_currentScreenController = screenController;
	}

	public void PushScreen(ScreenController screenController)
	{
		ScreenController[] array = UnityEngine.Object.FindObjectsOfType<ScreenController>();
		ScreenController[] array2 = array;
		foreach (ScreenController screenController2 in array2)
		{
			if (!screenController.Equals(screenController2))
			{
				screenController2.Show(false);
			}
		}
		screenController.PreActiveObjectReload();
		screenController.Show(true);
		screenController.ReloadData();
		_currentScreenController = screenController;
		UnLockBackButton();
	}

	public void SetCheckPoint()
	{
		_checkPoint = _viewStack.Peek();
	}

	public void RemoveUntilCheckPoint()
	{
		PopUntil(_checkPoint);
	}

	public void ShowBlockScreen(bool isBlack = true)
	{
		if (popupTouchBackground != null)
		{
			popupTouchBackground.SetActive(true);
			if (popupTouchBackground.transform.childCount > 0)
			{
				UISprite sp = popupTouchBackground.transform.GetChild(0).GetComponent<UISprite>();
				if (sp != null) sp.enabled = isBlack;
			}
		}
	}

	public void HideBlockScreen()
	{
		if (popupTouchBackground != null)
		{
			if (popupTouchBackground.transform.childCount > 0)
			{
				UISprite sp = popupTouchBackground.transform.GetChild(0).GetComponent<UISprite>();
				if (sp != null) sp.enabled = true;
			}
			popupTouchBackground.SetActive(false);
		}
	}

	public void ShowTopBlockScreen()
	{
		if (popupTouchBackgroundTop != null)
		{
			popupTouchBackgroundTop.SetActive(true);
		}
	}

	public void HideTopBlockScreen()
	{
		if (popupTouchBackgroundTop != null)
		{
			popupTouchBackgroundTop.SetActive(false);
		}
	}

	public void EnableBlockScreen(bool enable, bool isBlack = true)
	{
		if (enable)
		{
			ShowBlockScreen(isBlack);
		}
		else
		{
			HideBlockScreen();
		}
	}

	public virtual bool ShowSpin(string text, int timeout = 0, Action timeoutAction = null)
	{
		return true;
	}

	public virtual void HideSpin()
	{
	}

	public virtual void CloseCurrentScreenController()
	{
	}

	public void LockCamera(bool disableCamera, bool resetPos = false)
	{
		if (this.OnLockCamera != null)
		{
			this.OnLockCamera(true, disableCamera, resetPos);
		}
	}

	public void UnlockCamera(bool resetPos = true)
	{
		if (this.OnLockCamera != null)
		{
			this.OnLockCamera(false, true, resetPos);
		}
	}

	private void OnLevelWasLoaded(int level)
	{
		PopUntil(POPUP_TYPE.BASE);
	}

	public bool ViewControllerExists(POPUP_TYPE aType)
	{
		return _viewStack.Contains(aType);
	}

	public bool HasViewControllersOpeneded()
	{
		return _viewStack.Count > 0;
	}

	public bool IsTopViewController(POPUP_TYPE popup)
	{
		return HasViewControllersOpeneded() && _viewStack.Peek() == popup;
	}

	public virtual void CheckPopupPriorities(Action callback)
	{
	}
}
