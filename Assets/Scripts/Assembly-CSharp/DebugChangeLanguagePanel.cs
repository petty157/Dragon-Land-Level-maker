using System.Collections.Generic;
using UnityEngine;

public class DebugChangeLanguagePanel : IDebugPanel
{
	private List<DebugButtonInfo> _buttons;

	public DebugChangeLanguagePanel(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
	}

	public override void OnEnable()
	{
		_buttons = new List<DebugButtonInfo>();
		if (ServiceLocator.Instance.LocalizationManager != null)
		{
			for (int i = 0; i < ServiceLocator.Instance.LocalizationManager.SupportedLanguages.Length; i++)
			{
				_buttons.Add(new DebugButtonInfo(ServiceLocator.Instance.LocalizationManager.SupportedLanguages[i], Color.white, SetLanguage, i));
			}
		}
	}

	public override void OnDestroy()
	{
	}

	public override void Start()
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
	}

	private void SetLanguage(DebugButtonInfo buttonInfo)
	{
		ServiceLocator.Instance.LocalizationManager.ChangeLanguage(buttonInfo.Text);
	}
}
