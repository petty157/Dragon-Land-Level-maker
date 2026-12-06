using System.Collections.Generic;
using UnityEngine;

public class RenderData
{
	private const string PrefResolutionDownscalePerc = "PrefQualityPercResolution";

	private const string PrefTextureLimit = "PrefQualityTextureLimit";

	public static float FixedStepMult;

	public static bool IsUltraTablet;

	public static bool IsLowDevice;

	public string Device;

	public int TargetFrameRate;

	public float FixedTimestep;

	public float KFixedStep;

	public bool HD;

	public int Processor;

	public int DPI;

	public int GraphicMemory;

	public float PercScreenRes;

	public float EnemyCullingDistance;

	public float PlatformCullingDistance;

	public float ShadowCullingDistance;

	public float ParticlesCullingDistance;

	public float UpdownSampleFactor;

	public int TextureLimit;

	public RenderData(string device, int targetFrameRate, float fixedTimeStep, float kfixedStep, bool hd, int processor, int dpi, float percScreenResolution, float enemyCullingDistance, float platformCullingDistance, float shadowCullingDistance, float particlesCullingDistance, float updownSampleFactor, int graphicMemory, int textureLimit)
	{
		Device = device;
		TargetFrameRate = targetFrameRate;
		FixedTimestep = fixedTimeStep;
		KFixedStep = kfixedStep;
		HD = hd;
		Processor = processor;
		DPI = dpi;
		PercScreenRes = percScreenResolution;
		EnemyCullingDistance = enemyCullingDistance;
		PlatformCullingDistance = platformCullingDistance;
		ShadowCullingDistance = shadowCullingDistance;
		ParticlesCullingDistance = particlesCullingDistance;
		UpdownSampleFactor = updownSampleFactor;
		GraphicMemory = graphicMemory;
		TextureLimit = textureLimit;
	}

	public void ApplyDeviceSettings()
	{
		Application.targetFrameRate = TargetFrameRate;
		Time.fixedDeltaTime = FixedTimestep;
		FixedStepMult = KFixedStep;
		if (FixedStepMult == 0f)
		{
			FixedStepMult = 1f;
		}
		DL_GraphicsPrefs.ApplyFrameRateAndVSync();
		Apk03SettingsRuntime.OnAfterDeviceRenderSettings();
	}

	public static RenderData GetCurrentRenderData(Dictionary<string, RenderData> renderData)
	{
		if (Application.platform.Equals(RuntimePlatform.IPhonePlayer))
		{
			string empty = string.Empty;
			if (renderData.ContainsKey(empty))
			{
				return renderData[empty];
			}
			return renderData["Default"];
		}
		if (Application.platform.Equals(RuntimePlatform.Android))
		{
			int processorCount = SystemInfo.processorCount;
			float dpi = Screen.dpi;
			string text = string.Empty;
			foreach (KeyValuePair<string, RenderData> renderDatum in renderData)
			{
				bool flag = SystemInfo.graphicsMemorySize >= renderDatum.Value.GraphicMemory;
				bool flag2 = processorCount >= renderDatum.Value.Processor && (int)dpi >= renderDatum.Value.DPI;
				bool flag3 = ScreenResolution.Instance.IsTablet || ScreenResolution.Instance.IsTabletMini;
				if (renderDatum.Value.Device.Contains("Tablet") && (flag2 || flag) && flag3)
				{
					text = renderDatum.Value.Device;
					IsUltraTablet = renderDatum.Value.Device.Contains("Ultra");
					break;
				}
				if (renderDatum.Value.Device.Contains("Android") && !renderDatum.Value.Device.Contains("Tablet") && !flag3 && (flag || flag2))
				{
					text = renderDatum.Value.Device;
					break;
				}
			}
			if (text == string.Empty)
			{
				text = "Android Low";
				IsLowDevice = true;
			}
			if (!string.IsNullOrEmpty(text) && renderData.ContainsKey(text))
			{
				return renderData[text];
			}
		}
		else if (renderData.ContainsKey("Default"))
		{
			return renderData["Default"];
		}
		return null;
	}

	public static void ApplySettings()
	{
		if (GameData.Instance != null && GameData.Instance.RenderData != null)
		{
			GameData.Instance.RenderData.ApplyDeviceSettings();
		}
	}

	public static void ApplySettings(Dictionary<string, RenderData> renderData, string profile)
	{
		if (!string.IsNullOrEmpty(profile) && renderData.ContainsKey(profile))
		{
			renderData[profile].ApplyDeviceSettings();
		}
	}

	public static bool CheckIfHD()
	{
		if (GameData.Instance != null && GameData.Instance.RenderData != null)
		{
			return GameData.Instance.RenderData.HD;
		}
		return true;
	}

	public static float GetSettingScreenResolution()
	{
		if (GameData.Instance != null && GameData.Instance.RenderData != null)
		{
			return GameData.Instance.RenderData.PercScreenRes;
		}
		return 1f;
	}

	public static int GetSettingTextureLimit()
	{
		if (GameData.Instance != null && GameData.Instance.RenderData != null)
		{
			return GameData.Instance.RenderData.TextureLimit;
		}
		return 0;
	}

	public static float GetSettingUpdownSampleFactor()
	{
		if (GameData.Instance != null && GameData.Instance.RenderData != null)
		{
			return GameData.Instance.RenderData.UpdownSampleFactor;
		}
		return 1f;
	}

	public static void SetupCameraCulling(Camera camera)
	{
		camera.cullingMask = (1 << LayerMask.NameToLayer("Default")) | (1 << LayerMask.NameToLayer("TransparentFX")) | (1 << LayerMask.NameToLayer("Ignore Raycast")) | (1 << LayerMask.NameToLayer("Enemy")) | (1 << LayerMask.NameToLayer("Ground")) | (1 << LayerMask.NameToLayer("Obstacles")) | (1 << LayerMask.NameToLayer("Platform")) | (1 << LayerMask.NameToLayer("Player")) | (1 << LayerMask.NameToLayer("Projectile")) | (1 << LayerMask.NameToLayer("Triggers")) | (1 << LayerMask.NameToLayer("Wall")) | (1 << LayerMask.NameToLayer("Shadow")) | (1 << LayerMask.NameToLayer("CharacterControllerHit"));
		if (GameData.Instance != null && GameData.Instance.RenderData != null)
		{
			float[] array = new float[32];
			array[LayerMask.NameToLayer("Enemy")] = GameData.Instance.RenderData.EnemyCullingDistance;
			array[LayerMask.NameToLayer("Platform")] = GameData.Instance.RenderData.PlatformCullingDistance;
			array[LayerMask.NameToLayer("Shadow")] = GameData.Instance.RenderData.ShadowCullingDistance;
			array[LayerMask.NameToLayer("TransparentFX")] = GameData.Instance.RenderData.ParticlesCullingDistance;
			camera.layerCullDistances = array;
		}
		Apk03SettingsRuntime.RememberCullBaseline(camera);
		Apk03SettingsRuntime.ApplyCullToCamera(camera);
	}

	private static float GetDefaultResolutionDownscalePerc()
	{
		if (Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.OSXEditor)
		{
			return 1f;
		}
		int processorCount = SystemInfo.processorCount;
		float dpi = Screen.dpi;
		if (processorCount >= 2 && (int)dpi >= 280)
		{
			return 0.6f;
		}
		return 0.75f;
	}

	public static void SetResolutionScreen()
	{
		if (Application.isEditor) return;
		float defaultResolutionDownscalePerc = GetDefaultResolutionDownscalePerc();
		float num = PlayerPrefs.GetFloat("PrefQualityPercResolution", defaultResolutionDownscalePerc);
		float num2 = ((!(num > 0f)) ? defaultResolutionDownscalePerc : num);
		int width = (int)((float)Screen.currentResolution.width * num2);
		int height = (int)((float)Screen.currentResolution.height * num2);
		Screen.SetResolution(width, height, true);
	}

	private static int GetDefaultTextureLimit()
	{
		if (Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.OSXPlayer || Application.platform == RuntimePlatform.OSXEditor)
		{
			return 0;
		}
		int graphicsMemorySize = SystemInfo.graphicsMemorySize;
		if (graphicsMemorySize < 256)
		{
			return 2;
		}
		if (graphicsMemorySize < 512)
		{
			return 1;
		}
		return 0;
	}

	public static void SetTextureQuality()
	{
		int num = 0;
		num = ((!PlayerPrefs.HasKey("PrefQualityTextureLimit")) ? GetDefaultTextureLimit() : PlayerPrefs.GetInt("PrefQualityTextureLimit"));
		QualitySettings.masterTextureLimit = num;
	}

	public static void SetupDistanceFieldVariants()
	{
		if (SystemInfo.graphicsDeviceName.Contains("PowerVR"))
		{
			Shader.EnableKeyword("DISTANCE_FIELD_VARIANTS_DISABLED");
		}
		else
		{
			Shader.EnableKeyword("DISTANCE_FIELD_VARIANTS_ENABLED");
		}
	}

	public static void ProcessConfigQualitySettings()
	{
		float settingScreenResolution = GetSettingScreenResolution();
		PlayerPrefs.SetFloat("PrefQualityPercResolution", settingScreenResolution);
		int settingTextureLimit = GetSettingTextureLimit();
		PlayerPrefs.SetInt("PrefQualityTextureLimit", settingTextureLimit);
		PlayerPrefs.Save();
		DL_GraphicsPrefs.ApplyAll();
	}
}
