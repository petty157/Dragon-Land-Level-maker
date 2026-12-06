using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Console probes for Gacha recovery verification (Editor / DL_PC_RESTORE).
/// Filter Unity Console by [DL_GachaAudit].
/// </summary>
public static class DL_GachaAuditLog
{
	[System.Diagnostics.Conditional("UNITY_EDITOR")]
	[System.Diagnostics.Conditional("DL_PC_RESTORE")]
	public static void OnShow(UIPanel parentPanel, bool fadeGui, float timeScale)
	{
		float alpha = parentPanel != null ? parentPanel.alpha : -1f;
		Debug.Log(string.Format(
			"[DL_GachaAudit] Show Gacha ParentPanel.alpha={0} fadeGUI={1} timeScale={2}",
			alpha, fadeGui, timeScale));
	}

	[System.Diagnostics.Conditional("UNITY_EDITOR")]
	[System.Diagnostics.Conditional("DL_PC_RESTORE")]
	public static void OnWishStart(List<GachaRewardData> list, float timeScale)
	{
		int count = list != null ? list.Count : 0;
		int nulls = 0;
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] == null || list[i].Reward == null)
				{
					nulls++;
				}
			}
		}
		Debug.Log(string.Format(
			"[DL_GachaAudit] WishStart rewards={0} nullEntries={1} timeScale={2}",
			count, nulls, timeScale));
	}

	[System.Diagnostics.Conditional("UNITY_EDITOR")]
	[System.Diagnostics.Conditional("DL_PC_RESTORE")]
	public static void OnStep(string step, int rewardIndex, int rewardCount)
	{
		Debug.Log(string.Format(
			"[DL_GachaAudit] Step={0} rewardIndex={1}/{2}",
			step, rewardIndex, rewardCount));
	}

	[System.Diagnostics.Conditional("UNITY_EDITOR")]
	[System.Diagnostics.Conditional("DL_PC_RESTORE")]
	public static void OnResourceLoad(string path, bool hit)
	{
		Debug.Log(string.Format("[DL_GachaAudit] Resources.Load('{0}') => {1}", path, hit ? "OK" : "NULL"));
	}

	[System.Diagnostics.Conditional("UNITY_EDITOR")]
	[System.Diagnostics.Conditional("DL_PC_RESTORE")]
	public static void OnIntroLabel(string key, string before, string after, string getWord)
	{
		if (key != "tid_label_screen_gacha")
		{
			return;
		}
		Debug.Log(string.Format(
			"[DL_GachaAudit] IntroLabel key={0} before='{1}' getWord='{2}' after='{3}'",
			key, before, getWord, after));
	}
}
