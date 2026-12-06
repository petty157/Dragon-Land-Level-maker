using UnityEngine;

public class DebugStatsPanel : IDebugPanel
{
	private int _frameRate;

	private int _count;

	private float[] _fps;

	public DebugStatsPanel(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
		_frameRate = 0;
		_count = 0;
		_fps = new float[30];
	}

	public override void Start()
	{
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
		if (_count >= 30)
		{
			float num = 0f;
			float[] fps = _fps;
			foreach (float num2 in fps)
			{
				num += num2;
			}
			_frameRate = (int)(num / (float)_fps.Length);
			_count = 0;
		}
		else
		{
			_fps[_count] = 1f / Time.deltaTime;
			_count++;
		}
	}

	public override void OnGUI()
	{
		string text = "Device Size : " + ScreenResolution.Instance.DeviceSize;
		string text2 = "Screen Height Size : " + ScreenResolution.Instance.DeviceHeight;
		string text3 = "Aspect Ratio : " + ScreenResolution.Instance.AspectRatio;
		string text4 = "Num Processors :" + SystemInfo.processorCount;
		string text5 = "DPI :" + ScreenResolution.Instance.GetScreenDPI;
		string text6 = "HD :" + !ScreenResolution.Instance.IsLowResolution;
		string text7 = "System Memory : " + SystemInfo.systemMemorySize + " MB";
		string text8 = "Graphics Memory : " + SystemInfo.graphicsMemorySize + " MB";
		string text9 = "Texture Mip Maps Level : " + QualitySettings.masterTextureLimit;
		string text10 = "Graphics Card : " + SystemInfo.graphicsDeviceName;
		string text11 = "Graphics Vendor : " + SystemInfo.graphicsDeviceVendor;
		GUILayout.BeginHorizontal();
		string text12 = "FPS : " + _frameRate;
		GUILayout.Label(text12);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		string text13 = "Percentage resolution : " + PlayerPrefs.GetFloat("PercResolution");
		GUILayout.Label(text13);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text7);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text10);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text11);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text8);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text9);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		string text14 = "Total Disc Space : " + GlobalAppData.DeviceInfo.StorageInfo.TotalStorage;
		GUILayout.Label(text14);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		string text15 = "Free Disc Space : " + GlobalAppData.DeviceInfo.StorageInfo.FreeStorage;
		GUILayout.Label(text15);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text2);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text3);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text6);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text4);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label(text5);
		GUILayout.EndHorizontal();
	}
}
