using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public static class DLMasterAudioHelper
{
	public const string SoundUnlocKBoss = "UIUnlockBoss";

	public static IEnumerator ChangePlaylistTo(string playList, float timeToFadeIn, float timeToFadeOut, float finalVolume)
	{
		MasterAudio.FadeAllPlaylistsToVolume(0f, timeToFadeIn);
		yield return new WaitForSeconds(timeToFadeIn);
		MasterAudio.StopAllPlaylists();
		MasterAudio.StartPlaylist(playList);
		MasterAudio.FadeAllPlaylistsToVolume(finalVolume, timeToFadeOut);
	}
}
