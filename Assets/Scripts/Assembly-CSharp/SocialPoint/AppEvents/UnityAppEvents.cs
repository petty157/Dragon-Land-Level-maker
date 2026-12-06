using System.Collections.Generic;
using UnityEngine;

namespace SocialPoint.AppEvents
{
	public class UnityAppEvents : BaseAppEvents
	{
		private void Awake()
		{
			base.gameObject.name = GetType().ToString();
			if (Application.isPlaying)
				Object.DontDestroyOnLoad(this);
			base.Source = new AppSource(new Dictionary<string, string> { { "type", "unity" } });
		}

		private void Start()
		{
			OnOpenedFromSource(Source);
		}

		private void OnApplicationFocus(bool focusStatus)
		{
			if (focusStatus)
			{
				OnWasCovered();
			}
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			if (!pauseStatus)
			{
				OnWasOnBackground();
				OnOpenedFromSource(Source);
			}
			else
			{
				OnWillGoBackground();
			}
		}
	}
}
