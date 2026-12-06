using System.Collections.Generic;
using System.IO;
using SocialPoint.IO;

namespace SocialPoint.Attributes
{
	public class FileAttrStorage : IAttrStorage
	{
		private static Dictionary<string, uint> SyncStatus = new Dictionary<string, uint>();

		private IAttrSerializer _serializer;

		private IAttrParser _parser;

		private string _root = string.Empty;

		private string[] _storedKeys;

		private uint _syncId;

		public string[] StoredKeys
		{
			get
			{
				if (!Directory.Exists(_root))
				{
					_storedKeys = new string[0];
					return _storedKeys;
				}
				if (IsSynced())
				{
					return _storedKeys;
				}
				Sync();
				DirectoryInfo directoryInfo = new DirectoryInfo(_root);
				FileInfo[] files = directoryInfo.GetFiles();
				if (_storedKeys == null || _storedKeys.Length != files.Length)
				{
					_storedKeys = new string[files.Length];
				}
				for (int i = 0; i < files.Length; i++)
				{
					_storedKeys[i] = files[i].Name;
				}
				return _storedKeys;
			}
		}

		public FileAttrStorage()
			: this(new JsonAttrParser(), new JsonAttrSerializer(), PathsManager.PersistentDataPath)
		{
		}

		public FileAttrStorage(string root)
			: this(new JsonAttrParser(), new JsonAttrSerializer(), root)
		{
		}

		public FileAttrStorage(IAttrParser parser, IAttrSerializer serializer, string root)
		{
			_parser = parser;
			_serializer = serializer;
			_root = root;
		}

		private string GetPath(string key)
		{
			return string.Format("{0}/{1}", _root, key);
		}

		private bool IsSynced()
		{
			uint value;
			SyncStatus.TryGetValue(_root, out value);
			return _syncId == value && _storedKeys != null;
		}

		private void Invalidate()
		{
			uint value;
			SyncStatus.TryGetValue(_root, out value);
			SyncStatus[_root] = value + 1;
		}

		private void Sync()
		{
			SyncStatus.TryGetValue(_root, out _syncId);
		}

		public Attr Load(string key)
		{
			string path = GetPath(key);
			if (!FileUtils.Exists(path))
			{
				return null;
			}
			byte[] data = FileUtils.ReadAllBytes(path);
			return _parser.Parse(data);
		}

		public void Save(string key, Attr attr)
		{
			byte[] bytes = _serializer.Serialize(attr);
			string path = GetPath(key);
			string directoryName = Path.GetDirectoryName(path);
			FileUtils.CreateDirectory(directoryName);
			FileUtils.WriteAllBytes(path, bytes);
			Invalidate();
		}

		public bool Has(string key)
		{
			return FileUtils.Exists(GetPath(key));
		}

		public void Remove(string key)
		{
			FileUtils.Delete(GetPath(key));
			Invalidate();
		}
	}
}
