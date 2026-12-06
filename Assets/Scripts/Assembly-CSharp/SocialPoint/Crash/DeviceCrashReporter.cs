using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using SocialPoint.Hardware;
using SocialPoint.IO;
using SocialPoint.Network;
using UnityEngine;

namespace SocialPoint.Crash
{
	public class DeviceCrashReporter : BaseCrashReporter
	{
		private class DeviceReport : Report
		{
			private long _timestamp;

			private string _crashVersion;

			private string CrashPath { get; set; }

			private string LogPath { get; set; }

			public override string StackTrace
			{
				get
				{
					string result = null;
					byte[] content;
					if (TryReadFile(CrashPath, out content))
					{
						int num = 4 * (int)Math.Ceiling((double)content.Length / 3.0);
						char[] array = new char[num];
						int count = Convert.ToBase64CharArray(content, 0, content.Length, array, 0);
						content = Encoding.UTF8.GetBytes(array, 0, count);
						result = Encoding.UTF8.GetString(content);
					}
					return result;
				}
			}

			public override long Timestamp
			{
				get
				{
					return _timestamp;
				}
			}

			public override string CrashVersion
			{
				get
				{
					return _crashVersion;
				}
			}

			public override string Log
			{
				get
				{
					string result = string.Empty;
					byte[] content;
					if (TryReadFile(LogPath, out content))
					{
						result = Encoding.UTF8.GetString(content);
					}
					return result;
				}
			}

			public DeviceReport(string fullCrashPath)
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fullCrashPath);
				string logPath = Path.GetDirectoryName(fullCrashPath) + Path.DirectorySeparatorChar + fileNameWithoutExtension + ".logcat";
				string[] separator = new string[1] { "-" };
				string[] array = fileNameWithoutExtension.Split(separator, StringSplitOptions.None);
				_timestamp = long.Parse(array[0]);
				_crashVersion = ((array.Length <= 1) ? string.Empty : array[1]);
				CrashPath = fullCrashPath;
				LogPath = logPath;
			}

			private static bool TryReadFile(string filePath, out byte[] content)
			{
				bool result = false;
				content = null;
				if (FileUtils.ExistsFile(filePath))
				{
					try
					{
						content = FileUtils.ReadAllBytes(filePath);
						result = true;
					}
					catch (Exception ex)
					{
						content = Encoding.UTF8.GetBytes(string.Format("Error reading crash file {0} : {1}", filePath, ex.Message));
					}
				}
				return result;
			}

			public override void Remove()
			{
				if (FileUtils.ExistsFile(CrashPath))
				{
					FileUtils.DeleteFile(CrashPath);
				}
				if (FileUtils.ExistsFile(LogPath))
				{
					FileUtils.DeleteFile(LogPath);
				}
			}

			public override string ToString()
			{
				return "[Crash " + base.Uuid + " : " + Timestamp + " Paths [ " + CrashPath + " " + LogPath + " ]]";
			}
		}

		private const string PluginModuleName = "sp_unity_crash_reporter";

		public const string CrashesFolder = "/crashes/";

		public const string CrashExtension = ".crash";

		public const string LogExtension = ".logcat";

		public const string FileSeparator = "-";

		private string _crashesBasePath;

		private UIntPtr _nativeObject;

		private DeviceCrashReporterListener _listener;

		public DeviceCrashReporter(MonoBehaviour behaviour, IHttpClient client, IDeviceInfo deviceInfo, BreadcrumbManager breadcrumbManager = null)
			: base(behaviour, client, deviceInfo, breadcrumbManager)
		{
			_crashesBasePath = PathsManager.PersistentDataPath + "/crashes/";
			if (!Directory.Exists(_crashesBasePath))
			{
				Directory.CreateDirectory(_crashesBasePath);
			}
#if UNITY_EDITOR || UNITY_STANDALONE
			// No sp_unity_crash_reporter native plugin on PC
			_nativeObject = UIntPtr.Zero;
			_listener = null;
#else
			GameObject gameObject = new GameObject("SocialPoint.DeviceCrashReporterListener");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			_listener = gameObject.AddComponent<DeviceCrashReporterListener>();
			_nativeObject = SPUnityCrashReporterCreate(_crashesBasePath, deviceInfo.AppInfo.Version, "-", ".crash", ".logcat", _listener.gameObject.name);
#endif
		}

		[DllImport("sp_unity_crash_reporter")]
		private static extern void SPUnityCrashReporterEnable(UIntPtr ctx);

		[DllImport("sp_unity_crash_reporter")]
		private static extern void SPUnityCrashReporterDisable(UIntPtr ctx);

		[DllImport("sp_unity_crash_reporter")]
		private static extern void SPUnityCrashReporterForceCrash();

		[DllImport("sp_unity_crash_reporter")]
		private static extern UIntPtr SPUnityCrashReporterCreate(string path, string version, string separator, string crashExtension, string logExtension, string gameObject);

		[DllImport("sp_unity_crash_reporter")]
		private static extern void SPUnityCrashReporterDestroy(UIntPtr ctx);

		~DeviceCrashReporter()
		{
			if (_nativeObject != UIntPtr.Zero)
				SPUnityCrashReporterDestroy(_nativeObject);
		}

		protected override void OnEnable()
		{
			if (_nativeObject != UIntPtr.Zero)
				SPUnityCrashReporterEnable(_nativeObject);
		}

		protected override void OnDisable()
		{
			if (_nativeObject != UIntPtr.Zero)
				SPUnityCrashReporterDisable(_nativeObject);
		}

		protected override void OnDestroy()
		{
			if (_nativeObject != UIntPtr.Zero)
				SPUnityCrashReporterDisable(_nativeObject);
		}

		public override void ForceCrash()
		{
			if (_nativeObject != UIntPtr.Zero)
				SPUnityCrashReporterForceCrash();
			else
				throw new Exception("ForceCrash not available on PC");
		}

		protected override List<Report> GetPendingCrashes()
		{
			List<Report> list = new List<Report>();
			try
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(_crashesBasePath);
				FileInfo[] files = directoryInfo.GetFiles();
				FileInfo[] array = files;
				foreach (FileInfo fileInfo in array)
				{
					if (fileInfo.Extension == ".crash")
					{
						DeviceReport deviceReport = new DeviceReport(fileInfo.FullName);
						deviceReport.Uuid = fileInfo.Name;
						list.Add(deviceReport);
					}
				}
			}
			catch (DirectoryNotFoundException)
			{
				Debug.LogError(string.Format("Crash folder '{0}' not found.", _crashesBasePath));
			}
			catch (Exception arg)
			{
				Debug.LogError(string.Format("Exception getting pending crashes: {0}", arg));
			}
			return list;
		}
	}
}
