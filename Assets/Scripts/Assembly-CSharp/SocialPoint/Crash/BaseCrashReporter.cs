using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using SocialPoint.AppEvents;
using SocialPoint.Attributes;
using SocialPoint.Hardware;
using SocialPoint.IO;
using SocialPoint.Network;
using SocialPoint.ServerSync;
using SocialPoint.Utils;
using UnityEngine;

namespace SocialPoint.Crash
{
	public class BaseCrashReporter : IDisposable, ICrashReporter
	{
		protected class SocialPointLog : AttrDic
		{
			protected const string AttrKeyPlatform = "platform";

			protected const string AttrKeyTimestamp = "ts";

			protected const string AttrKeyDevice = "device";

			protected const string AttrKeyOS = "os";

			protected const string AttrKeyModel = "model";

			protected const string AttrKeyLanguage = "language";

			protected const string AttrKeyClient = "client";

			protected const string AttrKeyVersion = "version";

			protected const string AttrKeyBundle = "bundle_version";

			protected const string AttrKeyClientLanguage = "language";

			protected const string AttrKeyUserId = "user_id";

			public SocialPointLog(IDeviceInfo deviceInfo, ulong userId)
			{
				Set("platform", new AttrString(deviceInfo.Platform));
				Set("ts", new AttrLong(TimeUtils.Timestamp));
				Set("user_id", new AttrString(userId.ToString()));
				AttrDic attrDic = new AttrDic();
				attrDic.Set("os", new AttrString(deviceInfo.PlatformVersion));
				attrDic.Set("model", new AttrString(deviceInfo.Model));
				attrDic.Set("language", new AttrString(deviceInfo.Language));
				Set("device", attrDic);
				AttrDic attrDic2 = new AttrDic();
				attrDic2.Set("version", new AttrString(deviceInfo.AppInfo.Version));
				attrDic2.Set("bundle_version", new AttrString(deviceInfo.AppInfo.ShortVersion + "-" + deviceInfo.AppInfo.Version));
				attrDic2.Set("language", new AttrString(deviceInfo.AppInfo.Language));
				Set("client", attrDic2);
			}
		}

		protected class SocialPointCrashLog : SocialPointLog
		{
			private const string AttrKeyCrash = "crash";

			private const string AttrKeyUuid = "uuid";

			private const string AttrKeyStacktrace = "stacktrace";

			private const string AttrKeyBreadcrumb = "breadcrumb";

			private const string AttrKeyLogcat = "logcat";

			private const string AttrKeyCrashBuildId = "crash_build_id";

			private const string AttrKeyRealCrashTime = "real_crash_time";

			public SocialPointCrashLog(Report report, IDeviceInfo deviceInfo, ulong userId, string breadcrumb = null)
				: base(deviceInfo, userId)
			{
				AttrDic attrDic = new AttrDic();
				attrDic.Set("uuid", new AttrString(report.Uuid));
				attrDic.Set("stacktrace", new AttrString(report.StackTrace));
				attrDic.Set("logcat", new AttrString(report.Log));
				attrDic.Set("breadcrumb", new AttrString(breadcrumb));
				if (report.Timestamp > 0)
				{
					attrDic.Set("real_crash_time", new AttrLong(report.Timestamp));
				}
				if (report.CrashVersion.Length > 0)
				{
					attrDic.Set("crash_build_id", new AttrString(report.CrashVersion));
				}
				Set("crash", attrDic);
			}
		}

		protected class SocialPointExceptionLog : SocialPointLog
		{
			private const string AttrKeyException = "exception";

			private const string AttrKeyUuid = "uuid";

			private const string AttrKeyLog = "log";

			private const string AttrKeyStacktrace = "stacktrace";

			private const string AttrKeyLoadedLevelName = "loadedlevel";

			private const string AttrKeyHandled = "handled";

			public SocialPointExceptionLog(string uuid, string log, string stacktrace, IDeviceInfo deviceInfo, ulong userId, bool handled)
				: base(deviceInfo, userId)
			{
				AttrDic attrDic = new AttrDic();
				attrDic.Set("uuid", new AttrString(uuid));
				attrDic.Set("log", new AttrString(log));
				attrDic.Set("stacktrace", new AttrString(stacktrace));
				attrDic.Set("loadedlevel", new AttrString(Application.loadedLevelName));
				attrDic.Set("handled", new AttrBool(handled));
				Set("exception", attrDic);
			}
		}

		protected class Report
		{
			protected bool _outOfMemory;

			public string Uuid { get; set; }

			public bool OutOfMemory
			{
				get
				{
					return _outOfMemory;
				}
			}

			public virtual long Timestamp
			{
				get
				{
					return 0L;
				}
			}

			public virtual string CrashVersion
			{
				get
				{
					return string.Empty;
				}
			}

			public virtual string StackTrace
			{
				get
				{
					return string.Empty;
				}
			}

			public virtual string Log
			{
				get
				{
					return string.Empty;
				}
			}

			public Report()
			{
				Uuid = RandomUtils.GetUuid();
			}

			public virtual void Remove()
			{
			}
		}

		protected class OutOfMemoryReport : Report
		{
			private long _timestamp;

			private string _message = "APP KILLED IN FOREGROUND BECAUSE OF LOW MEMORY.";

			public override long Timestamp
			{
				get
				{
					return _timestamp;
				}
			}

			public override string StackTrace
			{
				get
				{
					return _message;
				}
			}

			public OutOfMemoryReport(long timestamp)
			{
				_timestamp = timestamp;
				if (_timestamp != 0L)
				{
					_message += string.Format(" RECEIVED MEMORY WARNING AT {0} ts: {1}", TimeUtils.GetDateTime(_timestamp).ToUniversalTime(), _timestamp);
				}
				else
				{
					_message += " NO MEMORY WARNING TIMESTAMP";
					_timestamp = TimeUtils.Timestamp;
				}
				_outOfMemory = true;
			}
		}

		public delegate void RequestSetupDelegate(HttpRequest req, string Uri);

		public delegate void TrackEventDelegate(string eventName, AttrDic data = null, CommandErrorDelegate del = null);

		public delegate ulong GetUserIdDelegate();

		private const string UriCrash = "crash";

		private const string UriException = "exceptions";

		private const string AttrKeyUuid = "uuid";

		private const string AttrKeyBuildId = "build_id";

		private const string AttrKeyContent = "content";

		private const string AttrKeyBreadcrumb = "breadcrumb";

		private const string AttrKeyLogcat = "logcat";

		private const string AttrKeyError = "error";

		private const string AttrKeyUnityException = "unity_exception";

		private const string AttrKeyMobile = "mobile";

		private const string AttrKeyMessage = "message";

		private const string AttrKeyType = "type";

		private const string AttrKeyTimestamp = "crash_timestamp";

		private const string WasOnBackgroundPreferencesKey = "app_gone_background";

		private const string LastMemoryWarningPreferencesKey = "last_memory_warning";

		private const string CrashReporterEnabledPreferencesKey = "crash_reporter_enabled";

		private const string ExceptionEventName = "errors.unity_exception";

		private const string CrashEventName = "errors.mobile_crash_triggered";

		public const float DefaultSendInterval = 20f;

		public const bool DefaultExceptionLogActive = true;

		public const bool DefaultErrorLogActive = true;

		public const int DefaultExceptionsBatchSize = 50;

		public const int DefaultMaxStoredExceptions = 200;

		private IHttpClient _httpClient;

		private IDeviceInfo _deviceInfo;

		private FileAttrStorage _exceptionStorage;

		private FileAttrStorage _crashStorage;

		private BreadcrumbManager _breadcrumbManager;

		private HashSet<string> _uniqueExceptions;

		public RequestSetupDelegate RequestSetup;

		public TrackEventDelegate TrackEvent;

		public GetUserIdDelegate GetUserId;

		private bool _wasActiveInLastSession;

		private bool _exceptionLogActive = true;

		private bool _errorLogActive = true;

		private MonoBehaviour _behaviour;

		private Coroutine _updateCoroutine;

		private float _currentSendInterval = 20f;

		private long _lastSendTimestamp;

		private bool _sending;

		private int _exceptionsBatchSize = 50;

		private int _maxStoredExceptions = 200;

		private IAppEvents _appEvents;

		private ulong _storedUserId;

		public float SendInterval
		{
			get
			{
				return _currentSendInterval;
			}
			set
			{
				_currentSendInterval = value;
			}
		}

		public bool ExceptionLogActive
		{
			get
			{
				return _exceptionLogActive;
			}
			set
			{
				_exceptionLogActive = value;
			}
		}

		public bool ErrorLogActive
		{
			get
			{
				return _errorLogActive;
			}
			set
			{
				_errorLogActive = value;
			}
		}

		public int ExceptionsBatchSize
		{
			get
			{
				return _exceptionsBatchSize;
			}
			set
			{
				_exceptionsBatchSize = value;
			}
		}

		public int MaxStoredExceptions
		{
			get
			{
				return _maxStoredExceptions;
			}
			set
			{
				_maxStoredExceptions = value;
			}
		}

		private long LastMemoryWarningTimestamp
		{
			get
			{
				return Convert.ToInt64(PlayerPrefs.GetString("last_memory_warning", "0"));
			}
			set
			{
				PlayerPrefs.SetString("last_memory_warning", string.Empty + value);
				PlayerPrefs.Save();
			}
		}

		public bool WasEnabled
		{
			get
			{
				return PlayerPrefs.GetInt("crash_reporter_enabled") > 0;
			}
			private set
			{
				PlayerPrefs.SetInt("crash_reporter_enabled", value ? 1 : 0);
				PlayerPrefs.Save();
			}
		}

		private bool WasOnBackground
		{
			get
			{
				return PlayerPrefs.GetInt("app_gone_background") > 0;
			}
			set
			{
				PlayerPrefs.SetInt("app_gone_background", value ? 1 : 0);
				PlayerPrefs.Save();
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

		private ulong UserId
		{
			get
			{
				if (GetUserId != null)
				{
					ulong num = GetUserId();
					if (num != 0L)
					{
						_storedUserId = num;
					}
				}
				return _storedUserId;
			}
		}

		public bool HasExceptionLogs
		{
			get
			{
				return _exceptionStorage != null && _exceptionStorage.StoredKeys.Length > 0;
			}
		}

		public bool HasCrashLogs
		{
			get
			{
				return _crashStorage != null && _crashStorage.StoredKeys.Length > 0;
			}
		}

		public BaseCrashReporter(MonoBehaviour behaviour, IHttpClient client, IDeviceInfo deviceInfo, BreadcrumbManager breadcrumbManager = null)
		{
			_behaviour = behaviour;
			_httpClient = client;
			_deviceInfo = deviceInfo;
			_exceptionStorage = new FileAttrStorage(FileUtils.Combine(PathsManager.PersistentDataPath, "logs/exceptions"));
			_crashStorage = new FileAttrStorage(FileUtils.Combine(PathsManager.PersistentDataPath, "logs/crashes"));
			_breadcrumbManager = breadcrumbManager;
			_uniqueExceptions = new HashSet<string>();
			_wasActiveInLastSession = !WasOnBackground && WasEnabled;
		}

		public void Enable()
		{
			WasEnabled = true;
			LogCallbackHandler.RegisterLogCallback(HandleLog);
			OnEnable();
			Check();
			if (_updateCoroutine == null)
			{
				_updateCoroutine = _behaviour.StartCoroutine(UpdateCoroutine());
			}
		}

		protected virtual void OnEnable()
		{
		}

		public void Disable()
		{
			WasEnabled = false;
			if (_updateCoroutine != null)
			{
				_behaviour.StopCoroutine(_updateCoroutine);
				_updateCoroutine = null;
			}
			LogCallbackHandler.UnregisterLogCallback(HandleLog);
			OnDisable();
		}

		protected virtual void OnDisable()
		{
		}

		[Obsolete("Use Dispose()")]
		public void Destroy()
		{
			Dispose();
		}

		public void Dispose()
		{
			LogCallbackHandler.UnregisterLogCallback(HandleLog);
			if (_appEvents != null)
			{
				DisconnectAppEvents(_appEvents);
			}
			OnDestroy();
		}

		protected virtual void OnDestroy()
		{
		}

		public void ReportHandledException(Exception e)
		{
			TrackException(e.ToString(), e.StackTrace, true);
		}

		public void ClearUniqueExceptions()
		{
			_uniqueExceptions.Clear();
		}

		protected virtual List<Report> GetPendingCrashes()
		{
			return new List<Report>();
		}

		public virtual void ForceCrash()
		{
			GameObject gameObject = new GameObject();
			gameObject = null;
			gameObject.transform.position = Vector3.zero;
		}

		private void Check()
		{
			CheckLogs();
			CheckPendingCrashes();
		}

		private void SetupCrashHttpRequest(HttpRequest req, string key)
		{
			req.AddHeader("Content-Type", "application/json");
			try
			{
				req.Body = new JsonAttrSerializer().Serialize(_crashStorage.Load(key));
			}
			catch (SerializationException)
			{
			}
			req.AddQueryParam("platform", new AttrString(_deviceInfo.Platform));
			req.CompressBody = true;
		}

		private void CheckPendingCrashes()
		{
			List<Report> pendingCrashes = GetPendingCrashes();
			if (pendingCrashes.Count > 0)
			{
				foreach (Report item in pendingCrashes)
				{
					TrackCrash(item);
				}
			}
			else
			{
				Report report = CheckMemoryCrash();
				if (report != null)
				{
					TrackCrash(report);
				}
			}
			ClearLastSessionInfo();
		}

		private void ClearLastSessionInfo()
		{
			LastMemoryWarningTimestamp = 0L;
			WasOnBackground = false;
		}

		private Report CheckMemoryCrash()
		{
			Report result = null;
			if (_breadcrumbManager != null && _breadcrumbManager.OldBreadcrumb != null && _wasActiveInLastSession)
			{
				result = new OutOfMemoryReport(LastMemoryWarningTimestamp);
			}
			return result;
		}

		private void CheckLogs()
		{
			SendExceptionLogs();
			if (HasCrashLogs)
			{
				string[] storedKeys = _crashStorage.StoredKeys;
				foreach (string key in storedKeys)
				{
					SendCrashLog(key);
				}
			}
		}

		private void SendExceptionLogs()
		{
			if (HasExceptionLogs)
			{
				string[] storedKeys = _exceptionStorage.StoredKeys;
				int num = Math.Min(storedKeys.Length, ExceptionsBatchSize);
				string[] array = new string[num];
				Array.Copy(storedKeys, array, num);
				SendExceptions(array);
			}
			_lastSendTimestamp = TimeUtils.Timestamp;
		}

		private bool SendExceptions(string[] storedKeys)
		{
			if (!_sending)
			{
				_sending = true;
				DoSendExceptions(storedKeys);
				return true;
			}
			return false;
		}

		private void DoSendExceptions(string[] storedKeys)
		{
			HttpRequest httpRequest = new HttpRequest();
			if (RequestSetup == null)
			{
				return;
			}
			RequestSetup(httpRequest, "exceptions");
			httpRequest.AddHeader("Content-Type", "application/json");
			AttrList attrList = new AttrList();
			string[] array = storedKeys;
			foreach (string key in array)
			{
				try
				{
					attrList.Add(_exceptionStorage.Load(key));
				}
				catch (SerializationException)
				{
				}
			}
			httpRequest.Body = new JsonAttrSerializer().Serialize(attrList);
			httpRequest.CompressBody = true;
			_httpClient.Send(httpRequest, delegate(HttpResponse resp)
			{
				OnExceptionSend(resp, storedKeys);
			});
			_lastSendTimestamp = TimeUtils.Timestamp;
		}

		private void SendCrashLog(string key)
		{
			HttpRequest httpRequest = new HttpRequest();
			if (RequestSetup != null)
			{
				RequestSetup(httpRequest, "crash");
				SetupCrashHttpRequest(httpRequest, key);
				_httpClient.Send(httpRequest, delegate(HttpResponse resp)
				{
					OnCrashSend(resp, key);
				});
			}
		}

		private void OnExceptionSend(HttpResponse resp, string[] storedKeys)
		{
			_sending = false;
			if (!resp.HasError)
			{
				foreach (string key in storedKeys)
				{
					_exceptionStorage.Remove(key);
				}
			}
		}

		private void OnCrashSend(HttpResponse resp, string key)
		{
			if (!resp.HasError)
			{
				_crashStorage.Remove(key);
			}
		}

		private void HandleLog(string logString, string stackTrace, LogType type)
		{
			bool flag = false;
			if (type == LogType.Exception && _exceptionLogActive)
			{
				flag = true;
			}
			if (type == LogType.Error && _errorLogActive)
			{
				flag = true;
			}
			if (flag)
			{
				TrackException(logString, stackTrace);
			}
		}

		private void TrackException(string logString, string stackTrace, bool handled = false)
		{
			string item = logString + stackTrace;
			if (!_uniqueExceptions.Contains(item))
			{
				string uuid = RandomUtils.GetUuid();
				if (_exceptionStorage.StoredKeys.Length < MaxStoredExceptions)
				{
					SocialPointExceptionLog attr = new SocialPointExceptionLog(uuid, logString, stackTrace, _deviceInfo, UserId, handled);
					_exceptionStorage.Save(uuid, attr);
				}
				_uniqueExceptions.Add(item);
				if (TrackEvent != null)
				{
					AttrDic attrDic = new AttrDic();
					AttrDic attrDic2 = new AttrDic();
					attrDic.Set("error", attrDic2);
					AttrDic attrDic3 = new AttrDic();
					attrDic2.Set("unity_exception", attrDic3);
					attrDic3.SetValue("uuid", uuid);
					attrDic3.SetValue("message", logString);
					attrDic3.SetValue("type", handled ? 1 : 0);
					TrackEvent("errors.unity_exception", attrDic);
				}
			}
		}

		private void TrackCrash(Report report)
		{
			if (TrackEvent != null)
			{
				AttrDic attrDic = new AttrDic();
				AttrDic attrDic2 = new AttrDic();
				attrDic.Set("error", attrDic2);
				AttrDic attrDic3 = new AttrDic();
				attrDic2.Set("mobile", attrDic3);
				attrDic3.SetValue("uuid", report.Uuid);
				attrDic3.SetValue("crash_timestamp", report.Timestamp);
				attrDic3.SetValue("type", report.OutOfMemory ? 1 : 0);
				TrackEvent("errors.mobile_crash_triggered", attrDic, delegate
				{
					CreateCrashLog(report);
				});
			}
			else
			{
				CreateCrashLog(report);
			}
		}

		private void CreateCrashLog(Report report)
		{
			string breadcrumb = string.Empty;
			if (_breadcrumbManager != null)
			{
				breadcrumb = _breadcrumbManager.OldBreadcrumb;
			}
			SocialPointCrashLog attr = new SocialPointCrashLog(report, _deviceInfo, UserId, breadcrumb);
			_crashStorage.Save(report.Uuid, attr);
			SendCrashLog(report.Uuid);
			report.Remove();
		}

		private IEnumerator UpdateCoroutine()
		{
			while (true)
			{
				Update();
				yield return true;
			}
		}

		protected virtual void Update()
		{
			if (_lastSendTimestamp + (long)_currentSendInterval < TimeUtils.Timestamp)
			{
				SendExceptionLogs();
			}
		}

		private void ConnectAppEvents(IAppEvents appEvents)
		{
			appEvents.ReceivedMemoryWarning += OnMemoryWarning;
			appEvents.RegisterWillGoBackground(0, OnWillGoBackground);
			appEvents.WasOnBackground += OnWillGoForeground;
			appEvents.LevelWasLoaded += OnLevelWasLoaded;
			appEvents.ApplicationQuit += OnApplicationQuit;
			appEvents.RegisterGameWasLoaded(0, OnGameWasLoaded);
		}

		private void DisconnectAppEvents(IAppEvents appEvents)
		{
			appEvents.ReceivedMemoryWarning -= OnMemoryWarning;
			appEvents.UnregisterWillGoBackground(OnWillGoBackground);
			appEvents.WasOnBackground -= OnWillGoForeground;
			appEvents.LevelWasLoaded -= OnLevelWasLoaded;
			appEvents.ApplicationQuit -= OnApplicationQuit;
			appEvents.UnregisterGameWasLoaded(OnGameWasLoaded);
		}

		private void OnMemoryWarning()
		{
			if (_breadcrumbManager != null)
			{
				_breadcrumbManager.Log("Memory Warning");
			}
			LastMemoryWarningTimestamp = TimeUtils.Timestamp;
		}

		private void OnLevelWasLoaded(int level)
		{
			ClearUniqueExceptions();
		}

		private void OnGameWasLoaded()
		{
			if (_updateCoroutine == null)
			{
				Enable();
			}
		}

		private void OnApplicationQuit()
		{
			if (_breadcrumbManager != null)
			{
				_breadcrumbManager.RemoveData();
			}
		}

		private void OnWillGoBackground()
		{
			WasOnBackground = true;
		}

		private void OnWillGoForeground()
		{
			WasOnBackground = false;
			SendExceptionLogs();
		}
	}
}
