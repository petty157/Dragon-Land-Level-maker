using System;
using System.Collections.Generic;
using UnityEngine;

namespace SocialPoint.AppEvents
{
	public class IosAppEvents : BaseAppEvents
	{
		private enum Status
		{
			FIRSTBOOT = 0,
			ACTIVE = 1,
			BACKGROUND = 2,
			WILLGOBACKGROUND = 3,
			WILLGOFOREGROUND = 4,
			MEMORYWARNING = 5,
			UPDATEDSOURCE = 6
		}

		private const string PlayerPrefSourceApplicationKey = "SourceApplicationKey";

		private List<Status> EventStatus = new List<Status>
		{
			Status.MEMORYWARNING,
			Status.UPDATEDSOURCE
		};

		private Status _previousStatus;

		private static void SPUnityAppEvents_Init(string name)
		{
		}

		private static void SPUnityAppEvents_Flush()
		{
		}

		private void Awake()
		{
			base.Source = new AppSource();
			base.gameObject.name = GetType().ToString();
			UnityEngine.Object.DontDestroyOnLoad(this);
			SPUnityAppEvents_Init(base.gameObject.name);
		}

		private void Start()
		{
			SPUnityAppEvents_Flush();
		}

		private void UpdateStatus(Status status)
		{
			if (!EventStatus.Contains(status))
			{
				_previousStatus = status;
			}
		}

		private void CheckApplicationSource()
		{
			OnOpenedFromSource(Source);
		}

		private void ClearAppSource()
		{
			base.Source = new AppSource();
		}

		private void NotifyStatus(string message)
		{
			Status status = (Status)(int)Enum.Parse(typeof(Status), message.ToUpper());
			switch (status)
			{
			case Status.ACTIVE:
				switch (_previousStatus)
				{
				case Status.WILLGOBACKGROUND:
					OnWasCovered();
					break;
				case Status.WILLGOFOREGROUND:
					OnWasOnBackground();
					CheckApplicationSource();
					break;
				case Status.FIRSTBOOT:
					CheckApplicationSource();
					break;
				}
				break;
			case Status.WILLGOBACKGROUND:
				OnWillGoBackground();
				break;
			case Status.WILLGOFOREGROUND:
				ClearAppSource();
				break;
			case Status.MEMORYWARNING:
				OnReceivedMemoryWarning();
				break;
			case Status.UPDATEDSOURCE:
			{
				string sourceString = PlayerPrefs.GetString("SourceApplicationKey");
				base.Source = new AppSource(sourceString);
				break;
			}
			}
			UpdateStatus(status);
		}
	}
}
