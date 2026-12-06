using System;
using UnityEngine;

public class DialogBossController : MonoBehaviour
{
	protected const float kMaxTimeBetweenDialog = 3f;

	public Action EndDialogCallback;

	public Vector3 ScaleBoss = Vector3.zero;

	protected float _deltaTime;

	protected int _step;

	protected int _maxSteps;

	protected bool _endDialog;

	protected bool _canStart;

	protected DialogsLevelBossesData _dLBSD;

	protected GUIDialogBoss _dialogRoot;

	protected float _delayOffsetTime;

	protected void InitDialog(DialogsLevelBossesData dLBSD)
	{
		_maxSteps = dLBSD.CountDialogsBoss;
		_dialogRoot.ChangeScaleBoss(ScaleBoss * dLBSD.ScaleFactor, ResourcesFolderPathHelper.GetFullPath(dLBSD.NameBoss, ResourcesFolderPathHelper.ENEMY));
		_dialogRoot.SetDialogBossController(this);
		_dLBSD = dLBSD;
	}

	private void Start()
	{
		if (ServiceLocator.IsValid)
		{
			_dialogRoot = ServiceLocator.Instance.InGameGUIControllersSpawner.SpawnDialogBossPrefab();
		}
		GameController.instance.JoystickControllerRef.DeactivateCurrentJoystick();
		if (UserState.Instance.CurrentLevel == -1)
		{
			Debug.LogError("Level is not correct");
			GameController.instance.JoystickControllerRef.ActivateCurrentJoystick();
			_endDialog = true;
			EndDialogCallback();
			UnityEngine.Object.Destroy(_dialogRoot.gameObject);
			UnityEngine.Object.Destroy(this);
			return;
		}
		DialogsLevelBossesData dialogBossByLevel = GameData.Instance.GetDialogBossByLevel(UserState.Instance.CurrentLevel);
		if (dialogBossByLevel != null)
		{
			InitDialog(dialogBossByLevel);
			return;
		}
		Debug.LogError("Level is not correct");
		_endDialog = true;
		EndDialogCallback();
		_dialogRoot.EndDialog(null);
		UnityEngine.Object.Destroy(this);
	}

	protected virtual void InitFirstStep()
	{
		_step++;
		_deltaTime = 0f;
	}

	public void ForceChangeStep()
	{
		if (!_endDialog)
		{
			UpdateStep();
		}
	}

	public void CanStart()
	{
		_canStart = true;
		InitFirstStep();
	}

	public int GetStep()
	{
		return _step;
	}

	protected virtual void UpdateStep()
	{
		_deltaTime = 0f;
		if (_step < _maxSteps)
		{
			_dialogRoot.ChangeStep(_step);
		}
		_step++;
		if (_step == _maxSteps + 1)
		{
			_endDialog = true;
			_dialogRoot.EndDialog(EndDialog);
		}
	}

	protected virtual void EndDialog()
	{
		GameController.instance.JoystickControllerRef.ActivateCurrentJoystick();
		EndDialogCallback();
		UnityEngine.Object.Destroy(this);
	}

	private void Update()
	{
		UpdateStepDialog();
	}

	protected virtual void UpdateStepDialog()
	{
		if (!_endDialog && _canStart)
		{
			_deltaTime += Time.deltaTime;
			if (_deltaTime > 3f)
			{
				UpdateStep();
			}
		}
	}
}
