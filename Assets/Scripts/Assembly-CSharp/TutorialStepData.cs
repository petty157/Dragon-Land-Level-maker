using System;
using UnityEngine;

public class TutorialStepData
{
	public enum ETypeStartTrigger
	{
		PARENT = 0,
		START_LEVEL = 1,
		DRAGON_STEPPED = 2
	}

	public enum ETypeEndTrigger
	{
		TAP = 0,
		WAIT_TIME = 1,
		DRAGON_STEP = 2
	}

	public enum ETypePositionMentor
	{
		RIGHT = 0,
		CENTER = 1,
		LEFT = 2
	}

	private bool _appearMentor = true;

	private int _tutorialId;

	private int _idStep;

	private int _nextStepId;

	private int _rootTutorial;

	private float _waitingTimeBeforeAppear;

	private float _rotation;

	private string _funnelId;

	private string _text;

	private string _nameElementToPoint;

	private string _nameClass;

	private string _parameters;

	private bool _blocking;

	private bool _enabled;

	private Vector3 _position = Vector3.zero;

	private ETypePositionMentor _typePositionMentor;

	private Vector3 _offsetPositionMentor;

	private TutorialManager.Tutorials _typeTutorial;

	public int TutorialId
	{
		get
		{
			return _tutorialId;
		}
	}

	public int IdStep
	{
		get
		{
			return _idStep;
		}
	}

	public int NextStepId
	{
		get
		{
			return _nextStepId;
		}
	}

	public int RootTutorial
	{
		get
		{
			return _rootTutorial;
		}
	}

	public float RotationAngle
	{
		get
		{
			return _rotation;
		}
	}

	public float WaitingTimeBeforeAppear
	{
		get
		{
			return _waitingTimeBeforeAppear;
		}
	}

	public string Parameters
	{
		get
		{
			return _parameters;
		}
	}

	public string FunnelId
	{
		get
		{
			return _funnelId;
		}
	}

	public string TextInfo
	{
		get
		{
			return _text;
		}
	}

	public string NameElementToPoint
	{
		get
		{
			return _nameElementToPoint;
		}
	}

	public string NameClass
	{
		get
		{
			return _nameClass;
		}
	}

	public bool Blocking
	{
		get
		{
			return _blocking;
		}
	}

	public bool TutorialBlock
	{
		get
		{
			return _blocking;
		}
	}

	public bool EnabledTutorial
	{
		get
		{
			return _enabled;
		}
	}

	public Vector3 PositionArrow
	{
		get
		{
			return _position;
		}
	}

	public ETypePositionMentor TypePositionMentor
	{
		get
		{
			return _typePositionMentor;
		}
	}

	public Vector3 OffsetPositionMentor
	{
		get
		{
			return _offsetPositionMentor;
		}
	}

	public TutorialManager.Tutorials TypeTutorial
	{
		get
		{
			return _typeTutorial;
		}
	}

	public bool AppearMentor
	{
		get
		{
			return _appearMentor;
		}
	}

	public TutorialStepData(int tutorialId, string nameClass, int idStep, int nextStepId, string text, bool blocking, string positionMentor, string nameElementToPoint, Vector3 position, float rotation, Vector3 offsetPositionMentor, string parameters, string funnelId, int rootTutorial, string typeTutorial, bool enabled, float waitingTimeBeforeAppear, bool appearMentor)
	{
		_tutorialId = tutorialId;
		_nameClass = nameClass;
		_idStep = idStep;
		_nextStepId = nextStepId;
		_text = text;
		_blocking = blocking;
		_waitingTimeBeforeAppear = waitingTimeBeforeAppear;
		_appearMentor = appearMentor;
		if (positionMentor.Length == 0)
		{
			_typePositionMentor = ETypePositionMentor.CENTER;
		}
		else
		{
			_typePositionMentor = (ETypePositionMentor)(int)Enum.Parse(typeof(ETypePositionMentor), positionMentor.ToUpper());
		}
		try
		{
			if (typeTutorial.Length == 0 || typeTutorial.Contains("-"))
			{
				_typeTutorial = TutorialManager.Tutorials.NO_TUTORIAL;
			}
			else
			{
				object obj = Enum.Parse(typeof(TutorialManager.Tutorials), typeTutorial.ToUpper());
				if (obj != null)
				{
					_typeTutorial = (TutorialManager.Tutorials)(int)obj;
				}
				else
				{
					_typeTutorial = TutorialManager.Tutorials.DRAGON_UPGRADE;
				}
			}
		}
		catch
		{
		}
		_nameElementToPoint = nameElementToPoint;
		_position = position;
		_rotation = rotation;
		_funnelId = funnelId;
		_offsetPositionMentor = offsetPositionMentor;
		_parameters = parameters;
		_rootTutorial = rootTutorial;
		_enabled = enabled;
	}
}
