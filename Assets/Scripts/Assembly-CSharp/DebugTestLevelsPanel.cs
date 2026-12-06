using System.Collections.Generic;
using UnityEngine;

public class DebugTestLevelsPanel : IDebugPanel
{
	private List<DebugButtonInfo> _buttons;

	public DebugTestLevelsPanel(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
	}

	public override void Start()
	{
		_buttons = new List<DebugButtonInfo>();
	}

	public override void OnDestroy()
	{
	}

	public override void OnEnable()
	{
		_buttons.Clear();
		List<string> testLevels = GameData.Instance.GetTestLevels();
		for (int i = 0; i < testLevels.Count; i++)
		{
			_buttons.Add(new DebugButtonInfo(testLevels[i], Color.white, LoadTestLevel, i));
		}
	}

	public override void OnDisable()
	{
	}

	public override void Update()
	{
	}

	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(_buttons, _rootPanel, _parentPanel, 300);
	}

	private void LoadTestLevel(DebugButtonInfo button)
	{
		string text = GameData.Instance.GetTestLevels()[button.IntParam];
		if (text.Substring(0, 3) == "chg")
		{
			GameObject gameObject = new GameObject();
			gameObject.name = "MicroLevelLoader";
			AdminLoadChallengeLevel adminLoadChallengeLevel = gameObject.AddComponent<AdminLoadChallengeLevel>();
			adminLoadChallengeLevel.SceneName = text;
			Object.DontDestroyOnLoad(gameObject);
		}
		ServiceLocator.Instance.LoadingManager.LoadLevelAsyncBundle(text, false);
	}
}
