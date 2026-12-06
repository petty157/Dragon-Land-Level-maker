using UnityEngine;

public class OSAppNotificationTracker : MonoBehaviour
{
	public static OSAppNotificationTracker Instance;

	public bool ReadyToPlayVideo;

	private bool _playingVideo;

	private void Awake()
	{
		if ((bool)Instance)
		{
			Debug.LogError("OSAppNotificationTracker instance already exists");
			Object.Destroy(base.gameObject);
		}
		else
		{
			Instance = this;
			Object.DontDestroyOnLoad(base.gameObject);
		}
	}

	private void OnApplicationPause(bool pauseStatus)
	{
		if (!pauseStatus)
		{
			OnWillReturnFromPause();
		}
		else
		{
			OnWillGoPause();
		}
	}

	private void OnWillGoPause()
	{
		if (ReadyToPlayVideo)
		{
			ReadyToPlayVideo = false;
			_playingVideo = true;
			ServiceLocator.Instance.Breadcrumbs.Log("Load video tutorial.");
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventStartVideo);
		}
	}

	private void OnWillReturnFromPause()
	{
		if (_playingVideo)
		{
			ServiceLocator.Instance.Breadcrumbs.Log("Finish video tutorial.");
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventEndVideo);
			_playingVideo = false;
		}
	}
}
