using System.Collections.Generic;
using UnityEngine;

public class IOSPadNavigationUI : IPadNavigationUI
{
	private static readonly float kTimeToPress = 0.3f;

	private static readonly float kDeadZone = 0.2f;

	private GameObject _focusObjectScrollView;

	private GameObject _focusObjectNodeMap;

	private Stack<GameObject> _previousState = new Stack<GameObject>();

	private Stack<string> _previousScreen = new Stack<string>();

	private GameObject _previousStateGeneralScreen;

	private bool _lockPress;

	private bool _lockMove;

	private bool _canPress = true;

	private float _timeDelta;

	private string _currentScreen = KScreenNavigationUI.kSelectModeGame;

	private IPadControlInputManager controlInput;

	private void Awake()
	{
	}

	private void Start()
	{
		cursor.padNavUI = this;
		controlInput = ProxyPadController.Instance.PadControlManager;
		controlInput.RegisterEventPadConnected(ConnectPad);
		controlInput.RegisterEventPadDisconnected(DisconnectPad);
	}

	private void Update()
	{
		cursor.CheckEnabledCursor();
		highlightController.CheckIsConnectedGamePad();
		if (ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
		{
			CheckMovements();
		}
	}

	private void CheckMovements()
	{
		if (!_canPress)
		{
			_timeDelta += ((!(GameController.instance != null)) ? Time.deltaTime : Time.fixedDeltaTime);
			if (_timeDelta >= kTimeToPress)
			{
				_timeDelta = 0f;
				_canPress = true;
			}
		}
		if (focusObject == null || !_canPress)
		{
			return;
		}
		Vector2 joystickValue = controlInput.GetJoystickValue(controlInput.GetJoystickName());
		if (joystickValue.y > kDeadZone)
		{
			UIKeyNavigationCustom component = focusObject.GetComponent<UIKeyNavigationCustom>();
			if ((bool)component && !_lockMove)
			{
				ChangeFocus(component.up, PressTypeButton.UP);
			}
		}
		else if (joystickValue.y < 0f - kDeadZone)
		{
			UIKeyNavigationCustom component2 = focusObject.GetComponent<UIKeyNavigationCustom>();
			if ((bool)component2 && !_lockMove)
			{
				ChangeFocus(component2.down, PressTypeButton.DOWN);
			}
		}
		else if (joystickValue.x < 0f - kDeadZone)
		{
			UIKeyNavigationCustom component3 = focusObject.GetComponent<UIKeyNavigationCustom>();
			if ((bool)component3 && !_lockMove)
			{
				ChangeFocus(component3.left, PressTypeButton.LEFT);
			}
		}
		else if (joystickValue.x > kDeadZone)
		{
			UIKeyNavigationCustom component4 = focusObject.GetComponent<UIKeyNavigationCustom>();
			if ((bool)component4 && !_lockMove)
			{
				ChangeFocus(component4.right, PressTypeButton.RIGHT);
			}
		}
		if (!controlInput.ButtonJustPressed(IPadControlInputManager.kGamePadSubmit) || !(focusObject != null) || _lockPress)
		{
			return;
		}
		UIButton component5 = focusObject.GetComponent<UIButton>();
		if (!component5)
		{
			return;
		}
		ApplyPress();
		NavigationUIData navigationUIData = GameData.Instance.GetNavigationUIData(_currentScreen, component5.name);
		if (navigationUIData != null)
		{
			if (navigationUIData.TypeButton == TypeButtonNavigationEnum.SCROLL || navigationUIData.TypeButton == TypeButtonNavigationEnum.NODE)
			{
				component5.OnClickGamePad();
			}
			else
			{
				component5.OnPressGamePad();
			}
		}
		else if (component5.onPress.Count > 0)
		{
			component5.OnPressGamePad();
		}
		else
		{
			component5.OnClickGamePad();
		}
	}

	public override void LockPress()
	{
		_lockPress = true;
	}

	public override void UnlockPress()
	{
		_lockPress = false;
	}

	public override void LockMovement()
	{
		_lockMove = true;
	}

	public override void UnlockMovement()
	{
		_lockMove = false;
	}

	private void ApplyPress()
	{
		_canPress = false;
	}

	public override void FocusForTutorial(GameObject butGO)
	{
		UIButton component = butGO.GetComponent<UIButton>();
		if ((bool)component)
		{
			UIKeyNavigationCustom component2 = component.GetComponent<UIKeyNavigationCustom>();
			if ((bool)component2)
			{
				focusObject = butGO;
				component2.down = (component2.left = (component2.right = (component2.up = string.Empty)));
				Focus(component);
				DisableFocus();
			}
		}
	}

	private void ChangeFocus(string nextFocus, PressTypeButton typeButtonPress)
	{
		ApplyPress();
		NavigationUIData navigationUIData = GameData.Instance.GetNavigationUIData(_currentScreen, focusObject.name);
		if (nextFocus != string.Empty)
		{
			NavigationUIData navigationUIData2 = GameData.Instance.GetNavigationUIData(_currentScreen, nextFocus);
			UpdateNextFocus(navigationUIData, navigationUIData2, nextFocus);
			return;
		}
		NavigationUIData navigationUIData3 = GameData.Instance.GetNavigationUIData(KScreenNavigationUI.kGeneralElements, focusObject.name, true);
		if (navigationUIData3 != null)
		{
			switch (typeButtonPress)
			{
			case PressTypeButton.DOWN:
				UpdateGeneralButton(navigationUIData3, navigationUIData3.DownButton);
				break;
			case PressTypeButton.LEFT:
				UpdateGeneralButton(navigationUIData3, navigationUIData3.LeftButton);
				break;
			case PressTypeButton.RIGHT:
				UpdateGeneralButton(navigationUIData3, navigationUIData3.RightButton);
				break;
			case PressTypeButton.UP:
				UpdateGeneralButton(navigationUIData3, navigationUIData3.UpButton);
				break;
			}
		}
	}

	private void UpdateNextFocus(NavigationUIData nD, NavigationUIData nDNew, string nextFocus)
	{
		GameObject focusObjectScrollView = focusObject;
		if (nD != null && nDNew != null && NavigationDataHelper.IsScrollButton(nDNew.TypeButton) && (bool)_focusObjectScrollView && NavigationDataHelper.IsStaticButton(nD.TypeButton))
		{
			focusObject = _focusObjectScrollView;
			_focusObjectScrollView = null;
		}
		else if (nD != null && nDNew != null && NavigationDataHelper.IsNodeButton(nDNew.TypeButton) && (bool)_focusObjectNodeMap && NavigationDataHelper.IsStaticButton(nD.TypeButton))
		{
			focusObject = _focusObjectNodeMap;
		}
		else
		{
			GameObject gameObject = GameObject.Find(nextFocus);
			if (gameObject != null)
			{
				focusObject = gameObject;
			}
			else if (_previousStateGeneralScreen != null)
			{
				focusObject = _previousStateGeneralScreen;
				Focus(focusObject.GetComponent<UIButton>());
				_previousStateGeneralScreen = null;
			}
		}
		if (nD != null && nDNew != null && NavigationDataHelper.IsScrollButton(nD.TypeButton))
		{
			_focusObjectScrollView = focusObjectScrollView;
		}
		if (focusObject != null)
		{
			Focus(focusObject.GetComponent<UIButton>());
		}
	}

	private void UpdateGeneralButton(NavigationUIData nD, string nextFocus)
	{
		if (nextFocus != string.Empty)
		{
			NavigationUIData navigationUIData = GameData.Instance.GetNavigationUIData(KScreenNavigationUI.kGeneralElements, nextFocus);
			GameObject previousStateGeneralScreen = focusObject;
			UpdateNextFocus(nD, navigationUIData, nextFocus);
			_previousStateGeneralScreen = previousStateGeneralScreen;
		}
		else if (_previousStateGeneralScreen != null)
		{
			focusObject = _previousStateGeneralScreen;
			Focus(focusObject.GetComponent<UIButton>());
			_previousStateGeneralScreen = null;
		}
	}

	public override void Focus(UIButton button)
	{
		NavigationUIData navigationUIData = GameData.Instance.GetNavigationUIData(_currentScreen, button.name);
		if (navigationUIData != null)
		{
			highlightController.ReloadHightLight(navigationUIData.TypeHighlight, button, navigationUIData.ScaleFactorHighlight);
			if (NavigationDataHelper.IsScrollButton(navigationUIData.TypeButton) && (bool)button.GetComponentInParent<UICenterOnChild>())
			{
				button.GetComponentInParent<UICenterOnChild>().CenterOnDragonLandMenu(button.transform, true);
				if (navigationUIData.ScrollViewOffset != 0f)
				{
					Vector3 position = button.GetComponentInParent<UIScrollView>().transform.position;
					position.x = navigationUIData.ScrollViewOffset;
					SpringPanel.Begin(button.GetComponentInParent<UIScrollView>().gameObject, position, 6f);
				}
			}
			cursor.EnableArrow(true, button.transform);
			cursor.SetRotation(navigationUIData.RotationArrow, button);
			return;
		}
		NavigationUIData navigationUIData2 = GameData.Instance.GetNavigationUIData(KScreenNavigationUI.kGeneralElements, button.name, true);
		if (navigationUIData2 == null)
		{
			return;
		}
		if (button.GetComponentInParent<UICenterOnChild>() != null)
		{
			button.GetComponentInParent<UICenterOnChild>().CenterOnDragonLandMenu(button.transform, true);
			if (navigationUIData2.ScrollViewOffset != 0f)
			{
				Vector3 localPosition = button.GetComponentInParent<UIScrollView>().transform.localPosition;
				localPosition.x = navigationUIData2.ScrollViewOffset;
				SpringPanel.Begin(button.GetComponentInParent<UIScrollView>().gameObject, localPosition, 6f);
			}
		}
		highlightController.ReloadHightLight(navigationUIData2.TypeHighlight, button, navigationUIData2.ScaleFactorHighlight);
		cursor.EnableArrow(true, button.transform);
		cursor.SetRotation(navigationUIData2.RotationArrow, button);
	}

	public override void SetDragonFocus(GameObject focus)
	{
		_focusObjectNodeMap = focus;
	}

	private void ReloadNavigationPopUp(string nameScreen)
	{
		_currentScreen = nameScreen;
		UIButton[] array = Object.FindObjectsOfType<UIButton>();
		UIButton[] array2 = array;
		foreach (UIButton uIButton in array2)
		{
			NavigationUIData navigationUIData = GameData.Instance.GetNavigationUIData(_currentScreen, uIButton.name);
			if (navigationUIData != null && !uIButton.GetComponent<UIKeyNavigationCustom>())
			{
				ReloadButton(uIButton, navigationUIData);
			}
			else if (navigationUIData != null && navigationUIData.FirstClick)
			{
				highlightController.ReloadHightLight(navigationUIData.TypeHighlight, uIButton, navigationUIData.ScaleFactorHighlight);
				focusObject = uIButton.gameObject;
				cursor.EnableArrow(true, uIButton.transform);
				cursor.SetRotation(navigationUIData.RotationArrow, uIButton);
			}
		}
	}

	public override void AddCustomNavigationButton(string nameButton)
	{
		NavigationUIData navigationUIData = GameData.Instance.GetNavigationUIData(KScreenNavigationUI.kGeneralElements, nameButton);
		GameObject gameObject = GameObject.Find(nameButton);
		if (gameObject != null && navigationUIData != null)
		{
			UIButton component = gameObject.GetComponent<UIButton>();
			if ((bool)component)
			{
				UIKeyNavigationCustom uIKeyNavigationCustom = component.gameObject.AddComponent<UIKeyNavigationCustom>();
				uIKeyNavigationCustom.up = navigationUIData.UpButton;
				uIKeyNavigationCustom.left = navigationUIData.LeftButton;
				uIKeyNavigationCustom.right = navigationUIData.RightButton;
				uIKeyNavigationCustom.down = navigationUIData.DownButton;
			}
		}
	}

	public override void LoadDefaultConfig()
	{
		_previousStateGeneralScreen = null;
	}

	public override void LoadElementInScrollView(UIButton button, string next, string previous, bool isVertical, bool focusable)
	{
		if ((bool)button.gameObject.GetComponent<UIKeyNavigationCustom>())
		{
			return;
		}
		UIKeyNavigationCustom uIKeyNavigationCustom = button.gameObject.AddComponent<UIKeyNavigationCustom>();
		if (isVertical)
		{
			if (previous != string.Empty)
			{
				uIKeyNavigationCustom.up = previous;
			}
			if (next != string.Empty)
			{
				uIKeyNavigationCustom.down = next;
			}
		}
		else
		{
			if (previous != string.Empty)
			{
				uIKeyNavigationCustom.left = previous;
			}
			if (next != string.Empty)
			{
				uIKeyNavigationCustom.right = next;
			}
		}
		if (focusable)
		{
			NavigationUIData navigationUIData = GameData.Instance.GetNavigationUIData(KScreenNavigationUI.kGeneralElements, button.name);
			if (navigationUIData != null)
			{
				highlightController.ReloadHightLight(navigationUIData.TypeHighlight, button, navigationUIData.ScaleFactorHighlight);
				cursor.EnableArrow(true, button.transform);
				cursor.SetRotation(navigationUIData.RotationArrow, button);
				focusObject = button.gameObject;
			}
			else
			{
				highlightController.ReloadHightLight(TypeHightLightEnum.MEDIUM_BUTTON, button, 1f);
				focusObject = button.gameObject;
				cursor.EnableArrow(true, button.transform);
				cursor.SetRotation(45f, button);
			}
		}
	}

	public override void ForceFocusButton(string button)
	{
		GameObject gameObject = GameObject.Find(button);
		if (gameObject != null)
		{
			focusObject = gameObject;
			Focus(gameObject.GetComponent<UIButton>());
		}
	}

	public override void ReloadNavigationScreen(string nameScreen)
	{
		_previousStateGeneralScreen = null;
		_previousState.Clear();
		_previousScreen.Clear();
		if (!nameScreen.Contains("episode"))
		{
			_focusObjectNodeMap = null;
		}
		_currentScreen = nameScreen;
		UIKeyNavigationCustom[] array = Object.FindObjectsOfType<UIKeyNavigationCustom>();
		UIKeyNavigationCustom[] array2 = array;
		foreach (UIKeyNavigationCustom obj in array2)
		{
			Object.DestroyImmediate(obj);
		}
		UIButton[] array3 = Object.FindObjectsOfType<UIButton>();
		UIButton[] array4 = array3;
		foreach (UIButton uIButton in array4)
		{
			NavigationUIData navigationUIData = GameData.Instance.GetNavigationUIData(_currentScreen, uIButton.name);
			if (navigationUIData != null)
			{
				ReloadButton(uIButton, navigationUIData);
			}
		}
		if (_focusObjectNodeMap != null)
		{
			focusObject = _focusObjectNodeMap;
			UIButton component = focusObject.GetComponent<UIButton>();
			NavigationUIData navigationUIData2 = GameData.Instance.GetNavigationUIData(_currentScreen, component.name);
			highlightController.ReloadHightLight(navigationUIData2.TypeHighlight, component, navigationUIData2.ScaleFactorHighlight);
			cursor.EnableArrow(true, component.transform);
			cursor.SetRotation(navigationUIData2.RotationArrow, component);
		}
		cursor.CheckEnabledCursor();
		highlightController.CheckIsConnectedGamePad();
	}

	private void ReloadButton(UIButton button, NavigationUIData nud)
	{
		UIKeyNavigationCustom uIKeyNavigationCustom = button.gameObject.AddComponent<UIKeyNavigationCustom>();
		uIKeyNavigationCustom.left = nud.LeftButton;
		uIKeyNavigationCustom.right = nud.RightButton;
		uIKeyNavigationCustom.up = nud.UpButton;
		uIKeyNavigationCustom.down = nud.DownButton;
		if (nud.FirstClick)
		{
			highlightController.ReloadHightLight(nud.TypeHighlight, button, nud.ScaleFactorHighlight);
			focusObject = button.gameObject;
			cursor.EnableArrow(true, button.transform);
			cursor.SetRotation(nud.RotationArrow, button);
		}
	}

	public override void ReloadFocus()
	{
		UIKeyNavigationCustom[] array = Object.FindObjectsOfType<UIKeyNavigationCustom>();
		UIKeyNavigationCustom[] array2 = array;
		foreach (UIKeyNavigationCustom obj in array2)
		{
			Object.DestroyImmediate(obj);
		}
		cursor.padNavUI = this;
	}

	public override void LoadPopUp(string namePopUp, bool savePreviousState = true)
	{
		if (savePreviousState)
		{
			_previousState.Push(focusObject);
			_previousScreen.Push(_currentScreen);
		}
		ReloadNavigationPopUp(namePopUp);
	}

	public override void UnLoadPopUp()
	{
		if (_previousState.Count > 0)
		{
			GameObject gameObject = _previousState.Pop();
			if (gameObject != null)
			{
				focusObject = gameObject;
				_currentScreen = _previousScreen.Pop();
				Focus(focusObject.GetComponent<UIButton>());
			}
		}
		else
		{
			highlightController.DisableHighlights();
			cursor.CursorEnabled = false;
		}
	}

	public override void ResetFocus()
	{
		focusObject = null;
	}

	public override void DisableFocus()
	{
		highlightController.DisableHighlights();
		cursor.CursorEnabled = false;
	}

	public override void LooseFocus()
	{
		focusObject = null;
		_previousState.Clear();
		_previousScreen.Clear();
	}

	private void ConnectPad()
	{
		if (_focusObjectNodeMap != null)
		{
			cursor.CursorEnabled = true;
			NavigationUIData navigationUIData = GameData.Instance.GetNavigationUIData(_currentScreen, _focusObjectNodeMap.name);
			if (navigationUIData != null)
			{
				highlightController.ReloadHightLight(navigationUIData.TypeHighlight, _focusObjectNodeMap.GetComponent<UIButton>(), navigationUIData.ScaleFactorHighlight);
			}
		}
		else if (_focusObjectScrollView != null)
		{
			cursor.CursorEnabled = true;
			NavigationUIData navigationUIData2 = GameData.Instance.GetNavigationUIData(_currentScreen, _focusObjectNodeMap.name);
			if (navigationUIData2 != null)
			{
				highlightController.ReloadHightLight(navigationUIData2.TypeHighlight, _focusObjectNodeMap.GetComponent<UIButton>(), navigationUIData2.ScaleFactorHighlight);
				return;
			}
			navigationUIData2 = GameData.Instance.GetNavigationUIData(KScreenNavigationUI.kGeneralElements, _focusObjectNodeMap.name);
			if (navigationUIData2 != null)
			{
				highlightController.ReloadHightLight(navigationUIData2.TypeHighlight, _focusObjectNodeMap.GetComponent<UIButton>(), navigationUIData2.ScaleFactorHighlight);
			}
		}
		else if (focusObject != null)
		{
			cursor.CursorEnabled = true;
			NavigationUIData navigationUIData3 = GameData.Instance.GetNavigationUIData(_currentScreen, focusObject.name);
			if (navigationUIData3 != null)
			{
				highlightController.ReloadHightLight(navigationUIData3.TypeHighlight, focusObject.GetComponent<UIButton>(), navigationUIData3.ScaleFactorHighlight);
			}
		}
	}

	private void DisconnectPad()
	{
		cursor.CursorEnabled = false;
		highlightController.DisableHighlights();
	}

	private void OnDestroy()
	{
		controlInput.UnregisterEventPadConnected(ConnectPad);
		controlInput.UnregisterEventPadDisconnected(DisconnectPad);
	}
}
