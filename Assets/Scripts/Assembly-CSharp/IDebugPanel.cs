using System.Collections.Generic;
using UnityEngine;

public abstract class IDebugPanel
{
	protected class DebugButtonInfo
	{
		public string Text;

		public Color Color;

		public Function Func;

		public int IntParam;

		public DebugButtonInfo(string text, Color color, Function function, int param = 0)
		{
			Text = text;
			Color = color;
			Func = function;
			IntParam = param;
		}
	}

	protected delegate void Function(DebugButtonInfo buttonInfo);

	protected AdminPanel _rootPanel;

	protected IDebugPanel _parentPanel;

	public IDebugPanel()
	{
		_rootPanel = null;
		_parentPanel = null;
	}

	protected IDebugPanel(AdminPanel rootPanel, IDebugPanel parentPanel)
	{
		_rootPanel = rootPanel;
		_parentPanel = parentPanel;
	}

	public abstract void Start();

	public abstract void OnDestroy();

	public abstract void OnEnable();

	public abstract void OnDisable();

	public abstract void Update();

	public abstract void OnGUI();

	public virtual bool RequiresScrollView()
	{
		return true;
	}

	public void Back()
	{
		if (_rootPanel != null && _parentPanel != null)
		{
			_rootPanel.SetCurrentPanel(_parentPanel);
		}
	}

	protected static void OnGUIButtonList(List<DebugButtonInfo> buttons, AdminPanel rootPanel, IDebugPanel parentPanel, int width = 200, int height = 40)
	{
		foreach (DebugButtonInfo button in buttons)
		{
			GUILayout.BeginHorizontal();
			GUI.color = button.Color;
			if (GUILayout.Button(button.Text, GUILayout.Width(width), GUILayout.Height(height)))
			{
				button.Func(button);
			}
			GUI.color = Color.white;
			GUILayout.EndHorizontal();
		}
	}
}
