using System.Collections.Generic;
using LitJson;

public class BMUrls
{
	public Dictionary<string, string> downloadUrls;

	public Dictionary<string, string> outputs;

	public BuildPlatform bundleTarget = BuildPlatform.Standalones;

	public bool useEditorTarget;

	public bool downloadFromOutput;

	public bool offlineCache;

	public string androidSubTarget;

	private static string _bestTextureFormatSupport;

	public BMUrls()
	{
		downloadUrls = new Dictionary<string, string>
		{
			{
				"WebPlayer",
				string.Empty
			},
			{
				"Standalones",
				string.Empty
			},
			{
				"IOS",
				string.Empty
			},
			{
				"Android",
				string.Empty
			},
			{
				"WP8",
				string.Empty
			}
		};
		outputs = new Dictionary<string, string>
		{
			{
				"WebPlayer",
				string.Empty
			},
			{
				"Standalones",
				string.Empty
			},
			{
				"IOS",
				string.Empty
			},
			{
				"Android",
				string.Empty
			},
			{
				"WP8",
				string.Empty
			}
		};
	}

	public string GetInterpretedDownloadUrl(BuildPlatform platform, string texfmt = null)
	{
		return BMUtility.InterpretPath(downloadUrls[platform.ToString()], platform, texfmt);
	}

	public string GetInterpretedOutputPath(BuildPlatform platform, string texfmt = null)
	{
		return BMUtility.InterpretPath(outputs[platform.ToString()], platform, texfmt);
	}

	public static string StandarizeTextureFormat(string txtfmt)
	{
		switch (txtfmt.ToLowerInvariant())
		{
		case "atitc":
		case "atc":
			return "ATC";
		case "dxt":
		case "s3tc":
		case "dxtc":
			return "DXT";
		case "pvr":
		case "pvrtc":
			return "PVRTC";
		case "etc":
		case "etc1":
			return "ETC";
		case "etc2":
			return "ETC2";
		default:
			return string.Empty;
		}
	}

	public static string GetBestTextureFormatSupport()
	{
		if (_bestTextureFormatSupport == null)
		{
			_bestTextureFormatSupport = StandarizeTextureFormat("etc");
		}
		return _bestTextureFormatSupport;
	}

	public static string SerializeToString(BMUrls urls)
	{
		return JsonMapper.ToJson(urls);
	}
}
