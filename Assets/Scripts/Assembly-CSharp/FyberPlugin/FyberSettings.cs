using UnityEngine;

namespace FyberPlugin
{
	public class FyberSettings : ScriptableObject
	{
		private const string fyberSettingsAssetName = "FyberSettings";

		private const string fyberSettingsPath = "Fyber/Resources";

		private const string fyberSettingsAssetExtension = ".asset";

		private static FyberSettings instance;

		[HideInInspector]
		[SerializeField]
		private string bundlesJson;

		[SerializeField]
		[HideInInspector]
		private string configJson;

		[HideInInspector]
		[SerializeField]
		private int bundlesCount;

		public static FyberSettings Instance
		{
			get
			{
				return GetInstance();
			}
		}

		private void OnEnable()
		{
            if (DL_LevelMakerReleaseSafety.AuthoringOnly) { instance = this; return; }
			GetInstance();
		}

		private static FyberSettings GetInstance()
		{
			if (instance == null)
			{
                if (!DL_LevelMakerReleaseSafety.AuthoringOnly)
                    PluginBridge.bridge = new PluginBridgeComponent();
				instance = Resources.Load("FyberSettings") as FyberSettings;
				if (instance == null)
				{
					instance = ScriptableObject.CreateInstance<FyberSettings>();
				}
			}
			return instance;
		}

		internal string BundlesInfoJson()
		{
			return bundlesJson;
		}

		internal string BundlesConfigJson()
		{
			return configJson;
		}

		internal int BundlesCount()
		{
			return bundlesCount;
		}
	}
}
