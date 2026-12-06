using UnityEngine;

public class GUIMultiplayerSceneController : MonoBehaviour
{
	public GUIMultiplayerMessages GUIMultiplayerMessages;

	public NetworkGoalsGUI GUIGoals;

	public GUIMainMultiplayer GUIScene;

	private void Awake()
	{
		NetworkGameController.instance.GUISceneController = this;
	}

	private void Start()
	{
		ShowGoals(true);
	}

	public void ShowGoals(bool show)
	{
		GUIGoals.gameObject.SetActive(show);
	}

	public void HideGameGUI()
	{
		GameController.instance.ActivateJoystick(false);
		GUIScene.gameObject.SetActive(true);
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToUIController();
		}
	}

	public void ShowGameGUI()
	{
		GUIGoals.gameObject.SetActive(false);
		GUIScene.gameObject.SetActive(true);
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(GUIScene.Pause);
		}
	}
}
