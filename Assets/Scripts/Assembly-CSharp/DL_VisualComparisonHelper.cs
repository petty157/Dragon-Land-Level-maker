using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

public class DL_VisualComparisonHelper : MonoBehaviour
{
	[Tooltip("Set to true only when explicitly conducting visual comparison capture")]
	public bool AutoRun = false;

	private const string OutputScreenshotPath = @"__development_path__\.gemini\antigravity-ide\brain\938d123f-8f9a-4720-b48f-0c84e6ac5d9c\unity_level1_2.png";
	private const string OutputDiagPath = @"__development_path__\.gemini\antigravity-ide\brain\938d123f-8f9a-4720-b48f-0c84e6ac5d9c\unity_level1_2_diag.txt";

	private void Awake()
	{
		if (!AutoRun)
		{
			return;
		}
		DontDestroyOnLoad(gameObject);
	}

	private IEnumerator Start()
	{
		if (!AutoRun)
		{
			yield break;
		}

		Debug.Log("[DL_VisualComparisonHelper] Waiting for UserState and GameData...");
		while (!UserState.IsValid || GameData.Instance == null || ServiceLocator.Instance == null || ServiceLocator.Instance.LoadingManager == null)
		{
			yield return new WaitForSeconds(0.2f);
		}

		yield return new WaitForSeconds(1.0f);
		Debug.Log("[DL_VisualComparisonHelper] Loading ep1_adventure_ibelieveicanfly...");
		ServiceLocator.Instance.LoadingManager.LoadLevelAsyncBundle("ep1_adventure_ibelieveicanfly");

		while (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "ep1_adventure_ibelieveicanfly")
		{
			yield return new WaitForSeconds(0.2f);
		}

		Debug.Log("[DL_VisualComparisonHelper] Scene active. Waiting for camera and objects to settle...");
		yield return new WaitForSeconds(3.0f);

		DumpDiagnostics();
		CaptureScreen();

		Debug.Log("[DL_VisualComparisonHelper] Visual comparison capture complete!");
	}

	private void DumpDiagnostics()
	{
		try
		{
			StringBuilder sb = new StringBuilder();
			sb.AppendLine("=== Unity Runtime Render Diagnostics ===");
			sb.AppendLine("Active Scene: " + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
			sb.AppendLine("Active Quality Level: " + QualitySettings.names[QualitySettings.GetQualityLevel()] + " (Index " + QualitySettings.GetQualityLevel() + ")");
			sb.AppendLine("Render Pipeline / Forward / Deferred: Default");
			Camera[] cams = Camera.allCameras;
			sb.AppendLine("Total Active Cameras: " + cams.Length);
			for (int i = 0; i < cams.Length; i++)
			{
				Camera cam = cams[i];
				sb.AppendLine(string.Format("  Cam {0}: '{1}', Depth: {2}, CullingMask: {3}, ClearFlags: {4}, Pos: {5}, Rot: {6}, FOV: {7}, Near: {8}, Far: {9}",
					i, cam.gameObject.name, cam.depth, cam.cullingMask, cam.clearFlags, cam.transform.position, cam.transform.rotation.eulerAngles, cam.fieldOfView, cam.nearClipPlane, cam.farClipPlane));
			}

			Light[] lights = UnityEngine.Object.FindObjectsOfType<Light>();
			sb.AppendLine("Total Active Lights: " + lights.Length);
			for (int i = 0; i < lights.Length; i++)
			{
				Light l = lights[i];
				sb.AppendLine(string.Format("  Light {0}: '{1}', Type: {2}, Color: {3}, Intensity: {4}, Shadows: {5}",
					i, l.gameObject.name, l.type, l.color, l.intensity, l.shadows));
			}

			Renderer[] renderers = UnityEngine.Object.FindObjectsOfType<Renderer>();
			sb.AppendLine("Total Active Renderers: " + renderers.Length);
			Dictionary<string, int> shaderCounts = new Dictionary<string, int>();
			for (int i = 0; i < renderers.Length; i++)
			{
				Renderer r = renderers[i];
				if (r.sharedMaterials != null)
				{
					for (int j = 0; j < r.sharedMaterials.Length; j++)
					{
						Material m = r.sharedMaterials[j];
						if (m != null && m.shader != null)
						{
							string sname = m.shader.name;
							if (!shaderCounts.ContainsKey(sname)) shaderCounts[sname] = 0;
							shaderCounts[sname]++;
						}
					}
				}
			}

			sb.AppendLine("Shaders in use:");
			foreach (var kvp in shaderCounts)
			{
				sb.AppendLine(string.Format("  {0}: {1} materials", kvp.Key, kvp.Value));
			}

			File.WriteAllText(OutputDiagPath, sb.ToString());
		}
		catch (Exception ex)
		{
			Debug.LogError("[DL_VisualComparisonHelper] Failed to dump diagnostics: " + ex);
		}
	}

	private void CaptureScreen()
	{
		try
		{
			Application.CaptureScreenshot(OutputScreenshotPath);
		}
		catch (Exception ex)
		{
			Debug.LogError("[DL_VisualComparisonHelper] Failed to capture screenshot: " + ex);
		}
	}
}
