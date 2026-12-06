using System.Collections.Generic;
using UnityEngine;

public class DebugUnityPanel : IDebugPanel
{
	private const float _resMin = 0.1f;

	private const float _resStep = 0.05f;

	private List<DebugButtonInfo> _buttons;

	private Vector2 _originalSize;

	private float _resValue = 1f;

	public DebugUnityPanel(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
	}

	public override void Start()
	{
		_originalSize = new Vector2(Screen.width, Screen.height);
		_buttons = new List<DebugButtonInfo>();
		_buttons.Add(new DebugButtonInfo("Clean Cache", Color.white, CleanCache));
		_buttons.Add(new DebugButtonInfo("Force Crash", Color.white, ForceCrash));
		_buttons.Add(new DebugButtonInfo("Force Exception", Color.white, ForceException));
		_buttons.Add(new DebugButtonInfo("Delete Player Prefs", Color.white, DeletePlayerPrefs));
		_buttons.Add(new DebugButtonInfo("Trigger Will Go Background", Color.white, TriggerWillGoBackground));
		_buttons.Add(new DebugButtonInfo("Texture Quality FullRes", Color.white, TextureQualityFullRes));
		_buttons.Add(new DebugButtonInfo("Texture Quality HalfRes", Color.white, TextureQualityHalfRes));
		_buttons.Add(new DebugButtonInfo("Texture Quality QuarterRes", Color.white, TextureQualityQuarterRes));
		_buttons.Add(new DebugButtonInfo("Texture Quality EightRes", Color.white, TextureQualityEightRes));
	}

	public override void OnDestroy()
	{
	}

	public override void OnEnable()
	{
	}

	public override void OnDisable()
	{
	}

	public override void Update()
	{
	}

	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(_buttons, _rootPanel, _parentPanel);
		GUIStyle gUIStyle = new GUIStyle(GUI.skin.label);
		gUIStyle.fontSize = 14;
		gUIStyle.fontStyle = FontStyle.Bold;
		GUILayout.Label("Screen Resolution", gUIStyle);
		float num = GUILayout.HorizontalSlider(_resValue, 0.1f, 1f);
		GUILayout.BeginHorizontal();
		if (GUILayout.Button(string.Format("+{0}%", 5)))
		{
			num += 0.05f;
		}
		if (GUILayout.Button(string.Format("-{0}%", 5)))
		{
			num -= 0.05f;
		}
		GUILayout.EndHorizontal();
		num = Mathf.Clamp(num, 0.1f, 1f);
		int num2 = (int)(_originalSize.x * _resValue);
		int num3 = (int)(_originalSize.y * _resValue);
		GUILayout.Label(string.Format("{0}% {1}x{2}", (int)(num * 100f), num2, num3));
		if (num != _resValue)
		{
			Screen.SetResolution(num2, num3, true);
			_resValue = num;
		}
	}

	private void CleanCache(DebugButtonInfo buttonInfo)
	{
		if (!Caching.CleanCache())
		{
			Debug.LogWarning("CleanCache failed.");
		}
	}

	private void ForceCrash(DebugButtonInfo buttonInfo)
	{
		ServiceLocator.Instance.CrashReporter.ForceCrash();
	}

	private void ForceException(DebugButtonInfo buttonInfo)
	{
		GameObject gameObject = null;
		gameObject.name = string.Empty;
	}

	private void DeletePlayerPrefs(DebugButtonInfo buttonInfo)
	{
		PlayerPrefs.DeleteAll();
		PlayerPrefs.Save();
	}

	private void DeleteEditorPrefs(DebugButtonInfo buttonInfo)
	{
	}

	private void TriggerWillGoBackground(DebugButtonInfo buttonInfo)
	{
		ServiceLocator.Instance.AppEvents.TriggerWillGoBackground();
	}

	private void TextureQualityFullRes(DebugButtonInfo buttonInfo)
	{
		QualitySettings.masterTextureLimit = 0;
	}

	private void TextureQualityHalfRes(DebugButtonInfo buttonInfo)
	{
		QualitySettings.masterTextureLimit = 1;
	}

	private void TextureQualityQuarterRes(DebugButtonInfo buttonInfo)
	{
		QualitySettings.masterTextureLimit = 2;
	}

	private void TextureQualityEightRes(DebugButtonInfo buttonInfo)
	{
		QualitySettings.masterTextureLimit = 3;
	}
}
