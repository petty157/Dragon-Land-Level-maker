using System;
using UnityEngine;

/// <summary>
/// Settings popup tabs: GENERAL | GRAPHICS | OTHER.
/// GENERAL = stock NGUI content; GRAPHICS / OTHER = IMGUI panels over the same chrome.
/// </summary>
public class DL_SettingsGraphicsHost : MonoBehaviour
{
	private static int[] FpsOptions;

	/// <summary>0 = General, 1 = Graphics, 2 = Other</summary>
	private int _tab;

	private GameObject _contentContainer;

	private bool _inited;

	private Vector2 _scroll;

	private Vector2 _otherScroll;

	private string _listeningPref;

	private GUIStyle _labelStyle;

	private GUIStyle _btnStyle;

	private GUIStyle _btnActiveStyle;

	private GUIStyle _tabSelectedStyle;

	private GUIStyle _tabIdleStyle;

	private Texture2D _panelBg;

	private Texture2D _btnBg;

	private Texture2D _btnActiveBg;

	private Texture2D _tabSelectedBg;

	private Texture2D _tabIdleBg;

	private bool _stylesClassic;

	private bool _stylesDirty;

	private void Start()
	{
		EnsureFpsOptions();
		InitUi();
	}

	private void OnEnable()
	{
		try
		{
			InitUi();
		}
		catch (Exception ex)
		{
			Debug.LogError("DL_SettingsGraphicsHost.OnEnable: " + ex.Message);
		}
	}

	private void Update()
	{
		// Natural wheel; BeginScrollView must have fixed Height or Update deltas get clamped to 0.
		if (!_inited || (_tab != 1 && _tab != 2))
			return;
		float wheel = Input.GetAxis("Mouse ScrollWheel");
		if (Mathf.Abs(wheel) < 0.0001f)
			return;
		float dy = -wheel * 140f;
		if (_tab == 1)
			_scroll.y += dy;
		else
			_otherScroll.y += dy;
	}

	private static void EnsureFpsOptions()
	{
		if (FpsOptions == null)
		{
			FpsOptions = new int[6];
			FpsOptions[0] = 30;
			FpsOptions[1] = 60;
			FpsOptions[2] = 90;
			FpsOptions[3] = 120;
			FpsOptions[4] = 144;
			FpsOptions[5] = -1;
		}
	}

	private void InitUi()
	{
		if (_inited)
		{
			return;
		}
		_inited = true;
		DL_GraphicsPrefs.RepairResolutionOnce();
		Transform transform = FindDeepChild(base.transform, "SettingsContainer");
		if (transform != null)
		{
			Transform transform2 = transform.Find("ContentContainer");
			if (transform2 == null)
			{
				transform2 = FindDeepChild(transform, "ContentContainer");
			}
			if (transform2 != null)
			{
				_contentContainer = transform2.gameObject;
			}
		}
		HideTitleLabels(base.transform);
		ShowGeneral();
	}

	private static void HideTitleLabels(Transform root)
	{
		// Exact TitleLabel only. Do NOT hide "Label - Info" — language list / chooser
		// rows reuse that name and StartsWith("Title") previously blanked the chooser.
		Transform title = FindDeepChild(root, "TitleLabel");
		if (title != null)
			title.gameObject.SetActive(false);
	}

	private static Transform FindDeepChild(Transform parent, string name)
	{
		if (parent.name == name)
		{
			return parent;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			Transform transform = FindDeepChild(parent.GetChild(i), name);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	private void ShowGeneral()
	{
		_tab = 0;
		_listeningPref = null;
		if (_contentContainer != null)
		{
			_contentContainer.SetActive(true);
		}
		FixLanguageDropdownLabels();
	}

	private void LateUpdate()
	{
		if (!_inited || _tab != 0)
			return;
		FixLanguageDropdownLabels();
	}

	/// <summary>
	/// Language chooser went blank (white-on-white / deactivated labels) after tab work.
	/// Re-enable + force readable colors on languagePopupLabel and DropDown rows.
	/// </summary>
	private void FixLanguageDropdownLabels()
	{
		try
		{
			PopUpEffectSettings pes = GetComponent<PopUpEffectSettings>();
			if (pes == null)
				pes = GetComponentInParent<PopUpEffectSettings>();
			if (pes == null)
				pes = GetComponentInChildren<PopUpEffectSettings>(true);

			if (pes != null && pes.languagePopupLabel != null)
				MakeLabelReadable(pes.languagePopupLabel);

			if (pes != null && pes.DropDown != null)
			{
				MakeLabelsReadableUnder(pes.DropDown.transform);
				if (pes.DropDown.BaseGameObject != null)
					MakeLabelsReadableUnder(pes.DropDown.BaseGameObject.transform);
			}

			// Fallback by common names if fields are null / renamed.
			string[] names = new string[] { "DropDown", "DropDownLanguage", "LanguagePopup", "ContainerDropDown" };
			for (int n = 0; n < names.Length; n++)
			{
				Transform t = FindDeepChild(base.transform, names[n]);
				if (t != null)
					MakeLabelsReadableUnder(t);
			}
		}
		catch (Exception)
		{
		}
	}

	private static void MakeLabelsReadableUnder(Transform root)
	{
		if (root == null)
			return;
		UILabel[] labels = root.GetComponentsInChildren<UILabel>(true);
		if (labels == null)
			return;
		for (int i = 0; i < labels.Length; i++)
			MakeLabelReadable(labels[i]);
	}

	private static void MakeLabelReadable(UILabel lab)
	{
		if (lab == null)
			return;
		lab.gameObject.SetActive(true);
		lab.enabled = true;
		lab.alpha = 1f;
		Color c = lab.color;
		// White / near-white on the white settings chrome → force dark.
		if (c.r > 0.75f && c.g > 0.75f && c.b > 0.75f)
			lab.color = new Color(0.12f, 0.12f, 0.14f, 1f);
	}

	private void ShowGraphics()
	{
		_tab = 1;
		_listeningPref = null;
		if (_contentContainer != null)
		{
			_contentContainer.SetActive(false);
		}
	}

	private void ShowOther()
	{
		_tab = 2;
		_listeningPref = null;
		if (_contentContainer != null)
		{
			_contentContainer.SetActive(false);
		}
	}

	private void EnsureStyles()
	{
		bool classic = Apk03SettingsRuntime.GetUiStyle() == 1;
		if (_labelStyle != null && !_stylesDirty && _stylesClassic == classic)
		{
			return;
		}
		_stylesDirty = false;
		_stylesClassic = classic;
		if (GUI.skin == null)
		{
			return;
		}
		try
		{
			if (classic)
			{
				_panelBg = MakeTex(8, 8, new Color(0.16f, 0.18f, 0.22f, 0.94f));
				_btnBg = MakeTex(8, 8, new Color(0.32f, 0.34f, 0.38f, 1f));
				_btnActiveBg = MakeTex(8, 8, new Color(0.55f, 0.42f, 0.18f, 1f));
				_tabSelectedBg = MakeTex(8, 8, new Color(0.45f, 0.35f, 0.15f, 1f));
				_tabIdleBg = MakeTex(8, 8, new Color(0.75f, 0.75f, 0.78f, 1f));
			}
			else
			{
				_panelBg = MakeTex(8, 8, new Color(0.12f, 0.14f, 0.2f, 0.96f));
				_btnBg = MakeTex(8, 8, new Color(0.22f, 0.26f, 0.36f, 1f));
				_btnActiveBg = MakeTex(8, 8, new Color(0.28f, 0.48f, 0.88f, 1f));
				_tabSelectedBg = MakeTex(8, 8, new Color(0.22f, 0.48f, 0.92f, 1f));
				_tabIdleBg = MakeTex(8, 8, new Color(0.94f, 0.94f, 0.97f, 1f));
			}
			_labelStyle = new GUIStyle(GUI.skin.label);
			_labelStyle.fontSize = classic ? 20 : 18;
			_labelStyle.wordWrap = true;
			_labelStyle.normal.textColor = new Color(0.95f, 0.96f, 0.98f, 1f);
			_btnStyle = new GUIStyle(GUI.skin.button);
			_btnStyle.fontSize = classic ? 18 : 17;
			_btnStyle.alignment = TextAnchor.MiddleCenter;
			_btnStyle.padding = new RectOffset(8, 8, 6, 6);
			_btnStyle.normal.background = _btnBg;
			_btnStyle.hover.background = _btnBg;
			_btnStyle.active.background = _btnActiveBg;
			_btnStyle.normal.textColor = Color.white;
			_btnActiveStyle = new GUIStyle(_btnStyle);
			_btnActiveStyle.normal.background = _btnActiveBg;
			_btnActiveStyle.hover.background = _btnActiveBg;
			_tabSelectedStyle = new GUIStyle(GUI.skin.button);
			_tabSelectedStyle.fontSize = 18;
			_tabSelectedStyle.fontStyle = FontStyle.Bold;
			_tabSelectedStyle.normal.background = _tabSelectedBg;
			_tabSelectedStyle.hover.background = _tabSelectedBg;
			_tabSelectedStyle.active.background = _tabSelectedBg;
			_tabSelectedStyle.normal.textColor = Color.white;
			_tabIdleStyle = new GUIStyle(GUI.skin.button);
			_tabIdleStyle.fontSize = 18;
			_tabIdleStyle.fontStyle = FontStyle.Bold;
			_tabIdleStyle.normal.background = _tabIdleBg;
			_tabIdleStyle.hover.background = _tabIdleBg;
			_tabIdleStyle.active.background = _tabIdleBg;
			_tabIdleStyle.normal.textColor = classic
				? new Color(0.15f, 0.15f, 0.18f, 1f)
				: new Color(0.18f, 0.24f, 0.4f, 1f);
		}
		catch (Exception)
		{
			_stylesDirty = true;
		}
	}

	private static Texture2D MakeTex(int w, int h, Color col)
	{
		Texture2D texture2D = new Texture2D(w, h, TextureFormat.RGBA32, false);
		Color[] array = new Color[w * h];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = col;
		}
		texture2D.SetPixels(array);
		texture2D.Apply();
		return texture2D;
	}

	private void OnGUI()
	{
		if (!_inited)
		{
			return;
		}
		EnsureStyles();
		if (_labelStyle == null || _btnStyle == null || _btnActiveStyle == null)
		{
			return;
		}
		float num = (float)Screen.height / 720f;
		if (num < 0.5f)
		{
			num = 0.5f;
		}
		Matrix4x4 matrix = GUI.matrix;
		GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(num, num, 1f));
		float num2 = (float)Screen.width / num;
		float h = (float)Screen.height / num;
		float tabW = 168f;
		float height = 42f;
		float y = 64f;
		float gap = 8f;
		float num4 = (num2 - tabW * 3f - gap * 2f) * 0.5f;
		if (GUI.Button(new Rect(num4, y, tabW, height), "GENERAL", (_tab == 0) ? _tabSelectedStyle : _tabIdleStyle))
		{
			ShowGeneral();
		}
		if (GUI.Button(new Rect(num4 + tabW + gap, y, tabW, height), "GRAPHICS", (_tab == 1) ? _tabSelectedStyle : _tabIdleStyle))
		{
			ShowGraphics();
		}
		if (GUI.Button(new Rect(num4 + (tabW + gap) * 2f, y, tabW, height), "OTHER", (_tab == 2) ? _tabSelectedStyle : _tabIdleStyle))
		{
			ShowOther();
		}
		if (_tab == 1)
		{
			DrawPanel(num2, h, true);
		}
		else if (_tab == 2)
		{
			DrawPanel(num2, h, false);
		}
		GUI.matrix = matrix;
		if (_listeningPref != null)
		{
			PollRebind();
		}
	}

	private static int BindDefault(int index)
	{
		switch (index)
		{
			case 0: return 119;
			case 1: return 115;
			case 2: return 97;
			case 3: return 100;
			case 4: return 32;
			case 5: return 304;
			case 6: return 101;
			default: return 0;
		}
	}

	/// <summary>Sized to stay inside the NGUI settings chrome (no bottom overflow).</summary>
	private void BeginSettingsPanel(float w, float h, out Rect area)
	{
		// Fill most of the white settings chrome (logical 720h space).
		float panelW = Mathf.Min(640f, w * 0.78f);
		float panelH = Mathf.Min(520f, h - 150f);
		if (panelH < 360f)
		{
			panelH = Mathf.Min(360f, h - 120f);
		}
		float x = (w - panelW) * 0.5f;
		float y = 108f;
		Rect outer = new Rect(x, y, panelW, panelH);
		GUI.DrawTexture(outer, _panelBg);
		area = new Rect(x + 12f, y + 10f, panelW - 24f, panelH - 20f);
	}

	private void DrawPanel(float w, float h, bool graphics)
	{
		Rect area;
		BeginSettingsPanel(w, h, out area);
		GUILayout.BeginArea(area);
		// Explicit viewport size (same contract as AdminPanel) so content can scroll.
		if (graphics)
		{
			_scroll = GUILayout.BeginScrollView(_scroll, false, true, GUILayout.Width(area.width), GUILayout.Height(area.height));
			DrawGraphicsContents();
		}
		else
		{
			_otherScroll = GUILayout.BeginScrollView(_otherScroll, false, true, GUILayout.Width(area.width), GUILayout.Height(area.height));
			DrawOtherContents();
		}
		GUILayout.EndScrollView();
		GUILayout.EndArea();
	}

	private void DrawOtherContents()
	{
		GUILayout.Label("Controls", _labelStyle);
		GUILayout.Space(4f);

		DL_KeyboardLayoutType curLayout = DL_KeyboardLayout.GetActiveLayout();
		string layoutBtnText = "Keyboard Layout · " + curLayout.ToString() + " (Auto / QWERTY / AZERTY / QWERTZ)";
		if (GUILayout.Button(layoutBtnText, _btnActiveStyle, GUILayout.Height(36f)))
		{
			int next = ((int)curLayout + 1) % 4;
			DL_KeyboardLayout.SetActiveLayout((DL_KeyboardLayoutType)next);
		}

		bool classic = Apk03SettingsRuntime.GetUiStyle() == 1;
		if (GUILayout.Button(classic ? "UI style · Classic Android" : "UI style · Modern (iOS-clean)", _btnActiveStyle, GUILayout.Height(36f)))
		{
			Apk03SettingsRuntime.CycleUiStyle();
			_stylesDirty = true;
		}

		GUILayout.Space(6f);
		// Manual only: always show touch OR always hide. No keyboard auto-hide.
		bool hideTouch = PlayerPrefs.GetInt(Apk03SettingsRuntime.PrefForceHide, 0) != 0;
		if (GUILayout.Button(hideTouch ? "Touch controls · HIDDEN" : "Touch controls · SHOWN", hideTouch ? _btnActiveStyle : _btnStyle, GUILayout.Height(36f)))
		{
			PlayerPrefs.SetInt(Apk03SettingsRuntime.PrefForceHide, hideTouch ? 0 : 1);
			PlayerPrefs.SetInt(Apk03SettingsRuntime.PrefHideTouch, 0);
			PlayerPrefs.Save();
		}

		GUILayout.Space(6f);
		bool timersOn = Apk03SettingsRuntime.CampaignTimersPrefEnabled();
		if (GUILayout.Button(timersOn ? "Campaign timers · ON" : "Campaign timers · OFF", timersOn ? _btnActiveStyle : _btnStyle, GUILayout.Height(36f)))
		{
			Apk03SettingsRuntime.ToggleCampaignTimersPref();
		}

		// Exact DebugJoystickPanel tab options (stock toggles / size switches — not a remake).
		GUILayout.Space(8f);
		GUILayout.Label("Joystick", _labelStyle);
		string[] joyBtns = new string[]
		{
			"Joystick Last Position Active",
			"Joystick Hat 1.0",
			"Joystick Hat 1.5",
			"Joystick Big",
			"Joystick Medium",
			"Joystick Small",
			"Joystick Visible",
			"Joystick Opacity",
			"Joystick Anchored",
			"Joystick Disappear",
			"Joystick Follow Delay",
			"Joystick Limits",
			"Joystick Limit X",
			"Joystick Limit Y",
			"Joystick Magnet",
			"Joystick Static",
			"Joystick Dinamic"
		};
		for (int j = 0; j < joyBtns.Length; j++)
		{
			if (GUILayout.Button(joyBtns[j], _btnStyle, GUILayout.Height(32f)))
				InvokeAdminJoy(joyBtns[j]);
		}

		GUILayout.Space(8f);
		GUILayout.Label("Keybinds — tap, then press a key", _labelStyle);
		string[] bindOrder = new string[]
		{
			Apk03SettingsRuntime.PrefKeyUp,
			Apk03SettingsRuntime.PrefKeyDown,
			Apk03SettingsRuntime.PrefKeyLeft,
			Apk03SettingsRuntime.PrefKeyRight,
			Apk03SettingsRuntime.PrefKeyJump,
			Apk03SettingsRuntime.PrefKeyBoost,
			Apk03SettingsRuntime.PrefKeyAttack
		};
		string[] bindLabels = new string[]
		{
			"Up", "Down", "Left", "Right", "Jump", "Special (Shift)", "Attack (E)"
		};
		for (int i = 0; i < bindOrder.Length; i++)
		{
			int code = PlayerPrefs.GetInt(bindOrder[i], BindDefault(i));
			string listening = (_listeningPref == bindOrder[i]) ? " …" : "";
			if (GUILayout.Button(bindLabels[i] + "  ·  " + ((KeyCode)code) + listening, _btnStyle, GUILayout.Height(34f)))
			{
				_listeningPref = bindOrder[i];
			}
		}
		if (GUILayout.Button("Reset keybinds", _btnStyle, GUILayout.Height(36f)))
		{
			for (int i = 0; i < bindOrder.Length; i++)
			{
				PlayerPrefs.SetInt(bindOrder[i], BindDefault(i));
			}
			PlayerPrefs.Save();
			_listeningPref = null;
			Apk03SettingsRuntime.ResetKeybindCache();
			Apk03SettingsRuntime.ApplyKeybindsFromPrefs();
		}

		GUILayout.Space(6f);
		if (GUILayout.Button("Reset Other defaults", _btnActiveStyle, GUILayout.Height(36f)))
		{
			Apk03SettingsRuntime.ResetOtherDefaults();
			_listeningPref = null;
		}
	}

	private static void InvokeAdminJoy(string label)
	{
		if (label == "Joystick Last Position Active") Apk03SettingsRuntime.AdminJoyLastPosition();
		else if (label == "Joystick Hat 1.0") Apk03SettingsRuntime.AdminJoyHat10();
		else if (label == "Joystick Hat 1.5") Apk03SettingsRuntime.AdminJoyHat15();
		else if (label == "Joystick Big") Apk03SettingsRuntime.AdminJoyBig();
		else if (label == "Joystick Medium") Apk03SettingsRuntime.AdminJoyMedium();
		else if (label == "Joystick Small") Apk03SettingsRuntime.AdminJoySmall();
		else if (label == "Joystick Visible") Apk03SettingsRuntime.AdminJoyVisible();
		else if (label == "Joystick Opacity") Apk03SettingsRuntime.AdminJoyOpacity();
		else if (label == "Joystick Anchored") Apk03SettingsRuntime.AdminJoyAnchored();
		else if (label == "Joystick Disappear") Apk03SettingsRuntime.AdminJoyDisappear();
		else if (label == "Joystick Follow Delay") Apk03SettingsRuntime.AdminJoyFollowDelay();
		else if (label == "Joystick Limits") Apk03SettingsRuntime.AdminJoyLimits();
		else if (label == "Joystick Limit X") Apk03SettingsRuntime.AdminJoyIncreaseX();
		else if (label == "Joystick Limit Y") Apk03SettingsRuntime.AdminJoyIncreaseY();
		else if (label == "Joystick Magnet") Apk03SettingsRuntime.AdminJoyMagnet();
		else if (label == "Joystick Static") Apk03SettingsRuntime.AdminJoyStatic();
		else if (label == "Joystick Dinamic") Apk03SettingsRuntime.AdminJoyDynamic();
	}

	private void PollRebind()
	{
		if (!Input.anyKeyDown)
		{
			return;
		}
		for (int k = 0; k < 512; k++)
		{
			if (!Input.GetKeyDown((KeyCode)k))
			{
				continue;
			}
			if (k == (int)KeyCode.Escape || k == (int)KeyCode.Mouse0 || k == (int)KeyCode.Mouse1)
			{
				_listeningPref = null;
				return;
			}
			PlayerPrefs.SetInt(_listeningPref, k);
			PlayerPrefs.Save();
			_listeningPref = null;
			Apk03SettingsRuntime.ResetKeybindCache();
			Apk03SettingsRuntime.ApplyKeybindsFromPrefs();
			return;
		}
	}

	private void DrawGraphicsContents()
	{
		GUILayout.Label("Graphics", _labelStyle);
		GUILayout.Space(4f);
		if (GUILayout.Button("ULTRA PRESET (best look)", _btnActiveStyle, GUILayout.Height(40f)))
		{
			DL_GraphicsPrefs.ApplyUltraPreset();
		}
		GUILayout.Label("Full res + AA8 + aniso + soft veg + shadows + LOD + 4-bone skin", _labelStyle);
		GUILayout.Space(6f);
		GUILayout.Label("Render scale", _labelStyle);
		GUILayout.BeginHorizontal();
		bool renderFull = DL_GraphicsPrefs.GetRenderFull();
		if (GUILayout.Button("Stock", (!renderFull) ? _btnActiveStyle : _btnStyle, GUILayout.Height(36f)))
		{
			DL_GraphicsPrefs.SetRenderFull(false);
		}
		if (GUILayout.Button("100% (sharp)", renderFull ? _btnActiveStyle : _btnStyle, GUILayout.Height(36f)))
		{
			DL_GraphicsPrefs.SetRenderFull(true);
		}
		GUILayout.EndHorizontal();
		if (Apk03SettingsRuntime.NeedsRestartForResolution())
		{
			GUILayout.Space(4f);
			GUILayout.Label("Restart the game for resolution to apply.", _labelStyle);
		}
		GUILayout.Space(6f);
		GUILayout.Label("Render distance", _labelStyle);
		GUILayout.BeginHorizontal();
		int cull = PlayerPrefs.GetInt(Apk03SettingsRuntime.PrefCull, 1);
		string[] cullLabels = new string[] { "Near", "Normal", "Far" };
		for (int i = 0; i < 3; i++)
		{
			if (GUILayout.Button(cullLabels[i], (i == cull) ? _btnActiveStyle : _btnStyle, GUILayout.Height(36f)))
			{
				Apk03SettingsRuntime.SetCullPreset(i);
			}
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(6f);
		GUILayout.Label("Frame rate", _labelStyle);
		GUILayout.BeginHorizontal();
		for (int i = 0; i < 3 && i < FpsOptions.Length; i++)
		{
			int num5 = FpsOptions[i];
			string text = ((num5 < 0) ? "Unlimited" : num5.ToString());
			if (num5 == Apk03SettingsRuntime.GetGamedataRecommendedFps())
			{
				text += " (rec)";
			}
			bool flag = Apk03SettingsRuntime.GetFpsPrefForUi() == num5;
			if (GUILayout.Button(text, flag ? _btnActiveStyle : _btnStyle, GUILayout.Height(34f)))
			{
				PlayerPrefs.SetInt("DL_GfxFps", num5);
				PlayerPrefs.SetInt("DL_GfxFpsUserSet", 1);
				PlayerPrefs.Save();
				Apk03SettingsRuntime.ApplyFpsNow(num5);
			}
		}
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		for (int i = 3; i < FpsOptions.Length; i++)
		{
			int num5 = FpsOptions[i];
			string text = ((num5 < 0) ? "Unlimited" : num5.ToString());
			if (num5 == Apk03SettingsRuntime.GetGamedataRecommendedFps())
			{
				text += " (rec)";
			}
			bool flag = Apk03SettingsRuntime.GetFpsPrefForUi() == num5;
			if (GUILayout.Button(text, flag ? _btnActiveStyle : _btnStyle, GUILayout.Height(34f)))
			{
				PlayerPrefs.SetInt("DL_GfxFps", num5);
				PlayerPrefs.SetInt("DL_GfxFpsUserSet", 1);
				PlayerPrefs.Save();
				Apk03SettingsRuntime.ApplyFpsNow(num5);
			}
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(6f);
		GUILayout.Label("VSync", _labelStyle);
		GUILayout.BeginHorizontal();
		bool flag2 = DL_GraphicsPrefs.GetVSync() != 0;
		if (GUILayout.Button("ON", flag2 ? _btnActiveStyle : _btnStyle, GUILayout.Height(34f), GUILayout.Width(110f)))
		{
			Apk03SettingsRuntime.ApplyVSyncNow(true);
		}
		if (GUILayout.Button("OFF", (!flag2) ? _btnActiveStyle : _btnStyle, GUILayout.Height(34f), GUILayout.Width(110f)))
		{
			Apk03SettingsRuntime.ApplyVSyncNow(false);
		}
		GUILayout.EndHorizontal();
		try
		{
			int panel = 60;
			try { panel = Screen.currentResolution.refreshRate; } catch { }
			if (panel <= 0) panel = 60;
			GUILayout.Label(
				"Live: target=" + Application.targetFrameRate
				+ "  vSync=" + QualitySettings.vSyncCount
				+ "  pref=" + PlayerPrefs.GetInt("DL_GfxFps", 0)
				+ "  panelHz=" + panel,
				_labelStyle);
		}
		catch
		{
		}
		GUILayout.Space(6f);
		GUILayout.Label("Anti-Aliasing", _labelStyle);
		GUILayout.BeginHorizontal();
		int aA = DL_GraphicsPrefs.GetAA();
		if (GUILayout.Button("Off", (aA == 0) ? _btnActiveStyle : _btnStyle, GUILayout.Height(34f)))
		{
			DL_GraphicsPrefs.SetAA(0);
		}
		if (GUILayout.Button("2x", (aA == 2) ? _btnActiveStyle : _btnStyle, GUILayout.Height(34f)))
		{
			DL_GraphicsPrefs.SetAA(2);
		}
		if (GUILayout.Button("4x", (aA == 4) ? _btnActiveStyle : _btnStyle, GUILayout.Height(34f)))
		{
			DL_GraphicsPrefs.SetAA(4);
		}
		if (GUILayout.Button("8x", (aA == 8) ? _btnActiveStyle : _btnStyle, GUILayout.Height(34f)))
		{
			DL_GraphicsPrefs.SetAA(8);
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(6f);
		GUILayout.Label("Texture quality", _labelStyle);
		GUILayout.BeginHorizontal();
		int texLimit = DL_GraphicsPrefs.GetTexLimit();
		string[] array = new string[4] { "Full", "Half", "Quarter", "Eighth" };
		for (int j = 0; j < 4; j++)
		{
			if (GUILayout.Button(array[j], (texLimit == j) ? _btnActiveStyle : _btnStyle, GUILayout.Height(34f)))
			{
				DL_GraphicsPrefs.SetTexLimit(j);
			}
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(6f);
		GUILayout.Label("Anisotropic filtering", _labelStyle);
		GUILayout.BeginHorizontal();
		int aniso = DL_GraphicsPrefs.GetAniso();
		if (GUILayout.Button("Off", (aniso == 0) ? _btnActiveStyle : _btnStyle, GUILayout.Height(34f)))
		{
			DL_GraphicsPrefs.SetAniso(0);
		}
		if (GUILayout.Button("On", (aniso == 1) ? _btnActiveStyle : _btnStyle, GUILayout.Height(34f)))
		{
			DL_GraphicsPrefs.SetAniso(1);
		}
		if (GUILayout.Button("Forced", (aniso == 2) ? _btnActiveStyle : _btnStyle, GUILayout.Height(34f)))
		{
			DL_GraphicsPrefs.SetAniso(2);
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(6f);
		GUILayout.Label("Soft vegetation", _labelStyle);
		GUILayout.BeginHorizontal();
		bool softVegetation = DL_GraphicsPrefs.GetSoftVegetation();
		if (GUILayout.Button("ON", softVegetation ? _btnActiveStyle : _btnStyle, GUILayout.Height(34f), GUILayout.Width(110f)))
		{
			DL_GraphicsPrefs.SetSoftVegetation(true);
		}
		if (GUILayout.Button("OFF", (!softVegetation) ? _btnActiveStyle : _btnStyle, GUILayout.Height(34f), GUILayout.Width(110f)))
		{
			DL_GraphicsPrefs.SetSoftVegetation(false);
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(6f);
		GUILayout.Label("Shadows", _labelStyle);
		GUILayout.BeginHorizontal();
		int shadows = DL_GraphicsPrefs.GetShadows();
		if (GUILayout.Button("Off", (shadows == 0) ? _btnActiveStyle : _btnStyle, GUILayout.Height(34f)))
		{
			DL_GraphicsPrefs.SetShadows(0);
		}
		if (GUILayout.Button("Med", (shadows == 1) ? _btnActiveStyle : _btnStyle, GUILayout.Height(34f)))
		{
			DL_GraphicsPrefs.SetShadows(1);
		}
		if (GUILayout.Button("High", (shadows == 2) ? _btnActiveStyle : _btnStyle, GUILayout.Height(34f)))
		{
			DL_GraphicsPrefs.SetShadows(2);
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(6f);
		GUILayout.Label("Model detail (LOD)", _labelStyle);
		GUILayout.BeginHorizontal();
		int lodTier = DL_GraphicsPrefs.GetLodTier();
		if (GUILayout.Button("Low", (lodTier == 0) ? _btnActiveStyle : _btnStyle, GUILayout.Height(34f)))
		{
			DL_GraphicsPrefs.SetLodTier(0);
		}
		if (GUILayout.Button("Normal", (lodTier == 1) ? _btnActiveStyle : _btnStyle, GUILayout.Height(34f)))
		{
			DL_GraphicsPrefs.SetLodTier(1);
		}
		if (GUILayout.Button("High", (lodTier == 2) ? _btnActiveStyle : _btnStyle, GUILayout.Height(34f)))
		{
			DL_GraphicsPrefs.SetLodTier(2);
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(6f);
		GUILayout.Label("Pixel lights", _labelStyle);
		GUILayout.BeginHorizontal();
		int lightsTier = DL_GraphicsPrefs.GetLightsTier();
		if (GUILayout.Button("Low", (lightsTier == 0) ? _btnActiveStyle : _btnStyle, GUILayout.Height(34f)))
		{
			DL_GraphicsPrefs.SetLightsTier(0);
		}
		if (GUILayout.Button("Med", (lightsTier == 1) ? _btnActiveStyle : _btnStyle, GUILayout.Height(34f)))
		{
			DL_GraphicsPrefs.SetLightsTier(1);
		}
		if (GUILayout.Button("High", (lightsTier == 2) ? _btnActiveStyle : _btnStyle, GUILayout.Height(34f)))
		{
			DL_GraphicsPrefs.SetLightsTier(2);
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(6f);
		GUILayout.Label("Dragon skin bones", _labelStyle);
		GUILayout.BeginHorizontal();
		int blendWeights = DL_GraphicsPrefs.GetBlendWeights();
		if (GUILayout.Button("1 bone", (blendWeights == 0) ? _btnActiveStyle : _btnStyle, GUILayout.Height(34f)))
		{
			DL_GraphicsPrefs.SetBlendWeights(0);
		}
		if (GUILayout.Button("2 bones", (blendWeights == 1) ? _btnActiveStyle : _btnStyle, GUILayout.Height(34f)))
		{
			DL_GraphicsPrefs.SetBlendWeights(1);
		}
		if (GUILayout.Button("4 bones", (blendWeights == 2) ? _btnActiveStyle : _btnStyle, GUILayout.Height(34f)))
		{
			DL_GraphicsPrefs.SetBlendWeights(2);
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(6f);
		GUILayout.Label("Realtime reflections", _labelStyle);
		GUILayout.BeginHorizontal();
		bool reflections = DL_GraphicsPrefs.GetReflections();
		if (GUILayout.Button("ON", reflections ? _btnActiveStyle : _btnStyle, GUILayout.Height(34f), GUILayout.Width(110f)))
		{
			DL_GraphicsPrefs.SetReflections(true);
		}
		if (GUILayout.Button("OFF", (!reflections) ? _btnActiveStyle : _btnStyle, GUILayout.Height(34f), GUILayout.Width(110f)))
		{
			DL_GraphicsPrefs.SetReflections(false);
		}
		GUILayout.EndHorizontal();
		GUILayout.Space(8f);
		GUILayout.Label(DL_GraphicsPrefs.StatusLine(), _labelStyle);
	}
}
