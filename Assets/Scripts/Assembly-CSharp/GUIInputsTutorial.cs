using UnityEngine;

public class GUIInputsTutorial : MonoBehaviour
{
	private TutorialController tutorial;

	public GameObject ArrowJoystick;

	public GameObject ArrowJumpButton;

	public UILabel TapLabel;

	private bool _isArrowActivated;

	private bool _isFirstLevel;

	private bool _end;

	private void Start()
	{
		_isFirstLevel = UserState.Instance.CurrentLevel == 1;
		if (ProxyPadController.Instance.PadControlManager.GamePadIsConnected())
		{
			StartGame();
			Object.Destroy(this);
			return;
		}
		if (_isFirstLevel)
		{
			GameController.instance.JoystickControllerRef.CurrentStick.DLAnchored = true;
			GameController.instance.JoystickControllerRef.CurrentStick.DLDisappear = false;
			GameController.instance.JoystickControllerRef.CurrentStick.DLFadeOutGradual = false;
			FirstInputTutorialGUI();
		}
		EventTrackerHelper.Funnel("GameEvent", EventsIds.EventArrowsToJoystickFirstLevel);
	}

	private void FirstInputTutorialGUI()
	{
		Camera renderingCamera = GetRenderingCamera();
		Vector3 position = renderingCamera.ScreenToWorldPoint(GameController.instance.JoystickControllerRef.CurrentStick.GetDefaultCameraPosition());
		ArrowJoystick.transform.position = position;
		ArrowJoystick.transform.localPosition = ArrowJoystick.transform.localPosition + ArrowJoystick.transform.up * ArrowJoystick.GetComponent<UITexture>().CalculateBounds().size.y;
		Vector3 buttonBounds = GameController.instance.JoystickControllerRef.JumpButton.GetButtonBounds();
		ArrowJumpButton.transform.localPosition = GameController.instance.JoystickControllerRef.JumpButton.transform.localPosition + Vector3.left * buttonBounds.x / 2f + Vector3.up * buttonBounds.y / 2f + ArrowJumpButton.transform.up * ArrowJumpButton.GetComponent<UITexture>().CalculateBounds().size.y / 2f;
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		dragon.GetInputController().IgnoreInput = true;
	}

	private void StartGame()
	{
		_end = true;
		GameController.instance.ApplyTimeCounter = true;
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		dragon.GetInputController().IgnoreInput = false;
		if (_isFirstLevel)
		{
			TutorialController.instance.StartTutorial();
			IGameController.IGCInstance.JoystickControllerRef.SetJoystickAlwaysVisible();
		}
		else
		{
			GameController.instance.LevelStart();
		}
		Object.Destroy(base.gameObject);
	}

	private Camera GetRenderingCamera()
	{
		Camera[] allCameras = Camera.allCameras;
		Camera[] array = allCameras;
		foreach (Camera camera in array)
		{
			if (camera.orthographic && (camera.cullingMask & LayerMask.GetMask("GUILevel2")) != 0)
			{
				return camera;
			}
		}
		return null;
	}

	public void OnItemsButtonClicked()
	{
		StartGame();
		GameController.instance.GuiMain.ItemsButton.gameObject.SetActive(true);
	}

	private void Update()
	{
		if (!_isArrowActivated)
		{
			_isArrowActivated = true;
		}
		if (GameController.instance.ApplyTimeCounter && !_end)
		{
			GameController.instance.ApplyTimeCounter = false;
		}
		if (UserState.Instance.CurrentLevel == 1 && Input.touchCount >= 1 && Input.GetTouch(0).phase == TouchPhase.Began)
		{
			StartGame();
			IGameController.IGCInstance.JoystickControllerRef.SetJoystickAlwaysVisible();
		}
	}
}
