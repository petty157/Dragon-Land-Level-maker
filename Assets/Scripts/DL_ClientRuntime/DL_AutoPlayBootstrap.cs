using System.Collections;
using System.IO;
using UnityEngine;

public class DL_AutoPlayBootstrap : MonoBehaviour
{
	private static bool s_hasBootstrapped = false;
	private const string TriggerEpisodesPath = @".\LevelMakerWork\Automation\trigger_test_episodes.txt";
	private const string TriggerStopPath = @".\LevelMakerWork\Automation\trigger_stop.txt";

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Init()
	{
        if (DL_LevelMakerReleaseSafety.AuthoringOnly) return;
				if (s_hasBootstrapped) return;
#if UNITY_EDITOR
		// Level Maker offline play must not run nodemap/automation bootstrap.
		if (DL_LevelMakerNativeSession.Active)
		{
			s_hasBootstrapped = true;
			Debug.Log("[DL_AutoPlayBootstrap] Skipped — Level Maker offline session.");
			return;
		}
#endif
		try
		{
			Caching.CleanCache();
			Debug.Log("[DL_AutoPlayBootstrap] Stale mobile AssetBundle cache wiped clean.");
		}
		catch {}
		s_hasBootstrapped = true;

		GameObject go = new GameObject("DL_AutoPlayBootstrap");
		go.AddComponent<DL_AutoPlayBootstrap>();
		Object.DontDestroyOnLoad(go);
	}

	private void Start()
	{
		// No continuous periodic visual fix loops
		StartCoroutine(RunAutoFlow());
	}

	private void OnLevelWasLoaded(int level)
	{
		// Authentic scene loaded
		DL_RuntimeVisualFix.FixAll(); // Ensure visual fixes are applied when a new scene loads
	}

	private bool _hasTriggeredLevel1_2 = false;
	private bool _hasCapturedLevel1_2 = false;
	private float _captureTimer = 0f;

	private void Update()
	{
		// No automatic jump from InitScreen to Level 1-2: preserve authentic menu flow

		if (Input.GetKeyDown(KeyCode.F9))
		{
			DL_RuntimeVisualFix.FixAll();
			Debug.Log("[DL_AutoPlayBootstrap] Forced visual repair via F9");
		}

		DragonLandFreeCam.Tick();
		try
		{
			if (File.Exists(TriggerEpisodesPath))
			{
				if (UserState.IsValid && GameData.Instance != null && GameData.Instance.LevelsEpisodes != null)
				{
					File.Delete(TriggerEpisodesPath);
					Debug.Log("[DL_AutoPlayBootstrap] trigger_test_episodes detected! Starting TestEpisodeNodes...");
					StartEpisodeTester();
				}
			}

			GameObject debFreddy = GameObject.Find("DEBUG_FREDDY");
			if (debFreddy != null) Destroy(debFreddy);

			string triggerNodemap = @".\LevelMakerWork\Automation\trigger_open_nodemap.txt";
			if (File.Exists(triggerNodemap))
			{
				string ep = "episode_1";
				try
				{
					string content = File.ReadAllText(triggerNodemap).Trim();
					if (!string.IsNullOrEmpty(content) && content.StartsWith("episode_")) ep = content;
					File.Delete(triggerNodemap);
				}
				catch {}
				Debug.Log("[DL_AutoPlayBootstrap] trigger_open_nodemap detected! Opening Campaign Nodemap " + ep + "...");
				if (NodemapScenesController.Instance != null)
				{
					NodemapScenesController.Instance.GoBackLobby(false, delegate
					{
						NodemapScenesController.Instance.OpenCampaign(GAMEMODE.EPISODE, ep);
					});
				}
			}

			string triggerBack = @".\LevelMakerWork\Automation\trigger_back.txt";
			if (File.Exists(triggerBack))
			{
				try { File.Delete(triggerBack); } catch {}
				Debug.Log("[DL_AutoPlayBootstrap] trigger_back detected! Going back to Lobby...");
				if (NodemapScenesController.Instance != null)
				{
					if (NodemapScenesController.Instance.RankingIsValid && NodemapScenesController.Instance.RankingFullScreenUI.gameObject.activeInHierarchy)
					{
						NodemapScenesController.Instance.RankingFullScreenUI.OnClose();
					}
					else
					{
						NodemapScenesController.Instance.GoBackLobby(true);
					}
				}
			}

			string triggerCampaign = @".\LevelMakerWork\Automation\trigger_open_campaign.txt";
			if (File.Exists(triggerCampaign))
			{
				try { File.Delete(triggerCampaign); } catch {}
				Debug.Log("[DL_AutoPlayBootstrap] trigger_open_campaign detected! Opening GAMEMODE.EPISODE...");
				if (NodemapScenesController.Instance != null)
				{
					NodemapScenesController.Instance.OpenMode(GAMEMODE.EPISODE);
				}
			}

			string triggerRanking = @".\LevelMakerWork\Automation\trigger_open_ranking.txt";
			if (File.Exists(triggerRanking))
			{
				try { File.Delete(triggerRanking); } catch {}
				Debug.Log("[DL_AutoPlayBootstrap] trigger_open_ranking detected! Opening GAMEMODE.RANKING...");
				if (NodemapScenesController.Instance != null)
				{
					NodemapScenesController.Instance.OpenMode(GAMEMODE.RANKING);
				}
			}

						string triggerScreenshot = @".\LevelMakerWork\Automation\trigger_screenshot.txt";
			if (File.Exists(triggerScreenshot))
			{
				try { File.Delete(triggerScreenshot); } catch {}
				Camera[] allCams = Camera.allCameras;
				for (int i = 0; i < allCams.Length; i++) {
					Camera c = allCams[i];
					Debug.Log(string.Format("[CAM DUMP] '{0}' enabled={1} depth={2} clearFlags={3} mask={4} rect={5}", c.name, c.enabled, c.depth, c.clearFlags, c.cullingMask, c.rect));
				}
				Application.CaptureScreenshot(@".\LevelMakerWork\Automation\unity_game_view.png");
				Debug.Log("[DL_AutoPlayBootstrap] Captured screenshot to .\\LevelMakerWork\\Automation\\unity_game_view.png");
			}

			string triggerStartLevel = @".\LevelMakerWork\Automation\trigger_start_level.txt";
			if (File.Exists(triggerStartLevel))
			{
				try { File.Delete(triggerStartLevel); } catch {}
				Debug.Log("[DL_AutoPlayBootstrap] trigger_start_level detected! Starting level...");
				GUIGoals gg = Object.FindObjectOfType<GUIGoals>();
				if (gg != null)
				{
					gg.StartLevel();
				}
			}

			string triggerDump = @".\LevelMakerWork\Automation\trigger_dump_scene.txt";
			if (File.Exists(triggerDump))
			{
				try { File.Delete(triggerDump); } catch {}
				System.Text.StringBuilder sb = new System.Text.StringBuilder();
				Renderer[] allRends = Object.FindObjectsOfType<Renderer>();
				sb.AppendLine("TOTAL RENDERERS: " + allRends.Length);
				for (int ri = 0; ri < allRends.Length; ri++)
				{
					Renderer r = allRends[ri];
					if (r == null) continue;
					Material[] mats = r.sharedMaterials;
					if (mats == null) continue;
					for (int mi = 0; mi < mats.Length; mi++)
					{
						Material mat = mats[mi];
						if (mat == null) continue;
						string sName = (mat.shader != null) ? mat.shader.name : "NULL";
						bool supp = (mat.shader != null) ? mat.shader.isSupported : false;
						string texName = (mat.mainTexture != null) ? mat.mainTexture.name : "NULL";
						sb.AppendLine(string.Format("GO: {0} | Mat: {1} | Shader: {2} (supported={3}) | MainTex: {4}", r.gameObject.name, mat.name, sName, supp, texName));
					}
				}
				File.WriteAllText(@".\LevelMakerWork\Automation\scene_dump.txt", sb.ToString());
				Debug.Log("[DL_AutoPlayBootstrap] Dumped scene to .\\LevelMakerWork\\Automation\\scene_dump.txt");
			}

			string triggerBundlePath = @".\LevelMakerWork\Automation\trigger_load_bundle.txt";
			if (File.Exists(triggerBundlePath))
			{
				string bundleName = File.ReadAllText(triggerBundlePath).Trim();
				File.Delete(triggerBundlePath);
				Debug.Log("[DL_AutoPlayBootstrap] trigger_load_bundle detected: " + bundleName);
				if (ServiceLocator.Instance != null && ServiceLocator.Instance.LoadingManager != null)
				{
					ServiceLocator.Instance.LoadingManager.LoadLevelAsyncBundle(bundleName);
				}
			}

			string triggerScenePath = @".\LevelMakerWork\Automation\trigger_load_scene.txt";
			if (File.Exists(triggerScenePath))
			{
				string targetScene = File.ReadAllText(triggerScenePath).Trim();
				File.Delete(triggerScenePath);
				Debug.Log("[DL_AutoPlayBootstrap] trigger_load_scene detected: " + targetScene);
				TransitionScreenController.GoToScene(targetScene);
			}

			if (File.Exists(TriggerStopPath))
			{
				File.Delete(TriggerStopPath);
				Debug.Log("[DL_AutoPlayBootstrap] trigger_stop detected!");
				#if UNITY_EDITOR
				UnityEditor.EditorApplication.isPlaying = false;
				#endif
			}
		}
		catch {}
	}

	public static void StartEpisodeTester()
	{
		TestEpisodeNodes existing = Object.FindObjectOfType<TestEpisodeNodes>();
		if (existing != null)
		{
			Debug.Log("[DL_AutoPlayBootstrap] TestEpisodeNodes already running!");
			return;
		}

		GameObject testGo = new GameObject("TestEpisodeNodesRunner");
		testGo.AddComponent<TestEpisodeNodes>();
		Debug.Log("[DL_AutoPlayBootstrap] TestEpisodeNodes spawned successfully!");
	}

	private IEnumerator RunAutoFlow()
	{
#if UNITY_EDITOR
        if (DL_LevelMakerNativeSession.Active) yield break;
#endif
		Debug.Log("[DL_AutoPlayBootstrap] Auto-flow initialized. Waiting for user login...");
		
		while (!UserState.IsValid)
		{
			yield return new WaitForSeconds(0.5f);
		}

		Debug.Log("[DL_AutoPlayBootstrap] UserState valid. Current Scene: " + Application.loadedLevelName);

		yield return new WaitForSeconds(1.0f);
		if (Application.loadedLevelName == "LoginScene" || Application.loadedLevelName == "StartScene")
		{
			Debug.Log("[DL_AutoPlayBootstrap] Advancing to InitScreen...");
			TransitionScreenController.GoToScene("InitScreen");
		}

		// Preserve authentic player flow: do not automatically jump into level 1-2
		Debug.Log("[DL_AutoPlayBootstrap] Ready. Authentic lobby/menu active.");
		yield break;
	}
}
