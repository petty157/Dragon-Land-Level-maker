using System;

public class TutorialConfigData
{
	private int _idConfigTutorial = -1;

	private int _idRootTutorial = -1;

	private TutorialManager.Tutorials _typeTutorial = TutorialManager.Tutorials.NO_TUTORIAL;

	public int IdConfigTutorial
	{
		get
		{
			return _idConfigTutorial;
		}
	}

	public int IdRootTutorial
	{
		get
		{
			return _idRootTutorial;
		}
	}

	public TutorialManager.Tutorials TypeTutorial
	{
		get
		{
			return _typeTutorial;
		}
	}

	public TutorialConfigData(int idConfig, int idRoot, string typeTutorial)
	{
		_idConfigTutorial = idConfig;
		_idRootTutorial = idRoot;
		try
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
		catch
		{
		}
	}
}
