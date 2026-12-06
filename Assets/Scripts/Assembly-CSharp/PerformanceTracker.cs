using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PerformanceTracker : MonoBehaviour
{
	private float frequency = 0.5f;

	private float accum;

	private int frames;

	private int min = 60;

	private int max;

	private int total;

	private int count;

	private void Start()
	{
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
			int fps = (int)(accum / (float)frames);
			if (fps > 0)
			{
				min = Mathf.Min(min, fps);
				max = Mathf.Max(max, fps);
				total += fps;
				count++;
			}
			accum = 0f;
			frames = 0;
			yield return new WaitForSeconds(frequency);
		}
	}

	public void SendReport()
	{
		LevelData levelById = GameData.Instance.GetLevelById(UserState.Instance.CurrentLevel);
		if (levelById != null)
		{
			SendReport(levelById.SceneName, levelById.Id, levelById.NodeId, levelById.lvlworld, GameData.Instance.GameModeString, levelById.CampaignId, min, max, (count <= 0) ? 60 : (total / count));
			return;
		}
		if (GameData.Instance.GameMode == GAMEMODE.MULTIPLAYER && NetworkGameInfo.IsValid)
		{
			LevelMpData levelMpById = GameData.Instance.GetLevelMpById(NetworkGameInfo.Instance.LevelId);
			if (levelMpById != null)
			{
				SendReport(levelMpById.SceneName, levelMpById.Id, levelMpById.Id, 0, GAMEMODE.MULTIPLAYER.ToString(), string.Empty, min, max, (count <= 0) ? 60 : (total / count));
				return;
			}
		}
		SendReport(SceneManager.GetActiveScene().name, 0L, 0, 0, string.Empty, string.Empty, min, max, (count <= 0) ? 60 : (total / count));
	}

	private static void SendReport(string stageId, long stageUniqueId, int stageNodeId, int stageEpisodeId, string stageType, string stageSubType, int min, int max, int average)
	{
		EventTrackerHelper.StagePerformance(stageId, stageUniqueId, stageNodeId, stageEpisodeId, stageType, stageSubType, min, max, average);
	}
}
