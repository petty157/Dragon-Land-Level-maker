using UnityEngine;

public class SecretRoomTimer : MonoBehaviour
{
	private enum PhaseTimer
	{
		COUNTDOWN_START = 0,
		COUNTDOWN_TO_FINISH = 1,
		FINISH = 2,
		DONE = 3
	}

	private const float kCountDownStart = 0f;

	private const float kCountEnd = 2f;

	public float TimeRoom = 12f;

	private float _deltaTime;

	public CameraTeleport cT;

	public HiddenRoomController hRC;

	private PhaseTimer _phase;

	private void Start()
	{
		GUIMain.Instance.EnableInfoHiddenRoom(true);
	}

	private float SwitchTime()
	{
		switch (_phase)
		{
		case PhaseTimer.COUNTDOWN_START:
			return 0f;
		case PhaseTimer.COUNTDOWN_TO_FINISH:
			return TimeRoom;
		case PhaseTimer.FINISH:
			return 2f;
		default:
			return 0.5f;
		}
	}

	private void Update()
	{
		if (_phase != PhaseTimer.DONE)
		{
			_deltaTime += Time.deltaTime;
			if (_deltaTime > SwitchTime())
			{
				ChangeState();
			}
			else
			{
				UpdateState();
			}
		}
	}

	public void StopTimer()
	{
		GUIMain.Instance.EnableInfoHiddenRoom(false);
		GUIMain.Instance.EnableInfoCountDownHiddenRoom(false);
		GUIMain.Instance.UpdateAlphaLabelHiddenRoom(1f);
		Object.DestroyImmediate(this);
	}

	private void ChangeState()
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		switch (_phase)
		{
		case PhaseTimer.COUNTDOWN_START:
			_phase = PhaseTimer.COUNTDOWN_TO_FINISH;
			GUIMain.Instance.EnableInfoCountDownHiddenRoom(true);
			_deltaTime = 0f;
			dragon.GetInputController().IgnoreInput = false;
			break;
		case PhaseTimer.COUNTDOWN_TO_FINISH:
		{
			_phase = PhaseTimer.FINISH;
			_deltaTime = 0f;
			GUIMain.Instance.EnableInfoHiddenRoom(true);
			GUIMain.Instance.EnableInfoCountDownHiddenRoom(false);
			string word = ServiceLocator.Instance.LocalizationManager.GetWord("tid_secret_room_finish_countdown");
			GUIMain.Instance.UpdateLabelInfoHiddenRoom(word);
			break;
		}
		case PhaseTimer.FINISH:
			_phase = PhaseTimer.DONE;
			_deltaTime = 0f;
			GUIMain.Instance.EnableInfoHiddenRoom(false);
			GUIMain.Instance.UpdateAlphaLabelHiddenRoom(1f);
			dragon.GetInputController().IgnoreInput = true;
			if ((bool)cT)
			{
				cT.FadeSprite();
			}
			else if ((bool)hRC)
			{
				hRC.ExitRoom();
			}
			break;
		}
	}

	private void UpdateState()
	{
		switch (_phase)
		{
		case PhaseTimer.COUNTDOWN_START:
			GUIMain.Instance.UpdateLabelInfoHiddenRoom(((int)(0f - _deltaTime)).ToString());
			break;
		case PhaseTimer.COUNTDOWN_TO_FINISH:
			if (_deltaTime > 1f)
			{
				GUIMain.Instance.EnableInfoHiddenRoom(false);
			}
			else
			{
				string word = ServiceLocator.Instance.LocalizationManager.GetWord("tid_race_countdown_go");
				GUIMain.Instance.UpdateLabelInfoHiddenRoom(word);
				GUIMain.Instance.UpdateAlphaLabelHiddenRoom(1f - _deltaTime);
			}
			GUIMain.Instance.UpdateCountDownHiddenRoom(((int)Mathf.Min(10f, TimeRoom - _deltaTime)).ToString());
			break;
		case PhaseTimer.FINISH:
			GUIMain.Instance.UpdateAlphaLabelHiddenRoom(1f - _deltaTime / 2f);
			break;
		}
	}
}
