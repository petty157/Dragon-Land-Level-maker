using System;
using UnityEngine;

public class GUIDialogBoss : MonoBehaviour
{
	private enum PhaseDialog
	{
		NONE = 0,
		APPEAR = 1,
		START_SPEAKING = 2,
		SPEAKING = 3,
		DISAPPEARING = 4
	}

	public enum CHARACTER_APPEARING
	{
		ONE_CHARACTER = 0,
		BOTH = 1
	}

	private const int kMinLettersInText = 11;

	private const float kMaxTimeAppearing = 0.5f;

	private const float kDelayAppearing = 0.25f;

	private const float kOffsetPositionCharacters = 700f;

	private const float kOffsetPositionPlayer = 300f;

	private const float kPunchScale = -0.1f;

	private const float kScaleFactor = 100f;

	private const float kScaleFactorPlayer = 120f;

	private const float kTimeEnableSkip = 0.5f;

	public GameObject boss;

	public UIWidget containerPlayer3D;

	public UILabel labelPlayer;

	public UILabel labelBoss;

	public UIWidget containerLabelPlayer;

	public UIWidget containerLabelBoss;

	[HideInInspector]
	public bool CanPressScreen = true;

	private GameObject _dragon;

	private GameObject _boss;

	private float _deltaTimeSkip;

	private float _deltaTimeAppearing;

	private float _deltaTimeAppearingSecondCharacter;

	private DialogBossController _dBC;

	private bool _end;

	private Action _callbackEndDialog;

	private Vector3 _startPositionPlayer = Vector3.zero;

	private Vector3 _startPositionBoss = Vector3.zero;

	private Vector3 _endPositionPlayer = Vector3.zero;

	private Vector3 _endPositionBoss = Vector3.zero;

	private DialogBoxEffect _dialogBoxPlayer;

	private DialogBoxEffect _dialogBoxBoss;

	private DialogBoss.Speaker _speakerPrevious;

	private DialogsLevelBossesData _dLBSD;

	private DialogBoss _dB;

	public CHARACTER_APPEARING _character = CHARACTER_APPEARING.BOTH;

	private PhaseDialog _phase;

	private void Start()
	{
		Reset();
	}

	public void Reset()
	{
		_dLBSD = GameData.Instance.GetDialogBossByLevel(Mathf.Max(UserState.Instance.CurrentLevel, 1));
		if (_dLBSD == null)
		{
			_dLBSD = GameData.Instance.GetDialogIntro(Mathf.Max(UserState.Instance.CurrentLevel, 1));
			if (_dLBSD == null)
			{
				return;
			}
		}
		_dB = _dLBSD.GetDialogBoss(0);
		if (!_dragon && CanPressScreen)
		{
			Init();
		}
	}

	private void Init()
	{
		string layer = LayerMask.LayerToName(containerPlayer3D.gameObject.layer);
		containerPlayer3D.GetComponent<UI3DDragonLoader>().ReloadDragon(UserState.Instance.CurrentDragonID, UserState.Instance.GetCurrentSelectedSkin(), layer, 120f, 121f, false);
		_dragon = containerPlayer3D.transform.GetChild(0).gameObject;
		_dragon.transform.localPosition += Vector3.forward * 100f;
		_dialogBoxPlayer = containerLabelPlayer.GetComponent<DialogBoxEffect>();
		_dialogBoxBoss = containerLabelBoss.GetComponent<DialogBoxEffect>();
	}

	private void Update()
	{
		if (_phase != PhaseDialog.NONE && !_end)
		{
			UpdateState();
		}
	}

	private void UpdateState()
	{
		switch (_phase)
		{
		case PhaseDialog.APPEAR:
			UpdateAppear();
			break;
		case PhaseDialog.DISAPPEARING:
			UpdateDissapear();
			break;
		case PhaseDialog.SPEAKING:
			UpdateSpeaking();
			break;
		case PhaseDialog.START_SPEAKING:
			break;
		}
	}

	private void UpdateAppear()
	{
		_deltaTimeAppearing += Time.deltaTime;
		if (_dB == null)
		{
			return;
		}
		if ((_character == CHARACTER_APPEARING.ONE_CHARACTER && _dB.speaker == DialogBoss.Speaker.BOSS) || _character == CHARACTER_APPEARING.BOTH)
		{
			_boss.transform.localPosition = Vector3.Lerp(_startPositionBoss, _endPositionBoss, Mathf.Min(_deltaTimeAppearing / 0.5f, 1f));
		}
		if (_deltaTimeAppearing > 0.25f && (_character == CHARACTER_APPEARING.BOTH || (_character == CHARACTER_APPEARING.ONE_CHARACTER && _dB.speaker == DialogBoss.Speaker.BOSS)))
		{
			_deltaTimeAppearingSecondCharacter += Time.deltaTime;
			if (_character == CHARACTER_APPEARING.BOTH)
			{
				_dragon.transform.localPosition = Vector3.Lerp(_startPositionPlayer, _endPositionPlayer, Mathf.Min(_deltaTimeAppearingSecondCharacter / 0.5f, 1f));
			}
		}
		else if (_character == CHARACTER_APPEARING.ONE_CHARACTER && _dB.speaker == DialogBoss.Speaker.PLAYER)
		{
			_deltaTimeAppearingSecondCharacter += Time.deltaTime;
			_dragon.transform.localPosition = Vector3.Lerp(_startPositionPlayer, _endPositionPlayer, Mathf.Min(_deltaTimeAppearing / 0.5f, 1f));
		}
		if (_deltaTimeAppearingSecondCharacter > 0.5f)
		{
			_deltaTimeAppearing = 0f;
			_deltaTimeAppearingSecondCharacter = 0f;
			_phase = PhaseDialog.SPEAKING;
			ChangeStep(_dBC.GetStep());
			_dBC.CanStart();
		}
	}

	private void UpdateDissapear()
	{
		_deltaTimeAppearing += Time.deltaTime;
		if (_dB == null)
		{
			return;
		}
		if ((_character == CHARACTER_APPEARING.ONE_CHARACTER && _dB.speaker == DialogBoss.Speaker.BOSS) || _character == CHARACTER_APPEARING.BOTH)
		{
			_boss.transform.localPosition = Vector3.Lerp(_startPositionBoss, _endPositionBoss, Mathf.Max(1f - _deltaTimeAppearing / 0.5f, 0f));
		}
		if (_deltaTimeAppearing > 0.25f)
		{
			_deltaTimeAppearingSecondCharacter += Time.deltaTime;
			if ((_character == CHARACTER_APPEARING.ONE_CHARACTER && _dB.speaker == DialogBoss.Speaker.PLAYER) || _character == CHARACTER_APPEARING.BOTH)
			{
				_dragon.transform.localPosition = Vector3.Lerp(_startPositionPlayer, _endPositionPlayer, Mathf.Max(1f - _deltaTimeAppearingSecondCharacter / 0.5f, 0f));
			}
		}
		if (!(_deltaTimeAppearingSecondCharacter > 0.5f))
		{
			return;
		}
		_deltaTimeAppearing = 0f;
		_deltaTimeAppearingSecondCharacter = 0f;
		_phase = PhaseDialog.NONE;
		if (_callbackEndDialog != null)
		{
			if (_character == CHARACTER_APPEARING.BOTH)
			{
				_end = true;
			}
			_callbackEndDialog();
		}
	}

	public void ForceEnd()
	{
		_end = true;
	}

	private void UpdateSpeaking()
	{
		_deltaTimeSkip += Time.deltaTime;
	}

	public void ChangeAnimator(string nameTrigger)
	{
		_boss.GetComponentInChildren<Animator>().SetTrigger(nameTrigger);
	}

	public void ChangeStepDialogBoss()
	{
		if (CanPressScreen && _deltaTimeSkip > 0.5f && _dBC != null)
		{
			_dBC.ForceChangeStep();
			_deltaTimeSkip = 0f;
		}
	}

	public void EndDialog(Action callbackEndDialog)
	{
		_phase = PhaseDialog.DISAPPEARING;
		_callbackEndDialog = callbackEndDialog;
		if (_speakerPrevious == DialogBoss.Speaker.PLAYER)
		{
			_dialogBoxPlayer.StartEffect(true);
		}
		else
		{
			_dialogBoxBoss.StartEffect(true);
		}
	}

	public void AppearDragon()
	{
		_phase = PhaseDialog.APPEAR;
	}

	public void SetDialogBossController(DialogBossController dbc)
	{
		_dBC = dbc;
		_deltaTimeSkip = 0f;
		AppearDragon();
		if (!_dragon)
		{
			Init();
		}
		_endPositionPlayer = _dragon.transform.localPosition;
		_endPositionBoss = _boss.transform.localPosition;
		_startPositionPlayer = _dragon.transform.localPosition - Vector3.right * 300f;
		_startPositionBoss = _boss.transform.localPosition - Vector3.right * 700f;
		Vector3 position = _boss.transform.Find("DummyDialog").position;
		position.z = 0f;
		_dialogBoxBoss.transform.position = position;
		position = _dragon.transform.Find("DummyDialog").position;
		position.z = 0f;
		_dialogBoxPlayer.transform.position = position;
		_dialogBoxBoss.InitPosition();
		_dialogBoxPlayer.InitPosition();
		_dragon.transform.localPosition = _startPositionPlayer;
		_boss.transform.localPosition = _startPositionBoss;
	}

	public void ChangeScaleBoss(Vector3 scale, string name)
	{
		boss.transform.localScale = 100f * scale;
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load(name)) as GameObject;
		gameObject.transform.SetParent(boss.transform.parent);
		gameObject.transform.ChangeLayerAndChildrens(boss.gameObject.layer);
		gameObject.transform.localPosition = boss.transform.localPosition;
		gameObject.transform.localScale = 100f * scale;
		gameObject.transform.localRotation = boss.transform.localRotation;
		_boss = gameObject;
	}

	public void UpdateStep(int step)
	{
		_dB = _dLBSD.GetDialogBoss(step);
	}

	public void CheckInit()
	{
		if (!_dragon)
		{
			Init();
		}
	}

	public void CleanAndNewText(string localizedText)
	{
		if (_dB == null)
		{
			return;
		}
		if (_dB.speaker == DialogBoss.Speaker.PLAYER)
		{
			DialogEffectText componentInChildren = _dialogBoxPlayer.GetComponentInChildren<DialogEffectText>();
			if ((bool)componentInChildren)
			{
				componentInChildren.InitEffectText(localizedText);
			}
		}
		else
		{
			DialogEffectText componentInChildren2 = _dialogBoxBoss.GetComponentInChildren<DialogEffectText>();
			if ((bool)componentInChildren2)
			{
				componentInChildren2.InitEffectText(localizedText);
			}
		}
	}

	public void ModifyStep(int step, bool enabled)
	{
		_dB = _dLBSD.GetDialogBoss(step);
		if (_dB == null)
		{
			return;
		}
		if (_dB.speaker == DialogBoss.Speaker.PLAYER)
		{
			_dialogBoxPlayer.StartEffect(enabled);
		}
		else
		{
			_dialogBoxBoss.StartEffect(enabled);
		}
		if (_dB.speaker == DialogBoss.Speaker.PLAYER && enabled)
		{
			string word = ServiceLocator.Instance.LocalizationManager.GetWord(_dB.TextDialog);
			word = GetFormatText(word);
			labelPlayer.SetText(word);
			DialogEffectText componentInChildren = _dialogBoxPlayer.GetComponentInChildren<DialogEffectText>();
			if ((bool)componentInChildren)
			{
				componentInChildren.InitEffectText(labelPlayer.text);
			}
		}
		else if (enabled)
		{
			string word2 = ServiceLocator.Instance.LocalizationManager.GetWord(_dB.TextDialog);
			word2 = GetFormatText(word2);
			labelBoss.SetKey(word2);
			DialogEffectText componentInChildren2 = _dialogBoxBoss.GetComponentInChildren<DialogEffectText>();
			if ((bool)componentInChildren2)
			{
				componentInChildren2.InitEffectText(labelBoss.text);
			}
		}
	}

	private string GetFormatText(string text)
	{
		int length = text.Length;
		int num = Mathf.Max(0, 11 - length);
		if (length < 11)
		{
			string text2 = string.Empty;
			for (int i = 0; i < num; i++)
			{
				if (i % 2 == 0)
				{
					text2 += " ";
				}
				else
				{
					text += " ";
				}
			}
			text2 += text;
			text = text2;
		}
		return text;
	}

	public void ChangeStep(int step)
	{
		DialogsLevelBossesData dialogsLevelBossesData = GameData.Instance.GetDialogBossByLevel(Mathf.Max(UserState.Instance.CurrentLevel, 1));
		if (dialogsLevelBossesData == null)
		{
			dialogsLevelBossesData = GameData.Instance.GetDialogIntro(Mathf.Max(UserState.Instance.CurrentLevel, 1));
			if (dialogsLevelBossesData == null)
			{
				return;
			}
		}
		_dB = dialogsLevelBossesData.GetDialogBoss(step);
		if (_dB == null)
		{
			return;
		}
		string word = ServiceLocator.Instance.LocalizationManager.GetWord(_dB.TextDialog);
		word = GetFormatText(word);
		if (_speakerPrevious == _dB.speaker && _character == CHARACTER_APPEARING.BOTH)
		{
			if (_dB.speaker == DialogBoss.Speaker.PLAYER)
			{
				labelPlayer.SetText(word);
				iTween.PunchScale(containerLabelPlayer.gameObject, iTween.Hash("amount", new Vector3(-0.1f, -0.1f, 0f), "time", 1f, "ignoretimescale", true));
				DialogEffectText componentInChildren = _dialogBoxPlayer.GetComponentInChildren<DialogEffectText>();
				if ((bool)componentInChildren)
				{
					componentInChildren.InitEffectText(labelPlayer.text);
				}
			}
			else
			{
				labelBoss.SetText(word);
				iTween.PunchScale(containerLabelBoss.gameObject, iTween.Hash("amount", new Vector3(-0.1f, -0.1f, 0f), "time", 1f, "ignoretimescale", true));
				DialogEffectText componentInChildren2 = _dialogBoxBoss.GetComponentInChildren<DialogEffectText>();
				if ((bool)componentInChildren2)
				{
					componentInChildren2.InitEffectText(labelBoss.text);
				}
			}
			return;
		}
		if (_dB.speaker == DialogBoss.Speaker.PLAYER)
		{
			if (_speakerPrevious != DialogBoss.Speaker.NONE && _character == CHARACTER_APPEARING.BOTH)
			{
				_dialogBoxBoss.StartEffect(true);
			}
			_dialogBoxPlayer.StartEffect(false);
			labelPlayer.SetText(word);
			DialogEffectText componentInChildren3 = _dialogBoxPlayer.GetComponentInChildren<DialogEffectText>();
			if ((bool)componentInChildren3)
			{
				componentInChildren3.InitEffectText(labelPlayer.text);
			}
		}
		else
		{
			if (_speakerPrevious != DialogBoss.Speaker.NONE && _character == CHARACTER_APPEARING.BOTH)
			{
				_dialogBoxPlayer.StartEffect(true);
			}
			_dialogBoxBoss.StartEffect(false);
			labelBoss.SetText(word);
			DialogEffectText componentInChildren4 = _dialogBoxBoss.GetComponentInChildren<DialogEffectText>();
			if ((bool)componentInChildren4)
			{
				componentInChildren4.InitEffectText(labelBoss.text);
			}
		}
		_speakerPrevious = _dB.speaker;
	}
}
