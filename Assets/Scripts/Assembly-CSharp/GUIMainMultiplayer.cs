using UnityEngine;

public class GUIMainMultiplayer : MonoBehaviour
{
	public static GUIMainMultiplayer Instance;

	public UILabel CurrentPosition;

	public UISprite PowerUpFrame;

	public UITexture PowerUpImage;

	public UILabel PowerUpLabel;

	public UILabel TimerLabel;

	public GameObject BoosterInAP;

	public GameObject BoosterOutAP;

	public GameObject pausePopup;

	private void Awake()
	{
		Instance = this;
	}

	private void OnDestroy()
	{
		Instance = null;
	}

	public void Start()
	{
		pausePopup.SetActive(false);
	}

	public void SetCurrentPosition(int position)
	{
		CurrentPosition.SetKey(DLUtils.GetPositionString(position));
		SetPositionLabelColor(position);
	}

	public void SetTimeLeft(float time)
	{
		TimerLabel.SetText(PrototypeHelper.FormatTimeMinSec(time));
	}

	public void SetCurrentPowerUpEmpty()
	{
		TweenPosition.Begin(PowerUpFrame.gameObject, 0.3f, BoosterOutAP.transform.localPosition).method = UITweener.Method.EaseOut;
	}

	public void SetCurrentPowerUp(NetworkPowerUp npu)
	{
		PowerUpLabel.SetKey(npu.GetNameLocalized());
		PowerUpImage.mainTexture = Resources.Load(npu.GetIconName()) as Texture;
		TweenPosition.Begin(PowerUpFrame.gameObject, 0.3f, BoosterInAP.transform.localPosition).method = UITweener.Method.EaseOut;
	}

	private void SetPositionLabelColor(int pos)
	{
		switch (pos)
		{
		case 1:
			CurrentPosition.gradientTop = new Color(1f, 1f, 0f, 1f);
			CurrentPosition.gradientBottom = new Color(1f, 0.5f, 0f, 1f);
			break;
		case 2:
			CurrentPosition.gradientTop = new Color(1f, 1f, 1f, 1f);
			CurrentPosition.gradientBottom = new Color(0.5f, 0.5f, 0.5f, 1f);
			break;
		case 3:
			CurrentPosition.gradientTop = new Color(1f, 0.75f, 0.5f, 1f);
			CurrentPosition.gradientBottom = new Color(1f, 0.5f, 0f, 1f);
			break;
		default:
			CurrentPosition.gradientTop = new Color(1f, 0.5f, 0.5f, 1f);
			CurrentPosition.gradientBottom = new Color(1f, 0f, 0f, 1f);
			break;
		}
	}

	public void PowerUpButtonPressed()
	{
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().PowerUpDragonController.Attack();
	}

	public void Pause()
	{
		pausePopup.SetActive(true);
		NetworkGameController.instance.ActivateJoystick(false);
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(Resume);
		}
	}

	public void Resume()
	{
		pausePopup.SetActive(false);
		if (!NetworkGameController.instance.LevelEnded)
		{
			NetworkGameController.instance.ActivateJoystick(true);
		}
		if (UIController.Instance != null)
		{
			UIController.Instance.RegisterBackButtonToSpecialUse(Pause);
		}
	}

	public void Exit()
	{
		IGameController.IGCInstance.LevelEnd(false);
		UserState.Instance.LevelCompleteMultiplayer(false, true, false, -1, NetworkGameInfo.Instance.BotCount(), 0);
		PhotonNetwork.Disconnect();
		NetworkGameInfo.Instance.ClearGameObjects();
		ServiceLocator.Instance.LoadInitScreen();
	}
}
