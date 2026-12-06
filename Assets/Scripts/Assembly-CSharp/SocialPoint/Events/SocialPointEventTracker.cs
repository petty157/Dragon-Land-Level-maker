using System;
using System.Collections;
using System.Collections.Generic;
using SocialPoint.AppEvents;
using SocialPoint.Attributes;
using SocialPoint.Base;
using SocialPoint.Crash;
using SocialPoint.Hardware;
using SocialPoint.Network;
using SocialPoint.ServerSync;
using SocialPoint.Utils;
using UnityEngine;

namespace SocialPoint.Events
{
	public class SocialPointEventTracker : IDisposable, IEventTracker
	{
		public delegate void RequestSetupDelegate(HttpRequest req, string Uri);

		private const string TrackingAuthorizedUri = "track";

		private const string TrackingUnautorizedUri = "unauthorized/track";

		private const string EventNameFunnel = "game.funnel";

		private const string EventNameLoginStep = "login.step";

		private const string EventNameLevel = "game.level_up";

		private const string EventNameGameStart = "game.start";

		private const string EventNameGameOpen = "game.open";

		private const string EventNameGameLoading = "game.loading";

		private const string EventNameGameLoaded = "game.loaded";

		private const string EventNameGameBackground = "game.background";

		private const string EventNameGameRestart = "game.restart";

		private const string EventNameGameUpdate = "game.update";

		private const string EventNameResourceEarning = "economy.{0}_earning";

		private const string EventNameResourceSpending = "economy.{0}_spending";

		private const int SessionLostErrorStatusCode = 482;

		private const int StartEventNum = 1;

		public const int DefaultMaxOutOfSyncInterval = 0;

		public const int DefaultSendInterval = 5;

		public const float DefaultTimeout = 30f;

		public const float DefaultBackoffMultiplier = 1.1f;

		private static readonly string[] DefaultUnauthorizedEvents = new string[9] { "game.start", "game.open", "game.background", "game.loading", "game.loaded", "game.restart", "game.update", "login.step", "errors.*" };

		public RequestSetupDelegate RequestSetup;

		public int MaxOutOfSyncInterval;

		public int SendInterval = 5;

		public float Timeout = 30f;

		public float BackoffMultiplier = 1.1f;

		public List<string> UnauthorizedEvents;

		public IHttpClient HttpClient;

		public IDeviceInfo DeviceInfo;

		public ICommandQueue CommandQueue;

		private List<Event> _pendingEvents;

		private MonoBehaviour _behaviour;

		private Coroutine _updateCoroutine;

		private bool _sending;

		private int _lastEventNum;

		private long _lastSendTimestamp;

		private bool _synced;

		private bool _sendPending;

		private long _syncTimestamp;

		private float _currentTimeout;

		private float _currentSendInterval;

		private bool _gameStartTracked;

		private bool _gameLoadedTracked;

		private IHttpConnection _httpConn;

		private IAppEvents _appEvents;

		public DateTime SyncTime
		{
			get
			{
				return TimeUtils.GetTime(SyncTimestamp);
			}
		}

		public long SyncTimestamp
		{
			get
			{
				return _syncTimestamp;
			}
		}

		public IAppEvents AppEvents
		{
			get
			{
				return _appEvents;
			}
			set
			{
				if (_appEvents != null)
				{
					DisconnectAppEvents(_appEvents);
				}
				_appEvents = value;
				if (_appEvents != null)
				{
					ConnectAppEvents(_appEvents);
				}
			}
		}

		public BreadcrumbManager BreadcrumbManager { get; set; }

		public DateTime CurrentTime
		{
			get
			{
				return TimeUtils.Now;
			}
		}

		public long CurrentTimestamp
		{
			get
			{
				return TimeUtils.Timestamp;
			}
		}

		private bool Running
		{
			get
			{
				return _updateCoroutine != null;
			}
		}

		public event EventDataSetupDelegate DataSetup;

		public event Action SyncChange;

		public event EventTrackerErrorDelegate GeneralError;

		public SocialPointEventTracker(MonoBehaviour behaviour, bool autoStart = true)
		{
			_behaviour = behaviour;
			UnauthorizedEvents = new List<string>(DefaultUnauthorizedEvents);
			_pendingEvents = new List<Event>();
			Reset();
			SetStartValues();
			if (autoStart)
			{
				Start();
			}
		}

		private void ConnectAppEvents(IAppEvents appEvents)
		{
			appEvents.OpenedFromSource += OnOpenedFromSource;
			appEvents.RegisterWillGoBackground(0, OnAppWillGoBackground);
			appEvents.RegisterWillGoBackground(-100, OnAppGoBackground);
			appEvents.RegisterGameWasLoaded(0, OnGameWasLoaded);
		}

		private void DisconnectAppEvents(IAppEvents appEvents)
		{
			appEvents.OpenedFromSource -= OnOpenedFromSource;
			appEvents.UnregisterWillGoBackground(OnAppWillGoBackground);
			appEvents.UnregisterWillGoBackground(OnAppGoBackground);
			appEvents.UnregisterGameWasLoaded(OnGameWasLoaded);
		}

		private void OnGameWillRestart()
		{
			TrackGameRestart();
		}

		private void OnGameRestart()
		{
			if (Running)
			{
				Send();
				Stop();
				Reset();
			}
		}

		private void OnGameWasLoaded()
		{
			if (!Running)
			{
				Start();
			}
			TrackGameLoaded();
		}

		private void OnOpenedFromSource(AppSource source)
		{
			TrackGameOpen(source);
		}

		private void OnAppWillGoBackground()
		{
			TrackGameBackground();
		}

		private void OnAppGoBackground()
		{
			Send();
		}

		public void Reset()
		{
			_lastEventNum = 1;
			foreach (Event pendingEvent in _pendingEvents)
			{
				pendingEvent.Num = -1;
			}
			if (_httpConn != null)
			{
				_httpConn.RemoveEvent();
				_httpConn = null;
			}
		}

		private void SetStartValues()
		{
			_lastSendTimestamp = CurrentTimestamp;
			_currentTimeout = Timeout;
			_currentSendInterval = SendInterval;
			_syncTimestamp = CurrentTimestamp;
			_synced = true;
			_sending = false;
			_sendPending = false;
		}

		public void SetConfigValues(int sendInterval, float timeOut)
		{
			SendInterval = sendInterval;
			Timeout = timeOut;
			SetStartValues();
		}

		private void OnTimeOffsetChanged(TimeSpan diff)
		{
			long num = (long)diff.TotalSeconds;
			_lastSendTimestamp += num;
			_syncTimestamp += num;
		}

		private void TrackEventByRequest(string eventName, bool isUrgent, AttrDic data, CommandErrorDelegate del = null)
		{
			if (data == null)
			{
				data = new AttrDic();
			}
			if (this.DataSetup != null)
			{
				this.DataSetup(data);
			}
			Event obj = new Event(eventName, data, del);
			if (isUrgent)
			{
				obj.Retries = 0;
			}
			_pendingEvents.Add(obj);
		}

		private void TrackEventByCommand(string eventName, AttrDic data, CommandErrorDelegate del = null)
		{
			if (data == null)
			{
				data = new AttrDic();
			}
			if (this.DataSetup != null)
			{
				this.DataSetup(data);
			}
			AddHardwareData(data);
			EventCommand cmd = new EventCommand(eventName, data);
			CommandQueue.Add(cmd, del);
		}

		public void TrackSystemEvent(string eventName, AttrDic data = null, CommandErrorDelegate del = null)
		{
			TrackEventByRequest(eventName, false, data, del);
		}

		public void TrackUrgentSystemEvent(string eventName, AttrDic data = null, CommandErrorDelegate del = null)
		{
			TrackEventByRequest(eventName, true, data, del);
			Send();
		}

		public void TrackEvent(string eventName, AttrDic data = null, CommandErrorDelegate del = null)
		{
			if (BreadcrumbManager != null)
			{
				BreadcrumbManager.Log(string.Format("{0} {1}", eventName, data));
			}
			if (CommandQueue == null || IsEventUnauthorized(eventName))
			{
				TrackEventByRequest(eventName, false, data, del);
			}
			else
			{
				TrackEventByCommand(eventName, data, del);
			}
		}

		public void Start()
		{
			if (_updateCoroutine == null)
			{
				SetStartValues();
				_updateCoroutine = _behaviour.StartCoroutine(UpdateCoroutine());
			}
			TrackGameStart();
		}

		public void Stop()
		{
			if (_updateCoroutine != null)
			{
				_behaviour.StopCoroutine(_updateCoroutine);
				_updateCoroutine = null;
			}
		}

		public virtual void Dispose()
		{
			Stop();
			Reset();
			if (_appEvents != null)
			{
				DisconnectAppEvents(_appEvents);
			}
		}

		private IEnumerator UpdateCoroutine()
		{
			while (true)
			{
				Update();
				yield return true;
			}
		}

		private void Update()
		{
			if (_lastSendTimestamp + (long)_currentSendInterval < CurrentTimestamp)
			{
				Send();
			}
		}

		public bool Send()
		{
#if UNITY_EDITOR
			// Native testing has no analytics session. Do not send startup, urgent,
			// periodic or background telemetry, or retain a growing in-memory batch.
			if (DL_LevelMakerNativeSession.Active)
			{
				_pendingEvents.Clear();
				_sendPending = false;
				return false;
			}
#endif
			if (!_sending)
			{
				_sending = true;
				int count = 2;
				Action finish = delegate
				{
					count--;
					if (count == 0)
					{
						AfterSend();
					}
				};
				DoSend(false, finish);
				DoSend(true, finish);
				return true;
			}
			_sendPending = true;
			return false;
		}

		private void AfterSend()
		{
			_sending = false;
			if (_sendPending)
			{
				_sendPending = false;
				Send();
			}
		}

		private void AddHardwareData(AttrDic data)
		{
			AttrDic attrDic = ((!data.ContainsKey("client")) ? new AttrDic() : data.Get("client").AssertDic);
			data.Set("client", attrDic);
			AttrDic attrDic2 = new AttrDic();
			attrDic.Set("mobile", attrDic2);
			attrDic2.SetValue("uid", DeviceInfo.Uid);
			attrDic2.SetValue("device", DeviceInfo.String);
			attrDic2.SetValue("language", DeviceInfo.AppInfo.Language);
			attrDic2.SetValue("country", DeviceInfo.AppInfo.Country);
			attrDic2.SetValue("adid", DeviceInfo.AdvertisingId);
			attrDic2.SetValue("adid_enabled", DeviceInfo.AdvertisingIdEnabled);
			attrDic2.SetValue("rooted", DeviceInfo.Rooted);
			attrDic2.SetValue("os", DeviceInfo.PlatformVersion);
		}

		private bool IsEventUnauthorized(string evName)
		{
			foreach (string unauthorizedEvent in UnauthorizedEvents)
			{
				if (StringUtils.GlobMatch(unauthorizedEvent, evName))
				{
					return true;
				}
			}
			return false;
		}

		private void DoSend(bool auth, Action finish = null)
		{
			AttrList attrList = new AttrList();
			List<Event> list = new List<Event>();
			foreach (Event pendingEvent in _pendingEvents)
			{
				bool flag = !IsEventUnauthorized(pendingEvent.Name);
				if (auth == flag)
				{
					if (auth && pendingEvent.Num == -1)
					{
						pendingEvent.Num = _lastEventNum;
						_lastEventNum++;
					}
					list.Add(pendingEvent);
					pendingEvent.OnStart();
					attrList.Add(pendingEvent.ToAttr());
				}
			}
			if (list.Count == 0)
			{
				if (finish != null)
				{
					finish();
				}
				return;
			}
			AttrDic attrDic = new AttrDic();
			AttrDic attrDic2 = new AttrDic();
			attrDic.Set("common", attrDic2);
			attrDic2.SetValue("plat", DeviceInfo.Platform);
			string val = DeviceInfo.AppInfo.ShortVersion + "-" + DeviceInfo.AppInfo.Version;
			attrDic2.SetValue("ver", val);
			attrDic2.SetValue("ts", CurrentTimestamp);
			AddHardwareData(attrDic2);
			attrDic.Set("events", attrList);
			SendData(new JsonAttrSerializer().Serialize(attrDic), auth, list, finish);
		}

		private void SendData(byte[] data, bool auth, List<Event> sentEvents, Action finish = null)
		{
			HttpRequest httpRequest = new HttpRequest();
			string uri = ((!auth) ? "unauthorized/track" : "track");
			if (RequestSetup != null)
			{
				try
				{
					RequestSetup(httpRequest, uri);
				}
				catch (Exception e)
				{
					CatchException(e);
				}
			}
			httpRequest.Body = data;
			if (Math.Abs(httpRequest.Timeout) < Mathf.Epsilon)
			{
				httpRequest.Timeout = Timeout;
			}
			httpRequest.AddHeader("Content-Type", "application/json");
			httpRequest.CompressBody = true;
			_httpConn = HttpClient.Send(httpRequest, delegate(HttpResponse resp)
			{
				OnHttpResponse(resp, sentEvents);
				if (finish != null)
				{
					finish();
				}
			});
			if (!auth)
			{
				_httpConn = null;
			}
			_lastSendTimestamp = CurrentTimestamp;
		}

		private bool CheckSync(HttpResponse resp)
		{
			bool synced = _synced;
			_synced = !resp.HasRecoverableError;
			if (synced != _synced)
			{
				_syncTimestamp = CurrentTimestamp;
				if (this.SyncChange != null)
				{
					this.SyncChange();
				}
			}
			if (!_synced && MaxOutOfSyncInterval > 0 && _syncTimestamp + MaxOutOfSyncInterval < CurrentTimestamp && this.GeneralError != null)
			{
				this.GeneralError(EventTrackerErrorType.OutOfSync, new Error("Too much time passed without sync."));
			}
			return _synced;
		}

		private void OnHttpResponse(HttpResponse resp, List<Event> sentEvents)
		{
			bool flag = CheckSync(resp);
			ApplyBackoff(flag);
			Error error = resp.Error;
			if (resp.HasError)
			{
				try
				{
					if (resp.Body != null)
					{
						AttrDic asDic = new JsonAttrParser().Parse(resp.Body).AsDic;
						Error error2 = AttrUtils.GetError(asDic);
						if (error2 != null)
						{
							error = error2;
						}
					}
				}
				catch (Exception e)
				{
					CatchException(e);
				}
			}
			foreach (Event sentEvent in sentEvents)
			{
				if (!flag && (sentEvent == null || sentEvent.CanRetry))
				{
					continue;
				}
				if (sentEvent != null && sentEvent.ResponseDelegate != null)
				{
					try
					{
						sentEvent.ResponseDelegate(null, error, null);
					}
					catch (Exception e2)
					{
						CatchException(e2);
					}
				}
				_pendingEvents.Remove(sentEvent);
			}
			if (flag && error != null && error.HasError && this.GeneralError != null)
			{
				if (error.Code == 482)
				{
					this.GeneralError(EventTrackerErrorType.SessionLost, error);
				}
				else
				{
					this.GeneralError(EventTrackerErrorType.HttpResponse, error);
				}
			}
		}

		private void ApplyBackoff(bool success)
		{
			if (success)
			{
				long num = CurrentTimestamp - _lastSendTimestamp;
				_currentTimeout = Mathf.Max(num, Timeout);
			}
			else
			{
				_currentTimeout *= BackoffMultiplier;
			}
		}

		public void TrackFunnel(FunnelOperation op)
		{
			AttrDic attrDic = op.AdditionalData ?? new AttrDic();
			AttrDic attrDic2 = new AttrDic();
			attrDic.Set("funnel", attrDic2);
			attrDic2.SetValue("step", op.Step);
			attrDic2.SetValue("type", op.Type);
			attrDic2.SetValue("auto_completed", op.AutoCompleted);
			if (op.System)
			{
				TrackSystemEvent("game.funnel", attrDic);
			}
			else
			{
				TrackEvent("game.funnel", attrDic);
			}
		}

		public void TrackLevelUp(int lvl, AttrDic data = null)
		{
			if (data == null)
			{
				data = new AttrDic();
			}
			AttrDic attrDic = new AttrDic();
			data.Set("game", attrDic);
			AttrDic attrDic2 = new AttrDic();
			attrDic.Set("basic", attrDic2);
			attrDic2.SetValue("level", lvl);
			TrackEvent("game.level_up", data);
		}

		public void TrackGameStart()
		{
			if (!_gameStartTracked)
			{
				_gameStartTracked = true;
				TrackSystemEvent("game.start");
			}
		}

		private void TrackGameLoaded()
		{
			if (!_gameLoadedTracked)
			{
				_gameLoadedTracked = true;
				TrackSystemEvent("game.loaded");
			}
		}

		private void TrackGameRestart()
		{
			TrackSystemEvent("game.restart");
		}

		public void TrackGameBackground()
		{
			TrackSystemEvent("game.background");
		}

		private void TrackGameOpen(AppSource source)
		{
			AttrDic attrDic = new AttrDic();
			AttrDic attrDic2 = new AttrDic();
			attrDic.Set("origin", attrDic2);
			string val = "app";
			string val2 = string.Empty;
			if (source.IsCustomScheme())
			{
				val = source.Scheme;
				val2 = source.QueryString;
			}
			else if (!source.Empty)
			{
				val = "url";
				val2 = source.Uri;
			}
			attrDic2.SetValue("source", val);
			attrDic2.SetValue("detail", val2);
			TrackSystemEvent("game.open", attrDic);
		}

		public void TrackResource(ResourceOperation op)
		{
			string format = ((op.Amount < 0) ? "economy.{0}_spending" : "economy.{0}_earning");
			format = string.Format(format, op.Resource);
			AttrDic attrDic = op.AdditionalData ?? new AttrDic();
			AttrDic attrDic2 = new AttrDic();
			attrDic.Set("operation", attrDic2);
			attrDic2.SetValue("category", op.Category);
			attrDic2.SetValue("subcategory", op.Subcategory);
			attrDic2.SetValue("amount", Mathf.Abs(op.Amount));
			attrDic2.SetValue("potential_amount", Mathf.Abs(op.PotentialAmount));
			attrDic2.SetValue("lost_amount", Mathf.Abs(op.LostAmount));
			attrDic2.SetValue("type", op.Resource);
			TrackEvent(format, attrDic);
		}

		private void CatchException(Exception e)
		{
			Debug.LogException(e);
			if (this.GeneralError != null)
			{
				this.GeneralError(EventTrackerErrorType.Exception, new Error(e.ToString()));
			}
		}
	}
}
