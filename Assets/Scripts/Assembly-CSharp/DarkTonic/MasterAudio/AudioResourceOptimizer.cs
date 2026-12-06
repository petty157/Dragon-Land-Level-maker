using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DarkTonic.MasterAudio
{
	public static class AudioResourceOptimizer
	{
		private static readonly Dictionary<string, List<AudioSource>> AudioResourceTargetsByName = new Dictionary<string, List<AudioSource>>();

		private static readonly Dictionary<string, AudioClip> AudioClipsByName = new Dictionary<string, AudioClip>();

		private static readonly Dictionary<string, List<AudioClip>> PlaylistClipsByPlaylistName = new Dictionary<string, List<AudioClip>>(5);

		private static readonly List<string> InternetFilesStartedLoading = new List<string>();

		private static string _supportedLanguageFolder = string.Empty;

		public static void ClearAudioClips()
		{
			AudioClipsByName.Clear();
			AudioResourceTargetsByName.Clear();
		}

		public static string GetLocalizedDynamicSoundGroupFileName(SystemLanguage localLanguage, bool useLocalization, string resourceFileName)
		{
			if (!useLocalization)
			{
				return resourceFileName;
			}
			if (MasterAudio.Instance != null)
			{
				return GetLocalizedFileName(useLocalization, resourceFileName);
			}
			return localLanguage.ToString() + "/" + resourceFileName;
		}

		public static string GetLocalizedFileName(bool useLocalization, string resourceFileName)
		{
			return (!useLocalization) ? resourceFileName : (SupportedLanguageFolder() + "/" + resourceFileName);
		}

		public static void AddTargetForClip(string clipName, AudioSource source)
		{
			if (!AudioResourceTargetsByName.ContainsKey(clipName))
			{
				AudioResourceTargetsByName.Add(clipName, new List<AudioSource> { source });
				return;
			}
			List<AudioSource> list = AudioResourceTargetsByName[clipName];
			AudioClip audioClip = null;
			for (int i = 0; i < list.Count; i++)
			{
				AudioClip clip = list[i].clip;
				if (!(clip == null))
				{
					audioClip = clip;
					break;
				}
			}
			if (audioClip != null)
			{
				source.clip = audioClip;
				SoundGroupVariation component = source.GetComponent<SoundGroupVariation>();
				if (component != null)
				{
					component.internetFileLoadStatus = MasterAudio.InternetFileLoadStatus.Loaded;
				}
			}
			list.Add(source);
		}

		private static string SupportedLanguageFolder()
		{
			if (!string.IsNullOrEmpty(_supportedLanguageFolder))
			{
				return _supportedLanguageFolder;
			}
			SystemLanguage systemLanguage = Application.systemLanguage;
			if (MasterAudio.Instance != null)
			{
				switch (MasterAudio.Instance.langMode)
				{
				case MasterAudio.LanguageMode.SpecificLanguage:
					systemLanguage = MasterAudio.Instance.testLanguage;
					break;
				case MasterAudio.LanguageMode.DynamicallySet:
					systemLanguage = MasterAudio.DynamicLanguage;
					break;
				}
			}
			if (MasterAudio.Instance.supportedLanguages.Contains(systemLanguage))
			{
				_supportedLanguageFolder = systemLanguage.ToString();
			}
			else
			{
				_supportedLanguageFolder = MasterAudio.Instance.defaultLanguage.ToString();
			}
			return _supportedLanguageFolder;
		}

		public static void ClearSupportLanguageFolder()
		{
			_supportedLanguageFolder = string.Empty;
		}

		public static AudioClip PopulateResourceSongToPlaylistController(string controllerName, string songResourceName, string playlistName)
		{
			AudioClip audioClip = Resources.Load(songResourceName) as AudioClip;
			if (audioClip == null)
			{
				MasterAudio.LogWarning("Resource file '" + songResourceName + "' could not be located from Playlist '" + playlistName + "'.");
				return null;
			}
			if (!AudioUtil.AudioClipWillPreload(audioClip))
			{
				MasterAudio.LogWarning("Audio Clip for Resource file '" + songResourceName + "' from Playlist '" + playlistName + "' has 'Preload Audio Data' turned off, which can cause audio glitches. Resource files should always Preload Audio Data. Please turn it on.");
			}
			FinishRecordingPlaylistClip(controllerName, audioClip);
			return audioClip;
		}

		private static void FinishRecordingPlaylistClip(string controllerName, AudioClip resAudioClip)
		{
			List<AudioClip> list;
			if (!PlaylistClipsByPlaylistName.ContainsKey(controllerName))
			{
				list = new List<AudioClip>(5);
				PlaylistClipsByPlaylistName.Add(controllerName, list);
			}
			else
			{
				list = PlaylistClipsByPlaylistName[controllerName];
			}
			list.Add(resAudioClip);
		}

		public static IEnumerator PopulateResourceSongToPlaylistControllerAsync(string songResourceName, string playlistName, PlaylistController controller, PlaylistController.AudioPlayType playType)
		{
			ResourceRequest asyncRes = Resources.LoadAsync(songResourceName, typeof(AudioClip));
			while (!asyncRes.isDone)
			{
				yield return MasterAudio.EndOfFrameDelay;
			}
			AudioClip resAudioClip = asyncRes.asset as AudioClip;
			if (resAudioClip == null)
			{
				MasterAudio.LogWarning("Resource file '" + songResourceName + "' could not be located from Playlist '" + playlistName + "'.");
				yield break;
			}
			if (!AudioUtil.AudioClipWillPreload(resAudioClip))
			{
				MasterAudio.LogWarning("Audio Clip for Resource file '" + songResourceName + "' from Playlist '" + playlistName + "' has 'Preload Audio Data' turned off, which can cause audio glitches. Resource files should always Preload Audio Data. Please turn it on.");
			}
			FinishRecordingPlaylistClip(controller.ControllerName, resAudioClip);
			controller.FinishLoadingNewSong(resAudioClip, playType);
		}

		public static IEnumerator PopulateResourceSongToPlaylistControllerDownloadAsync(string songResourceName, string playlistName, PlaylistController controller, PlaylistController.AudioPlayType playType)
		{
			string assetBundleName = DownloadManager.Instance.AddBundleSuffix(songResourceName);
			yield return controller.StartCoroutine(DownloadManager.Instance.WaitDownload(assetBundleName));
			string error = DownloadManager.Instance.GetError(assetBundleName);
			if (error != null)
			{
				MasterAudio.LogWarning("Resource file '" + songResourceName + "' could not be downloaded from Playlist '" + playlistName + "'.");
			}
			else
			{
				WWW www = DownloadManager.Instance.GetWWW(assetBundleName);
				if (www != null)
				{
					AssetBundle assetBundle = www.assetBundle;
					if (assetBundle != null)
					{
						AssetBundleRequest asyncRes = assetBundle.LoadAssetAsync(songResourceName, typeof(AudioClip));
						while (!asyncRes.isDone)
						{
							yield return MasterAudio.EndOfFrameDelay;
						}
						AudioClip resAudioClip = ((!(assetBundle != null)) ? null : (asyncRes.asset as AudioClip));
						if (resAudioClip == null)
						{
							MasterAudio.LogWarning("Resource file '" + songResourceName + "' could not be downloaded from Playlist '" + playlistName + "'.");
							DownloadManager.Instance.DisposeWWW(assetBundleName);
							yield break;
						}
						if (!AudioUtil.AudioClipWillPreload(resAudioClip))
						{
							MasterAudio.LogWarning("Audio Clip for Resource file '" + songResourceName + "' from Playlist '" + playlistName + "' has 'Preload Audio Data' turned off, which can cause audio glitches. Resource files should always Preload Audio Data. Please turn it on.");
						}
						FinishRecordingPlaylistClip(controller.ControllerName, resAudioClip);
						controller.FinishLoadingNewSong(resAudioClip, playType);
						assetBundle.Unload(false);
					}
					else
					{
						MasterAudio.LogWarning("Resource file '" + songResourceName + "' could not be downloaded from Playlist '" + playlistName + "'.");
					}
				}
				else
				{
					MasterAudio.LogWarning("Resource file '" + songResourceName + "' could not be downloaded from Playlist '" + playlistName + "'.");
				}
			}
			DownloadManager.Instance.DisposeWWW(assetBundleName);
		}

		public static IEnumerator PopulateSourceWithInternetFile(string fileUrl, SoundGroupVariation variation, Action successAction, Action failureAction)
		{
			if (AudioClipsByName.ContainsKey(fileUrl))
			{
				if (successAction != null)
				{
					successAction();
				}
			}
			else
			{
				if (InternetFilesStartedLoading.Contains(fileUrl))
				{
					yield break;
				}
				InternetFilesStartedLoading.Add(fileUrl);
				AudioClip internetClip;
				using (WWW fileRequest = new WWW(DL_LevelMakerReleaseSafety.LocalFile(fileUrl, "local audio asset")))
				{
					yield return fileRequest;
					if (fileRequest.error != null)
					{
						if (string.IsNullOrEmpty(fileUrl))
						{
							MasterAudio.LogWarning("Internet file is EMPTY for a Variation of Sound Group '" + variation.ParentGroup.name + "' could not be loaded.");
						}
						else
						{
							MasterAudio.LogWarning("Internet file '" + fileUrl + "' in a Variation of Sound Group '" + variation.ParentGroup.name + "' could not be loaded. This can happen if the URL is incorrect or you are not online.");
						}
						if (failureAction != null)
						{
							failureAction();
						}
						yield break;
					}
					internetClip = fileRequest.GetAudioClip();
				}
				if (!AudioResourceTargetsByName.ContainsKey(fileUrl))
				{
					MasterAudio.LogError("No Audio Sources found to add Internet File '" + fileUrl + "' to.");
					if (failureAction != null)
					{
						failureAction();
					}
					yield break;
				}
				List<AudioSource> sources = AudioResourceTargetsByName[fileUrl];
				for (int i = 0; i < sources.Count; i++)
				{
					sources[i].clip = internetClip;
					SoundGroupVariation aVar = sources[i].GetComponent<SoundGroupVariation>();
					if (!(aVar == null))
					{
						aVar.internetFileLoadStatus = MasterAudio.InternetFileLoadStatus.Loaded;
					}
				}
				if (!AudioClipsByName.ContainsKey(fileUrl))
				{
					AudioClipsByName.Add(fileUrl, internetClip);
				}
				if (successAction != null)
				{
					successAction();
				}
			}
		}

		public static void RemoveLoadedInternetClip(string fileUrl)
		{
			if (!InternetFilesStartedLoading.Contains(fileUrl))
			{
				return;
			}
			InternetFilesStartedLoading.Remove(fileUrl);
			if (AudioResourceTargetsByName.ContainsKey(fileUrl))
			{
				List<AudioSource> list = AudioResourceTargetsByName[fileUrl];
				for (int i = 0; i < list.Count; i++)
				{
					UnityEngine.Object.Destroy(list[i].clip);
					list[i].clip = null;
				}
				AudioResourceTargetsByName.Remove(fileUrl);
			}
			if (AudioClipsByName.ContainsKey(fileUrl))
			{
				AudioClipsByName.Remove(fileUrl);
			}
		}

		public static IEnumerator PopulateSourcesWithResourceClipAsync(string clipName, SoundGroupVariation variation, Action successAction, Action failureAction)
		{
			if (AudioClipsByName.ContainsKey(clipName))
			{
				if (successAction != null)
				{
					successAction();
				}
				yield break;
			}
			ResourceRequest asyncRes = Resources.LoadAsync(clipName, typeof(AudioClip));
			while (!asyncRes.isDone)
			{
				yield return MasterAudio.EndOfFrameDelay;
			}
			AudioClip resAudioClip = asyncRes.asset as AudioClip;
			if (resAudioClip == null)
			{
				MasterAudio.LogError("Resource file '" + clipName + "' could not be located.");
				if (failureAction != null)
				{
					failureAction();
				}
				yield break;
			}
			if (!AudioResourceTargetsByName.ContainsKey(clipName))
			{
				MasterAudio.LogError("No Audio Sources found to add Resource file '" + clipName + "'.");
				if (failureAction != null)
				{
					failureAction();
				}
				yield break;
			}
			if (!AudioUtil.AudioClipWillPreload(resAudioClip))
			{
				MasterAudio.LogWarning("Audio Clip for Resource file '" + clipName + "' of Sound Group '" + variation.ParentGroup.name + "' has 'Preload Audio Data' turned off, which can cause audio glitches. Resource files should always Preload Audio Data. Please turn it on.");
			}
			List<AudioSource> sources = AudioResourceTargetsByName[clipName];
			for (int i = 0; i < sources.Count; i++)
			{
				sources[i].clip = resAudioClip;
			}
			if (!AudioClipsByName.ContainsKey(clipName))
			{
				AudioClipsByName.Add(clipName, resAudioClip);
			}
			if (successAction != null)
			{
				successAction();
			}
		}

		public static void UnloadPlaylistSongIfUnused(string controllerName, AudioClip clipToRemove)
		{
			if (clipToRemove == null || !PlaylistClipsByPlaylistName.ContainsKey(controllerName))
			{
				return;
			}
			List<AudioClip> list = PlaylistClipsByPlaylistName[controllerName];
			if (list.Contains(clipToRemove))
			{
				list.Remove(clipToRemove);
				if (!list.Contains(clipToRemove))
				{
					Resources.UnloadAsset(clipToRemove);
				}
			}
		}

		public static bool PopulateSourcesWithResourceClip(string clipName, SoundGroupVariation variation)
		{
			if (AudioClipsByName.ContainsKey(clipName))
			{
				return true;
			}
			AudioClip audioClip = Resources.Load(clipName) as AudioClip;
			if (audioClip == null)
			{
				MasterAudio.LogError("Resource file '" + clipName + "' could not be located.");
				return false;
			}
			if (!AudioResourceTargetsByName.ContainsKey(clipName))
			{
				MasterAudio.LogError("No Audio Sources found to add Resource file '" + clipName + "'.");
				return false;
			}
			List<AudioSource> list = AudioResourceTargetsByName[clipName];
			for (int i = 0; i < list.Count; i++)
			{
				list[i].clip = audioClip;
			}
			if (!AudioUtil.AudioClipWillPreload(audioClip))
			{
				MasterAudio.LogWarning("Audio Clip for Resource file '" + clipName + "' of Sound Group '" + variation.ParentGroup.name + "' has 'Preload Audio Data' turned off, which can cause audio glitches. Resource files should always Preload Audio Data. Please turn it on.");
			}
			AudioClipsByName.Add(clipName, audioClip);
			return true;
		}

		public static void DeleteAudioSourceFromList(string clipName, AudioSource source)
		{
			if (!AudioResourceTargetsByName.ContainsKey(clipName))
			{
				MasterAudio.LogError("No Audio Sources found for Resource file '" + clipName + "'.");
				return;
			}
			List<AudioSource> list = AudioResourceTargetsByName[clipName];
			list.Remove(source);
			if (list.Count == 0)
			{
				AudioResourceTargetsByName.Remove(clipName);
			}
		}

		public static void UnloadClipIfUnused(string clipName)
		{
			if (!AudioClipsByName.ContainsKey(clipName))
			{
				return;
			}
			List<AudioSource> list = new List<AudioSource>();
			if (AudioResourceTargetsByName.ContainsKey(clipName))
			{
				list = AudioResourceTargetsByName[clipName];
				for (int i = 0; i < list.Count; i++)
				{
					AudioSource audioSource = list[i];
					SoundGroupVariation component = audioSource.GetComponent<SoundGroupVariation>();
					if (component.IsPlaying)
					{
						return;
					}
				}
			}
			AudioClip assetToUnload = AudioClipsByName[clipName];
			for (int j = 0; j < list.Count; j++)
			{
				list[j].clip = null;
			}
			AudioClipsByName.Remove(clipName);
			Resources.UnloadAsset(assetToUnload);
		}
	}
}
