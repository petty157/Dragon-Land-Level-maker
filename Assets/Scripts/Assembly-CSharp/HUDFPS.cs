using System;
using System.Collections;
using UnityEngine;

[AddComponentMenu("Utilities/HUDFPS")]
public class HUDFPS : MonoBehaviour
{
	[Flags]
	private enum WarningLevel
	{
		None = 0,
		Low = 1,
		Medium = 2,
		High = 4
	}

	public bool updateColor = true;

	public bool allowDrag;

	public float frequency = 1f;

	public int nbDecimal = 1;

	private float accum;

	private int frames;

	private int avg;

	private int min;

	private int max;

	private int total;

	private int count;

	private Color color = Color.white;

	private string sFPS = string.Empty;

	private string sFPSAvg = string.Empty;

	private string sFPSMin = string.Empty;

	private string sFPSMax = string.Empty;

	private string sDrawCalls = string.Empty;

	private GUIStyle style;

	private Rect currentRect = new Rect(25f, (float)Screen.height * 0.15f, 150f, 100f);

	private Rect standardRect = new Rect(25f, (float)Screen.height * 0.15f, 150f, 100f);

	private Rect warningRect = new Rect(25f, (float)Screen.height * 0.15f, 200f, 150f);

	private Rect errorRect = new Rect(25f, (float)Screen.height * 0.15f, 250f, 250f);

	private void Start()
	{
		IGameController.LevelStartEvent += Reset;
		IGameController.LevelEndEvent += ComputeFPSStats;
		Reset();
		StartCoroutine(FPS());
	}

	private void Update()
	{
		accum += Time.timeScale / Time.deltaTime;
		frames++;
	}

	private IEnumerator FPS()
	{
		while (true)
		{
			float fps = accum / (float)frames;
			if (fps > 0f)
			{
				sFPS = fps.ToString("f" + Mathf.Clamp(nbDecimal, 0, 10));
				UpdateDrawValues(fps, 0u);
				min = Mathf.Min(min, (int)fps);
				max = Mathf.Max(max, (int)fps);
				total += (int)fps;
				count++;
			}
			accum = 0f;
			frames = 0;
			yield return new WaitForSeconds(frequency);
		}
	}

	private void UpdateDrawValues(float fps, uint drawCalls)
	{
		WarningLevel warningDrawCalls = ((drawCalls <= 100) ? WarningLevel.Low : ((drawCalls >= 120) ? WarningLevel.High : WarningLevel.Medium));
		WarningLevel warningFPS = ((fps > 27f) ? WarningLevel.Low : ((!(fps > 23f)) ? WarningLevel.High : WarningLevel.Medium));
		WarningLevel warningResult = GetWarningResult(warningDrawCalls, warningFPS);
		color = GetWarningColor(warningResult);
		currentRect = GetWarningRect(warningResult);
	}

	private static WarningLevel GetWarningResult(WarningLevel warningDrawCalls, WarningLevel warningFPS)
	{
		WarningLevel warningLevel = warningDrawCalls | warningFPS;
		if ((WarningLevel.High & warningLevel) == WarningLevel.High)
		{
			return WarningLevel.High;
		}
		if ((WarningLevel.Medium & warningLevel) == WarningLevel.Medium)
		{
			return WarningLevel.Medium;
		}
		return WarningLevel.Low;
	}

	private static Color GetWarningColor(WarningLevel warningLevel)
	{
		switch (warningLevel)
		{
		case WarningLevel.Low:
			return Color.green;
		case WarningLevel.Medium:
			return Color.yellow;
		case WarningLevel.High:
			return Color.red;
		default:
			return Color.green;
		}
	}

	private Rect GetWarningRect(WarningLevel warningLevel)
	{
		switch (warningLevel)
		{
		case WarningLevel.Low:
			return standardRect;
		case WarningLevel.Medium:
			return warningRect;
		case WarningLevel.High:
			return errorRect;
		default:
			return standardRect;
		}
	}

	private void OnGUI()
	{
		if (style == null)
		{
			style = new GUIStyle(GUI.skin.label);
			style.normal.textColor = Color.white;
			style.alignment = TextAnchor.MiddleCenter;
		}
		GUI.color = ((!updateColor) ? Color.white : color);
		GUI.Window(0, currentRect, DoMyWindow, string.Empty);
	}

	private void DoMyWindow(int windowID)
	{
		string text = string.Format("FPS:{0} DrawCalls:{1}\nAvg:{2} Min:{3} Max:{4}", sFPS, sDrawCalls, sFPSAvg, sFPSMin, sFPSMax);
		GUI.Label(new Rect(0f, 0f, currentRect.width, currentRect.height), text, style);
		if (allowDrag)
		{
			GUI.DragWindow(new Rect(0f, 0f, Screen.width, Screen.height));
		}
	}

	private void Reset()
	{
		avg = 0;
		min = 120;
		max = 0;
		total = 0;
		count = 0;
		UpdateFPSStats();
	}

	private void ComputeFPSStats()
	{
		avg = ((count <= 0 || total <= 0) ? 30 : (total / count));
		UpdateFPSStats();
	}

	private void UpdateFPSStats()
	{
		sFPSAvg = avg.ToString();
		sFPSMin = min.ToString();
		sFPSMax = max.ToString();
	}
}
