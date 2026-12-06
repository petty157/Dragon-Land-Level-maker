using System.IO;
using SocialPoint.IO;

namespace SocialPoint.Crash
{
	public class BreadcrumbManager
	{
		private const string LastSessionBreadcrumbsName = "old";

		private static bool _initialized;

		public string CurrentBreadcrumb
		{
			get
			{
				string path = BreadcrumbLogPath(string.Empty);
				if (!FileUtils.Exists(path))
				{
					return null;
				}
				return FileUtils.ReadAllText(path);
			}
		}

		public string OldBreadcrumb
		{
			get
			{
				string path = BreadcrumbLogPath("old");
				if (!FileUtils.Exists(path))
				{
					return null;
				}
				return FileUtils.ReadAllText(path);
			}
		}

		public BreadcrumbManager()
		{
			InitializeBreadcrumbFile();
		}

		private static void InitializeBreadcrumbFile()
		{
			if (!_initialized)
			{
				_initialized = true;
				string path = PathsManager.PersistentDataPath + "/breadcrumb/";
				if (!Directory.Exists(path))
				{
					Directory.CreateDirectory(path);
				}
				if (FileUtils.Exists(BreadcrumbLogPath(string.Empty)))
				{
					FileUtils.CopyFile(BreadcrumbLogPath(string.Empty), BreadcrumbLogPath("old"), true);
				}
				WriteToFileStream("Breadcrumb log.", false);
			}
		}

		public static string BreadcrumbLogPath(string uuid = "")
		{
			return string.Format("{0}/breadcrumb/Breadcrumb{1}.log", PathsManager.PersistentDataPath, (!(uuid != string.Empty)) ? string.Empty : ("-" + uuid));
		}

		public void Log(string info)
		{
			WriteToFileStream(info, true);
		}

		private static void WriteToFileStream(string info, bool append)
		{
			try
			{
				Breadcrumb breadcrumb = new Breadcrumb(info);
				using (StreamWriter streamWriter = new StreamWriter(BreadcrumbLogPath(string.Empty), append))
				{
					streamWriter.WriteLine(breadcrumb);
				}
			}
			catch
			{
			}
		}

		public void RemoveData()
		{
			FileUtils.Delete(BreadcrumbLogPath(string.Empty));
			FileUtils.Delete(BreadcrumbLogPath("old"));
		}
	}
}
