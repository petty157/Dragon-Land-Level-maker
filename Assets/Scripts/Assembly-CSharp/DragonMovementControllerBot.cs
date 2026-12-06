using System.Collections.Generic;
using UnityEngine;

public class DragonMovementControllerBot : DragonMovementController
{
	private List<BotPathPoint> _pathToFollow;

	private int _pathCounter;

	private bool _pathPrepared;

	public bool ResumePathFromPos;

	public override void Start()
	{
		base.Start();
		StartBotPath();
	}

	public override void Update()
	{
		if (!_dcc.DragonInputsController.IgnoreInput)
		{
			ApplyDragonAIActions();
		}
		base.Update();
	}

	public void StartBotPath()
	{
		if (!_pathPrepared)
		{
			PrepareBotPath();
			_dcc.DragonInputsController.SetStartPath(_pathToFollow[_pathCounter]);
			if (ResumePathFromPos)
			{
				ResetPathInPosition();
			}
		}
	}

	protected override void ApplyExternalForces()
	{
	}

	private void PrepareBotPath()
	{
		_pathToFollow = new List<BotPathPoint>();
		BotPathPoint[] array = null;
		if (MultiplayerGameController.instance != null)
		{
			if (NetworkPaths.Instance != null)
			{
				BothPath botPath = NetworkPaths.Instance.GetBotPath(_dcc.playerID, _dcc.BotData.GetRandomPath());
				array = botPath.GetComponentsInChildren<BotPathPoint>();
			}
		}
		else
		{
			array = Object.FindObjectsOfType<BotPathPoint>();
		}
		BotPathPoint botPathPoint = null;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].TheFirst)
			{
				botPathPoint = array[i];
				break;
			}
		}
		if (botPathPoint != null)
		{
			_pathToFollow.Add(botPathPoint);
			while (botPathPoint.NextPoint != null)
			{
				if (botPathPoint == botPathPoint.NextPoint)
				{
					Debug.LogError("The Path Point: " + botPathPoint.name + " next is pointing to himself");
					break;
				}
				_pathToFollow.Add(botPathPoint.NextPoint);
				botPathPoint = botPathPoint.NextPoint;
			}
		}
		else
		{
			Debug.LogError("Couldn't Retrieve the Path for the Bot, check First Path Point is Checked");
		}
		_pathPrepared = true;
	}

	public void ResetPathInPosition()
	{
		float num = float.MaxValue;
		int pathCounter = -1;
		for (int i = 0; i < _pathToFollow.Count; i++)
		{
			float num2 = Vector3.SqrMagnitude(base.transform.position - _pathToFollow[i].transform.position);
			if (num2 < num)
			{
				pathCounter = i;
				num = num2;
			}
		}
		_pathCounter = pathCounter;
		GetComponent<DragonInputsController>().SetNextDestination(_pathToFollow[_pathCounter]);
	}

	public BotPathPoint GetNextPointBot()
	{
		_pathCounter++;
		if (_pathToFollow.Count > _pathCounter)
		{
			_dcc.CanThrowCoin = _pathToFollow[_pathCounter].CanThowCoins;
			return _pathToFollow[_pathCounter];
		}
		return null;
	}

	private void ApplyDragonAIActions()
	{
		BotPathPoint nextClickDestination = _dcc.DragonInputsController.GetNextClickDestination();
		if (!nextClickDestination)
		{
			return;
		}
		if ((bool)nextClickDestination && (nextClickDestination.name == "EnemyMark" || nextClickDestination.name == "EggMark"))
		{
			if (_jumpCount == 0 && Vector3.Distance(base.transform.position, nextClickDestination.transform.position) < 6f)
			{
				if ((_jumpCount == 0 && _dcc.IsGrounded) || GetYSpeed() < 0f)
				{
					JumpInstant(kJumpSpeedInstant);
				}
			}
			else if (_onAir && _dcc.DragonComboController.HaveACombo && Vector3.Distance(base.transform.position, nextClickDestination.transform.position) < 10f && ((_jumpCount == 0 && _dcc.IsGrounded) || GetYSpeed() < 0f))
			{
				JumpInstant(kJumpSpeedInstant);
			}
		}
		else if (PhysicsHelper.IsAnyCollisionForward(base.transform))
		{
			if ((_jumpCount == 0 && _dcc.IsGrounded) || GetYSpeed() < 0f)
			{
				JumpInstant(kJumpSpeedInstant);
			}
		}
		else if (_movementVector.y <= 0f && !_dcc.IsGrounded && ((_jumpCount == 0 && nextClickDestination.transform.position.y >= base.transform.position.y - 0.3f) || (_jumpCount > 0 && nextClickDestination.transform.position.y >= base.transform.position.y + 0.3f)))
		{
			JumpInstant(kJumpSpeedInstant);
		}
		if (_doubleJumpScheduled && !_dcc.IsGrounded && GetYSpeed() < 0f)
		{
			JumpInstant(kJumpSpeedInstant);
			_doubleJumpScheduled = false;
		}
	}

	public void PerformPathPointAction(BotPathPoint pathPoint)
	{
		switch (pathPoint.PathBotAction)
		{
		case BotPathPoint.BotAction.JUMP:
			JumpInstant(kJumpSpeedMax);
			break;
		case BotPathPoint.BotAction.DOUBLE_JUMP:
			JumpInstant(kJumpSpeedMax);
			ScheduleDoubleJump();
			break;
		case BotPathPoint.BotAction.GLIDE:
			ScheduleGlide();
			break;
		case BotPathPoint.BotAction.JUMP_GLIDE:
			JumpInstant(kJumpSpeedMax);
			ScheduleGlide();
			break;
		case BotPathPoint.BotAction.DOUBLE_JUMP_GLIDE:
			JumpInstant(kJumpSpeedMax);
			ScheduleDoubleJump();
			ScheduleGlide();
			break;
		}
	}

	public void ScheduleDoubleJump()
	{
		_doubleJumpScheduled = true;
	}

	public void ScheduleGlide()
	{
		_flyingScheduled = true;
	}
}
