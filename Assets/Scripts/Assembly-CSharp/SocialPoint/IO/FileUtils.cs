using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using SocialPoint.Utils;
using UnityEngine;

namespace SocialPoint.IO
{
	public class FileUtils
	{
		public delegate bool OperationFilter(string src, string dst);

		private static WWW Download(string path)
		{
			WWW wWW = new WWW(DL_LevelMakerReleaseSafety.LocalFile(path, "local asset request"));
			while (!wWW.isDone)
			{
			}
			return wWW;
		}

		public static bool IsBinary(string path)
		{
			byte[] array = ReadAllBytes(path);
			for (int i = 1; i < 512 && i < array.Length; i++)
			{
				if (array[i] == 0 && array[i - 1] == 0)
				{
					return true;
				}
			}
			return false;
		}

		public static bool IsWritable(string path)
		{
			if (IsUrl(path))
			{
				return false;
			}
			FileInfo fileInfo = new FileInfo(path);
			return !fileInfo.Exists || !fileInfo.IsReadOnly;
		}

		public static string Combine(string basePath, string relPath)
		{
			if (IsUrl(basePath))
			{
				return new Uri(new Uri(basePath), relPath).AbsoluteUri;
			}
			return Path.Combine(basePath, relPath);
		}

		public static bool CopyFile(string from, string to, bool overwrite = false)
		{
			if (Exists(to) && !overwrite)
			{
				return false;
			}
			CheckWritablePath(to);
			byte[] bytes = ReadAllBytes(from);
			WriteAllBytes(to, bytes);
			return true;
		}

		public static bool ExistsFile(string path)
		{
			if (IsUrl(path))
			{
				WWW wWW = Download(path);
				return string.IsNullOrEmpty(wWW.error);
			}
			return File.Exists(path);
		}

		public static bool Exists(string path)
		{
			if (IsUrl(path))
			{
				WWW wWW = Download(path);
				return string.IsNullOrEmpty(wWW.error);
			}
			return File.Exists(path);
		}

		public static bool IsUrl(string path)
		{
			return path.Contains("://");
		}

		public static string ReadAllText(string path)
		{
			if (IsUrl(path))
			{
				WWW wWW = Download(path);
				return wWW.text;
			}
			return File.ReadAllText(path);
		}

		public static byte[] ReadAllBytes(string path)
		{
			if (IsUrl(path))
			{
				WWW wWW = Download(path);
				return wWW.bytes;
			}
			return File.ReadAllBytes(path);
		}

		public static void WriteAllBytes(string path, byte[] bytes)
		{
			CheckWritablePath(path);
			CreateFile(path, true);
			File.WriteAllBytes(path, bytes);
		}

		public static void WriteAllText(string path, string text)
		{
			CheckWritablePath(path);
			CreateFile(path, true);
			File.WriteAllText(path, text);
		}

		public static string[] GetFilesInDirectory(string path)
		{
			CheckLocalPath(path);
			path = Path.GetFullPath(path);
			string[] result = null;
			try
			{
				result = Directory.GetFiles(path);
			}
			catch (Exception e)
			{
				CatchException(e);
			}
			return result;
		}

		public static void CreateDirectory(string path)
		{
			if (!Directory.Exists(path))
			{
				CheckLocalPath(path);
				path = Path.GetFullPath(path);
				try
				{
					Directory.CreateDirectory(path);
				}
				catch (Exception e)
				{
					CatchException(e);
				}
			}
		}

		public static void CreateFile(string path, bool overwrite = false)
		{
			if (Exists(path) && !overwrite)
			{
				throw new IOException("File already exists.");
			}
			string directoryName = Path.GetDirectoryName(path);
			if (!string.IsNullOrEmpty(directoryName) && !Exists(directoryName))
			{
				CreateDirectory(directoryName);
			}
			File.Create(path).Close();
		}

		public static bool DeleteFile(string path)
		{
			if (IsUrl(path))
			{
				return false;
			}
			if (!ExistsFile(path))
			{
				return false;
			}
			File.Delete(path);
			return true;
		}

		public static bool Delete(string path)
		{
			if (!Exists(path))
			{
				return false;
			}
			FileAttributes attributes = File.GetAttributes(path);
			if ((attributes & FileAttributes.Directory) == FileAttributes.Directory)
			{
				Directory.Delete(path, true);
				return true;
			}
			File.Delete(path);
			return true;
		}

		private static void CheckWritablePath(string path)
		{
			if (!IsWritable(path))
			{
				throw new IOException("Path needs to be writable.");
			}
		}

		private static void CheckLocalPath(string path)
		{
			if (IsUrl(path))
			{
				throw new IOException("Path needs to be local.");
			}
		}

		public static string MakeRelativePath(string startFile, string targetFile)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (startFile == null || targetFile == null)
			{
				return null;
			}
			if (startFile == targetFile)
			{
				return Path.GetFileName(targetFile);
			}
			List<string> list = new List<string>(startFile.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
			List<string> list2 = new List<string>(targetFile.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
			for (int num = list.Count - 1; num >= 0; num--)
			{
				if (list[num] == ".")
				{
					list.RemoveAt(num);
				}
			}
			for (int num2 = list2.Count - 1; num2 >= 0; num2--)
			{
				if (list2[num2] == ".")
				{
					list2.RemoveAt(num2);
				}
			}
			int num3 = Math.Min(list.Count - 1, list2.Count - 1);
			int i;
			for (i = 0; i < num3 && StringComparer.OrdinalIgnoreCase.Equals(list[i], list2[i]); i++)
			{
			}
			if (i == 0 && Path.IsPathRooted(targetFile))
			{
				return targetFile;
			}
			for (int j = i; j < list.Count - 1; j++)
			{
				stringBuilder.AppendFormat("..{0}", Path.DirectorySeparatorChar);
			}
			for (int k = i; k < list2.Count; k++)
			{
				stringBuilder.Append(list2[k]);
				if (k + 1 < list2.Count)
				{
					stringBuilder.Append(Path.DirectorySeparatorChar);
				}
			}
			return stringBuilder.ToString();
		}

		public static bool IsDirectoryEmpty(string path)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(path);
			if (directoryInfo.Exists)
			{
				return directoryInfo.GetFileSystemInfos().Length == 0;
			}
			return false;
		}

		public static bool GlobMatch(string pattern, string value)
		{
			return StringUtils.GlobMatch(pattern, value);
		}

		public static void ReplaceFileNames(string path, string pattern, IDictionary<string, string> repls, OperationFilter dlg = null)
		{
			CheckLocalPath(path);
			Dictionary<Regex, string> dictionary = new Dictionary<Regex, string>();
			foreach (KeyValuePair<string, string> repl in repls)
			{
				dictionary.Add(new Regex(repl.Key), repl.Value);
			}
			string[] files = Directory.GetFiles(path);
			string[] array = files;
			foreach (string text in array)
			{
				string fileName = Path.GetFileName(text);
				if (!GlobMatch(pattern, fileName))
				{
					continue;
				}
				string text2 = fileName;
				foreach (KeyValuePair<Regex, string> item in dictionary)
				{
					text2 = item.Key.Replace(text2, item.Value);
				}
				text2 = Path.Combine(path, text2);
				if (text != text2 && (dlg == null || dlg(text, text2)))
				{
					File.Move(text, text2);
				}
			}
			string[] directories = Directory.GetDirectories(path);
			string[] array2 = directories;
			foreach (string text3 in array2)
			{
				string path2 = text3;
				string fileName2 = Path.GetFileName(text3);
				if (GlobMatch(pattern, fileName2))
				{
					string text4 = fileName2;
					foreach (KeyValuePair<Regex, string> item2 in dictionary)
					{
						text4 = item2.Key.Replace(text4, item2.Value);
					}
					text4 = Path.Combine(path, text4);
					if (text3 != text4)
					{
						if (dlg != null && !dlg(text3, text4))
						{
							continue;
						}
						Directory.Move(text3, text4);
					}
					path2 = text4;
				}
				ReplaceFileNames(path2, pattern, repls, dlg);
			}
		}

		public static void ReplaceTextInFile(string path, IDictionary<string, string> repls)
		{
			string text = ReadAllText(path);
			foreach (KeyValuePair<string, string> repl in repls)
			{
				text = new Regex(repl.Key).Replace(text, repl.Value);
			}
			WriteAllText(path, text);
		}

		public static string CleanPath(string path)
		{
			return path.TrimEnd(Path.DirectorySeparatorChar);
		}

		public static string[] Find(string src)
		{
			string dirOut;
			return Find(src, out dirOut);
		}

		public static string[] Find(string src, out string dirOut)
		{
			CheckLocalPath(src);
			SearchOption searchOption;
			string text;
			string text2;
			if (File.Exists(src))
			{
				searchOption = SearchOption.TopDirectoryOnly;
				text = null;
				text2 = null;
			}
			else if (Directory.Exists(src))
			{
				searchOption = SearchOption.AllDirectories;
				text = src;
				text2 = '*'.ToString();
			}
			else
			{
				if (src.Contains("**"))
				{
					src = src.Replace("**", '*'.ToString());
					searchOption = SearchOption.AllDirectories;
				}
				else
				{
					searchOption = SearchOption.TopDirectoryOnly;
				}
				text = GetWildcardBasePath(src);
				text2 = ((src.Length <= text.Length) ? '*'.ToString() : src.Substring(text.Length + 1));
			}
			string[] result;
			if (string.IsNullOrEmpty(text2) || string.IsNullOrEmpty(text) || !Directory.Exists(text))
			{
				result = ((!File.Exists(src)) ? new string[0] : new string[1] { src });
			}
			else
			{
				result = Directory.GetFiles(text, text2, searchOption);
				text = CleanPath(text) + Path.DirectorySeparatorChar;
			}
			dirOut = text;
			return result;
		}

		public static void Copy(string src, string dst, OperationFilter each = null)
		{
			CheckLocalPath(dst);
			string dirOut;
			string[] array = Find(src, out dirOut);
			string[] array2 = array;
			foreach (string text in array2)
			{
				string text2 = dst;
				if (dirOut != null && text.StartsWith(dirOut))
				{
					string path = text.Substring(dirOut.Length);
					text2 = Path.Combine(text2, path);
				}
				if (each == null || each(text, text2))
				{
					CopyFile(text, text2, true);
				}
			}
		}

		public static Dictionary<string, string> Compare(string src, string dst)
		{
			return Compare(src, dst, (string srcPath, string dstPath) => !CompareFiles(srcPath, dstPath));
		}

		public static Dictionary<string, string> Compare(string src, string dst, OperationFilter op)
		{
			return Compare(src, dst, true, op);
		}

		public static Dictionary<string, string> CompareSource(string src, string dst, OperationFilter op)
		{
			return Compare(src, dst, false, op);
		}

		public static Dictionary<string, string> CompareSource(string src, string dst)
		{
			return Compare(src, dst, false, (string srcPath, string dstPath) => !CompareFiles(srcPath, dstPath));
		}

		public static Dictionary<string, string> Compare(string src, string dst, bool checkDst, OperationFilter op)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			string dirOut;
			string[] array = Find(src, out dirOut);
			string[] array2 = array;
			foreach (string text in array2)
			{
				string text2 = dst;
				if (dirOut != null && text.StartsWith(dirOut))
				{
					string path = text.Substring(dirOut.Length);
					text2 = Path.Combine(text2, path);
				}
				if (op(text, text2))
				{
					dictionary[text] = text2;
				}
			}
			if (checkDst && dirOut != null)
			{
				if (Directory.Exists(dst) && IsWildcard(src))
				{
					string wildcardBasePath = GetWildcardBasePath(src);
					string path2 = '?'.ToString();
					if (src.Length > wildcardBasePath.Length)
					{
						path2 = src.Substring(wildcardBasePath.Length + 1);
					}
					dst = Path.Combine(dst, path2);
				}
				string dirOut2;
				string[] array3 = Find(dst, out dirOut2);
				string[] array4 = array3;
				foreach (string text3 in array4)
				{
					string text4 = dirOut;
					if (dirOut2 != null && text3.StartsWith(dirOut2))
					{
						string path3 = text3.Substring(dirOut2.Length);
						text4 = Path.Combine(text4, path3);
					}
					if (op(text4, text3))
					{
						dictionary[text4] = text3;
					}
				}
			}
			return dictionary;
		}

		public static bool IsWildcard(string path)
		{
			return StringUtils.IsWildcard(path);
		}

		public static string GetWildcardBasePath(string path)
		{
			path = CleanPath(path);
			int num = path.IndexOfAny(new char[2] { '?', '*' });
			if (num == -1)
			{
				return path;
			}
			num = path.LastIndexOf(Path.DirectorySeparatorChar, num, num + 1);
			if (num == -1)
			{
				return string.Empty;
			}
			return path.Substring(0, num);
		}

		public static string SetDefaultFileName(string path, string filename)
		{
			if (Directory.Exists(path) || path.EndsWith(Path.DirectorySeparatorChar.ToString()))
			{
				return Path.Combine(path, filename);
			}
			return path;
		}

		public static bool CompareFiles(string path1, string path2)
		{
			CheckLocalPath(path1);
			CheckLocalPath(path2);
			if (!File.Exists(path1))
			{
				return !File.Exists(path2);
			}
			if (!File.Exists(path2))
			{
				return !File.Exists(path1);
			}
			if (path1 == path2)
			{
				return true;
			}
			FileStream fileStream = new FileStream(path1, FileMode.Open, FileAccess.Read);
			FileStream fileStream2 = new FileStream(path2, FileMode.Open, FileAccess.Read);
			if (fileStream.Length != fileStream2.Length)
			{
				fileStream.Close();
				fileStream2.Close();
				return false;
			}
			int num;
			int num2;
			do
			{
				num = fileStream.ReadByte();
				num2 = fileStream2.ReadByte();
			}
			while (num == num2 && num != -1);
			fileStream.Close();
			fileStream2.Close();
			return num - num2 == 0;
		}

		private static void CatchException(Exception e)
		{
			Debug.LogException(e);
		}
	}
}
