using UnityEngine;

public static class DL_GraphicsPrefs
{
	public const string PrefFps = "DL_GfxFps";

	public const string PrefVSync = "DL_GfxVSync";

	public const string PrefTexLimit = "DL_GfxTexLimit";

	public const string PrefHasTex = "DL_GfxHasTex";

	public const string PrefAA = "DL_GfxAA";

	public const string PrefHasAA = "DL_GfxHasAA";

	public const string PrefAniso = "DL_GfxAniso";

	public const string PrefHasAniso = "DL_GfxHasAniso";

	public const string PrefSoftVeg = "DL_GfxSoftPart";

	public const string PrefHasSoftVeg = "DL_GfxHasSoftPart";

	public const string PrefShadows = "DL_GfxShadows";

	public const string PrefHasShadows = "DL_GfxHasShadows";

	public const string PrefLod = "DL_GfxLod";

	public const string PrefHasLod = "DL_GfxHasLod";

	public const string PrefLights = "DL_GfxLights";

	public const string PrefHasLights = "DL_GfxHasLights";

	public const string PrefBones = "DL_GfxBones";

	public const string PrefHasBones = "DL_GfxHasBones";

	public const string PrefReflect = "DL_GfxReflect";

	public const string PrefHasReflect = "DL_GfxHasReflect";

	public const string PrefPartBudget = "DL_GfxPartBudget";

	public const string PrefHasPartBudget = "DL_GfxHasPartBudget";

	public const string PrefRenderFull = "DL_GfxRenderFull";

	public const string PrefHasRenderFull = "DL_GfxHasRenderFull";

	public const string PrefResPerc = "DL_GfxResPerc";

	public const string PrefNativeW = "DL_GfxNativeW";

	public const string PrefNativeH = "DL_GfxNativeH";

	public const string PrefHasRes = "DL_GfxHasRes";

	private static bool s_didRepairResolution;

	public static void ClearBrokenResolutionPrefs()
	{
		bool flag = false;
		if (PlayerPrefs.HasKey("DL_GfxHasRes"))
		{
			PlayerPrefs.DeleteKey("DL_GfxHasRes");
			flag = true;
		}
		if (PlayerPrefs.HasKey("DL_GfxResPerc"))
		{
			PlayerPrefs.DeleteKey("DL_GfxResPerc");
			flag = true;
		}
		if (PlayerPrefs.HasKey("DL_GfxNativeW"))
		{
			PlayerPrefs.DeleteKey("DL_GfxNativeW");
			flag = true;
		}
		if (PlayerPrefs.HasKey("DL_GfxNativeH"))
		{
			PlayerPrefs.DeleteKey("DL_GfxNativeH");
			flag = true;
		}
		if (PlayerPrefs.GetInt("DL_GfxHasRenderFull", 0) != 1 && PlayerPrefs.HasKey("DL_GfxHasRes") && PlayerPrefs.HasKey("PrefQualityPercResolution"))
		{
			PlayerPrefs.DeleteKey("PrefQualityPercResolution");
			flag = true;
		}
		if (flag)
		{
			PlayerPrefs.Save();
		}
	}

	public static void RepairResolutionOnce()
	{
		if (s_didRepairResolution)
		{
			ClearBrokenResolutionPrefs();
			return;
		}
		s_didRepairResolution = true;
		ClearBrokenResolutionPrefs();
		try
		{
			if (PlayerPrefs.GetInt("DL_GfxHasRenderFull", 0) == 1 && PlayerPrefs.GetInt("DL_GfxRenderFull", 0) == 1)
			{
				SetRes100ForAaTest();
				return;
			}
			int width = Screen.currentResolution.width;
			int height = Screen.currentResolution.height;
			if (width <= 0 || height <= 0)
			{
				return;
			}
			if (Screen.width < (int)((float)width * 0.9f) || Screen.height < (int)((float)height * 0.9f))
			{
				Screen.SetResolution(width, height, fullscreen: true);
			}
			if (GameData.Instance != null && GameData.Instance.RenderData != null)
			{
				float num = GameData.Instance.RenderData.PercScreenRes;
				if (num <= 0f)
				{
					num = 1f;
				}
				PlayerPrefs.SetFloat("PrefQualityPercResolution", num);
				PlayerPrefs.Save();
				int width2 = Mathf.Max(1, (int)((float)width * num));
				int height2 = Mathf.Max(1, (int)((float)height * num));
				Screen.SetResolution(width2, height2, fullscreen: true);
			}
			else
			{
				Screen.SetResolution(width, height, fullscreen: true);
			}
		}
		catch
		{
		}
	}

	public static int GetFpsPref()
	{
		return PlayerPrefs.GetInt("DL_GfxFps", 0);
	}

	public static bool HasFpsOverride()
	{
		return PlayerPrefs.HasKey("DL_GfxFps") && GetFpsPref() != 0;
	}

	public static int GetRecommendedFps()
	{
		try
		{
			if (GameData.Instance != null && GameData.Instance.RenderData != null)
			{
				int targetFrameRate = GameData.Instance.RenderData.TargetFrameRate;
				if (targetFrameRate != 0)
				{
					return targetFrameRate;
				}
			}
		}
		catch
		{
		}
		return 60;
	}

	public static int GetEffectiveFpsForUi()
	{
		int fpsPref = GetFpsPref();
		if (fpsPref == 0)
		{
			return GetRecommendedFps();
		}
		return fpsPref;
	}

	public static void SetFps(int fps)
	{
		PlayerPrefs.SetInt("DL_GfxFps", fps);
		PlayerPrefs.Save();
		ApplyFrameRateAndVSync();
	}

	public static int GetVSync()
	{
		return PlayerPrefs.GetInt("DL_GfxVSync", 0);
	}

	public static void SetVSync(bool on)
	{
		PlayerPrefs.SetInt("DL_GfxVSync", on ? 1 : 0);
		PlayerPrefs.Save();
		ApplyFrameRateAndVSync();
	}

	public static int GetTexLimit()
	{
		if (PlayerPrefs.GetInt("DL_GfxHasTex", 0) == 1)
		{
			return Mathf.Clamp(PlayerPrefs.GetInt("DL_GfxTexLimit", 0), 0, 3);
		}
		if (PlayerPrefs.HasKey("PrefQualityTextureLimit"))
		{
			return Mathf.Clamp(PlayerPrefs.GetInt("PrefQualityTextureLimit", 0), 0, 3);
		}
		return 0;
	}

	public static void SetTexLimit(int limit)
	{
		limit = Mathf.Clamp(limit, 0, 3);
		PlayerPrefs.SetInt("DL_GfxTexLimit", limit);
		PlayerPrefs.SetInt("DL_GfxHasTex", 1);
		PlayerPrefs.SetInt("PrefQualityTextureLimit", limit);
		PlayerPrefs.Save();
		QualitySettings.masterTextureLimit = limit;
	}

	public static int GetAA()
	{
		if (PlayerPrefs.GetInt("DL_GfxHasAA", 0) == 1)
		{
			int @int = PlayerPrefs.GetInt("DL_GfxAA", 0);
			if (@int == 2 || @int == 4 || @int == 8)
			{
				return @int;
			}
			return 0;
		}
		return QualitySettings.antiAliasing;
	}

	public static void SetAA(int samples)
	{
		if (samples != 2 && samples != 4 && samples != 8)
		{
			samples = 0;
		}
		PlayerPrefs.SetInt("DL_GfxAA", samples);
		PlayerPrefs.SetInt("DL_GfxHasAA", 1);
		PlayerPrefs.Save();
		QualitySettings.antiAliasing = samples;
	}

	public static int GetAniso()
	{
		if (PlayerPrefs.GetInt("DL_GfxHasAniso", 0) == 1)
		{
			return Mathf.Clamp(PlayerPrefs.GetInt("DL_GfxAniso", 1), 0, 2);
		}
		switch (QualitySettings.anisotropicFiltering)
		{
			case AnisotropicFiltering.ForceEnable: return 2;
			case AnisotropicFiltering.Enable: return 1;
			default: return 0;
		}
	}

	public static void SetAniso(int level)
	{
		level = Mathf.Clamp(level, 0, 2);
		PlayerPrefs.SetInt("DL_GfxAniso", level);
		PlayerPrefs.SetInt("DL_GfxHasAniso", 1);
		PlayerPrefs.Save();
		ApplyAniso();
	}

	public static bool GetSoftVegetation()
	{
		if (PlayerPrefs.GetInt("DL_GfxHasSoftPart", 0) == 1)
		{
			return PlayerPrefs.GetInt("DL_GfxSoftPart", 1) != 0;
		}
		return QualitySettings.softVegetation;
	}

	public static void SetSoftVegetation(bool on)
	{
		PlayerPrefs.SetInt("DL_GfxSoftPart", on ? 1 : 0);
		PlayerPrefs.SetInt("DL_GfxHasSoftPart", 1);
		PlayerPrefs.Save();
		QualitySettings.softVegetation = on;
	}

	public static int GetShadows()
	{
		if (PlayerPrefs.GetInt("DL_GfxHasShadows", 0) == 1)
		{
			return Mathf.Clamp(PlayerPrefs.GetInt("DL_GfxShadows", 2), 0, 2);
		}
		if (QualitySettings.shadowDistance <= 0.01f)
		{
			return 0;
		}
		if (QualitySettings.shadowCascades >= 4 || QualitySettings.shadowDistance >= 70f)
		{
			return 2;
		}
		return 1;
	}

	public static void SetShadows(int level)
	{
		level = Mathf.Clamp(level, 0, 2);
		PlayerPrefs.SetInt("DL_GfxShadows", level);
		PlayerPrefs.SetInt("DL_GfxHasShadows", 1);
		PlayerPrefs.Save();
		ApplyShadows();
	}

	public static int GetLodTier()
	{
		if (PlayerPrefs.GetInt("DL_GfxHasLod", 0) == 1)
		{
			return Mathf.Clamp(PlayerPrefs.GetInt("DL_GfxLod", 1), 0, 2);
		}
		float lodBias = QualitySettings.lodBias;
		if (lodBias >= 1.5f)
		{
			return 2;
		}
		if (lodBias >= 0.75f)
		{
			return 1;
		}
		return 0;
	}

	public static void SetLodTier(int tier)
	{
		tier = Mathf.Clamp(tier, 0, 2);
		PlayerPrefs.SetInt("DL_GfxLod", tier);
		PlayerPrefs.SetInt("DL_GfxHasLod", 1);
		PlayerPrefs.Save();
		ApplyLod();
	}

	public static int GetLightsTier()
	{
		if (PlayerPrefs.GetInt("DL_GfxHasLights", 0) == 1)
		{
			return Mathf.Clamp(PlayerPrefs.GetInt("DL_GfxLights", 1), 0, 2);
		}
		int pixelLightCount = QualitySettings.pixelLightCount;
		if (pixelLightCount >= 6)
		{
			return 2;
		}
		if (pixelLightCount >= 3)
		{
			return 1;
		}
		return 0;
	}

	public static void SetLightsTier(int tier)
	{
		tier = Mathf.Clamp(tier, 0, 2);
		PlayerPrefs.SetInt("DL_GfxLights", tier);
		PlayerPrefs.SetInt("DL_GfxHasLights", 1);
		PlayerPrefs.Save();
		ApplyLights();
	}

	public static int GetBlendWeights()
	{
		if (PlayerPrefs.GetInt("DL_GfxHasBones", 0) == 1)
		{
			return Mathf.Clamp(PlayerPrefs.GetInt("DL_GfxBones", 2), 0, 2);
		}
		switch (QualitySettings.blendWeights)
		{
			case BlendWeights.FourBones: return 2;
			case BlendWeights.TwoBones: return 1;
			default: return 0;
		}
	}

	public static void SetBlendWeights(int tier)
	{
		tier = Mathf.Clamp(tier, 0, 2);
		PlayerPrefs.SetInt("DL_GfxBones", tier);
		PlayerPrefs.SetInt("DL_GfxHasBones", 1);
		PlayerPrefs.Save();
		ApplyBlendWeights();
	}

	public static bool GetReflections()
	{
		if (PlayerPrefs.GetInt("DL_GfxHasReflect", 0) == 1)
		{
			return PlayerPrefs.GetInt("DL_GfxReflect", 1) != 0;
		}
		return QualitySettings.realtimeReflectionProbes;
	}

	public static void SetReflections(bool on)
	{
		PlayerPrefs.SetInt("DL_GfxReflect", on ? 1 : 0);
		PlayerPrefs.SetInt("DL_GfxHasReflect", 1);
		PlayerPrefs.Save();
		QualitySettings.realtimeReflectionProbes = on;
	}

	public static int GetParticleBudget()
	{
		if (PlayerPrefs.GetInt("DL_GfxHasPartBudget", 0) == 1)
		{
			return Mathf.Clamp(PlayerPrefs.GetInt("DL_GfxPartBudget", 1), 0, 2);
		}
		int particleRaycastBudget = QualitySettings.particleRaycastBudget;
		if (particleRaycastBudget >= 1024)
		{
			return 2;
		}
		if (particleRaycastBudget >= 256)
		{
			return 1;
		}
		return 0;
	}

	public static void SetParticleBudget(int tier)
	{
		tier = Mathf.Clamp(tier, 0, 2);
		PlayerPrefs.SetInt("DL_GfxPartBudget", tier);
		PlayerPrefs.SetInt("DL_GfxHasPartBudget", 1);
		PlayerPrefs.Save();
		ApplyParticleBudget();
	}

	public static bool GetRenderFull()
	{
		return PlayerPrefs.GetInt("DL_GfxHasRenderFull", 0) == 1 && PlayerPrefs.GetInt("DL_GfxRenderFull", 0) == 1;
	}

	public static void SetRenderFull(bool full)
	{
		PlayerPrefs.SetInt("DL_GfxRenderFull", full ? 1 : 0);
		PlayerPrefs.SetInt("DL_GfxHasRenderFull", 1);
		PlayerPrefs.Save();
		if (full)
		{
			SetRes100ForAaTest();
		}
		else
		{
			SetResStock();
		}
	}

	public static void ApplyUltraPreset()
	{
		SetTexLimit(0);
		SetAA(8);
		SetAniso(2);
		SetSoftVegetation(on: true);
		SetShadows(2);
		SetLodTier(2);
		SetLightsTier(2);
		SetBlendWeights(2);
		SetReflections(on: true);
		SetParticleBudget(2);
		SetRenderFull(full: true);
		SetVSync(on: false);
		if (!HasFpsOverride())
		{
			SetFps(60);
		}
		ApplyAll();
	}

	public static void ApplyFrameRateAndVSync()
	{
		try
		{
			QualitySettings.vSyncCount = ((GetVSync() != 0) ? 1 : 0);
			if (HasFpsOverride())
			{
				Application.targetFrameRate = GetFpsPref();
			}
		}
		catch
		{
		}
	}

	public static void ApplyTexture()
	{
		try
		{
			if (PlayerPrefs.GetInt("DL_GfxHasTex", 0) == 1)
			{
				QualitySettings.masterTextureLimit = GetTexLimit();
			}
		}
		catch
		{
		}
	}

	public static void ApplyAA()
	{
		try
		{
			if (PlayerPrefs.GetInt("DL_GfxHasAA", 0) == 1)
			{
				QualitySettings.antiAliasing = GetAA();
			}
		}
		catch
		{
		}
	}

	public static void ApplyAniso()
	{
		try
		{
			if (PlayerPrefs.GetInt("DL_GfxHasAniso", 0) == 1)
			{
				switch (GetAniso())
				{
				case 2:
					QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
					break;
				case 1:
					QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;
					break;
				default:
					QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
					break;
				}
			}
		}
		catch
		{
		}
	}

	public static void ApplySoftVegetation()
	{
		try
		{
			if (PlayerPrefs.GetInt("DL_GfxHasSoftPart", 0) == 1)
			{
				QualitySettings.softVegetation = GetSoftVegetation();
			}
		}
		catch
		{
		}
	}

	public static void ApplyShadows()
	{
		try
		{
			if (PlayerPrefs.GetInt("DL_GfxHasShadows", 0) == 1)
			{
				switch (GetShadows())
				{
				case 2:
					QualitySettings.shadowDistance = 120f;
					QualitySettings.shadowCascades = 4;
					QualitySettings.shadowProjection = ShadowProjection.StableFit;
					break;
				case 1:
					QualitySettings.shadowDistance = 50f;
					QualitySettings.shadowCascades = 2;
					break;
				default:
					QualitySettings.shadowDistance = 0f;
					QualitySettings.shadowCascades = 0;
					break;
				}
			}
		}
		catch
		{
		}
	}

	public static void ApplyLod()
	{
		try
		{
			if (PlayerPrefs.GetInt("DL_GfxHasLod", 0) == 1)
			{
				switch (GetLodTier())
				{
				case 2:
					QualitySettings.lodBias = 2f;
					QualitySettings.maximumLODLevel = 0;
					break;
				case 1:
					QualitySettings.lodBias = 1f;
					QualitySettings.maximumLODLevel = 0;
					break;
				default:
					QualitySettings.lodBias = 0.5f;
					break;
				}
			}
		}
		catch
		{
		}
	}

	public static void ApplyLights()
	{
		try
		{
			if (PlayerPrefs.GetInt("DL_GfxHasLights", 0) == 1)
			{
				switch (GetLightsTier())
				{
				case 2:
					QualitySettings.pixelLightCount = 8;
					break;
				case 1:
					QualitySettings.pixelLightCount = 4;
					break;
				default:
					QualitySettings.pixelLightCount = 2;
					break;
				}
			}
		}
		catch
		{
		}
	}

	public static void ApplyBlendWeights()
	{
		try
		{
			if (PlayerPrefs.GetInt("DL_GfxHasBones", 0) == 1)
			{
				switch (GetBlendWeights())
				{
				case 2:
					QualitySettings.blendWeights = BlendWeights.FourBones;
					break;
				case 1:
					QualitySettings.blendWeights = BlendWeights.TwoBones;
					break;
				default:
					QualitySettings.blendWeights = BlendWeights.OneBone;
					break;
				}
			}
		}
		catch
		{
		}
	}

	public static void ApplyReflections()
	{
		try
		{
			if (PlayerPrefs.GetInt("DL_GfxHasReflect", 0) == 1)
			{
				QualitySettings.realtimeReflectionProbes = GetReflections();
			}
		}
		catch
		{
		}
	}

	public static void ApplyParticleBudget()
	{
		try
		{
			if (PlayerPrefs.GetInt("DL_GfxHasPartBudget", 0) == 1)
			{
				switch (GetParticleBudget())
				{
				case 2:
					QualitySettings.particleRaycastBudget = 4096;
					break;
				case 1:
					QualitySettings.particleRaycastBudget = 1024;
					break;
				default:
					QualitySettings.particleRaycastBudget = 256;
					break;
				}
			}
		}
		catch
		{
		}
	}

	public static void SetRes100ForAaTest()
	{
		int width = Screen.currentResolution.width;
		int height = Screen.currentResolution.height;
		if (width > 0 && height > 0)
		{
			PlayerPrefs.SetFloat("PrefQualityPercResolution", 1f);
			PlayerPrefs.Save();
			Screen.SetResolution(width, height, fullscreen: true);
			ApplyAA();
		}
	}

	public static void SetResStock()
	{
		float num = 1f;
		try
		{
			if (GameData.Instance != null && GameData.Instance.RenderData != null && GameData.Instance.RenderData.PercScreenRes > 0f)
			{
				num = GameData.Instance.RenderData.PercScreenRes;
			}
		}
		catch
		{
		}
		PlayerPrefs.SetFloat("PrefQualityPercResolution", num);
		PlayerPrefs.Save();
		int width = Screen.currentResolution.width;
		int height = Screen.currentResolution.height;
		if (width > 0 && height > 0)
		{
			Screen.SetResolution(Mathf.Max(1, (int)((float)width * num)), Mathf.Max(1, (int)((float)height * num)), fullscreen: true);
		}
		ApplyAA();
	}

	public static void CycleFps()
	{
		int nextFps = 0;
		switch (GetFpsPref())
		{
			case 0: nextFps = 30; break;
			case 30: nextFps = 60; break;
			case 60: nextFps = 90; break;
			case 90: nextFps = 120; break;
			case 120: nextFps = 144; break;
			case 144: nextFps = -1; break;
			default: nextFps = 0; break;
		}
		SetFps(nextFps);
	}

	public static string DescribeFps()
	{
		int fpsPref = GetFpsPref();
		if (fpsPref == 0)
		{
			return "FPS stock/" + GetRecommendedFps();
		}
		if (fpsPref < 0)
		{
			return "FPS Unlimited";
		}
		return "FPS " + fpsPref;
	}

	public static string StatusLine()
	{
		return string.Format("AA={0} Aniso={1} SoftVeg={2} ShadDist={3:0} Casc={4} LOD={5:0.0} Lights={6} Bones={7} FullRes={8} {9}x{10}", QualitySettings.antiAliasing, QualitySettings.anisotropicFiltering, QualitySettings.softVegetation ? 1 : 0, QualitySettings.shadowDistance, QualitySettings.shadowCascades, QualitySettings.lodBias, QualitySettings.pixelLightCount, QualitySettings.blendWeights, GetRenderFull() ? 1 : 0, Screen.width, Screen.height);
	}

	public static void ApplyAll()
	{
		RepairResolutionOnce();
		ApplyFrameRateAndVSync();
		ApplyTexture();
		ApplyAA();
		ApplyAniso();
		ApplySoftVegetation();
		ApplyShadows();
		ApplyLod();
		ApplyLights();
		ApplyBlendWeights();
		ApplyReflections();
		ApplyParticleBudget();
		if (GetRenderFull())
		{
			int width = Screen.currentResolution.width;
			int height = Screen.currentResolution.height;
			if (width > 0 && height > 0 && (Screen.width < width || Screen.height < height))
			{
				PlayerPrefs.SetFloat("PrefQualityPercResolution", 1f);
				Screen.SetResolution(width, height, fullscreen: true);
			}
		}
	}

	public static string FormatFpsLabel(int fpsOption)
	{
		string text = ((fpsOption >= 0) ? (fpsOption + " FPS") : "Unlimited");
		int recommendedFps = GetRecommendedFps();
		if (fpsOption == recommendedFps)
		{
			return text + " (recommended)";
		}
		return text;
	}
}
