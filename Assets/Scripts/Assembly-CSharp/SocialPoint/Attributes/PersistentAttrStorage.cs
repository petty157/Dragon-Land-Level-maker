using System;
using System.Diagnostics;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.Attributes
{
	/// <summary>
	/// Android uses native PersistentAttrStorage via JNI.
	/// PC Editor / Standalone falls back to PlayerPrefs (same prefixing).
	/// </summary>
	public class PersistentAttrStorage : IAttrStorage
	{
		private readonly string _prefix;

		private IAttrSerializer _serializer;

		private IAttrParser _parser;

#if UNITY_ANDROID && !UNITY_EDITOR
		private AndroidJavaObject persistentAttrStorage;
#else
		private readonly PlayerPrefsAttrStorage _playerPrefs;
#endif

		public event Action<Exception> ExceptionThrown;

		public PersistentAttrStorage(string deviceUid, string prefix = "")
			: this(new JsonAttrParser(), new JsonAttrSerializer(), deviceUid, prefix)
		{
		}

		public PersistentAttrStorage(IAttrParser parser, IAttrSerializer serializer, string deviceUid, string prefix = "")
		{
			_parser = parser;
			_serializer = serializer;
			_prefix = prefix ?? string.Empty;
#if UNITY_ANDROID && !UNITY_EDITOR
			persistentAttrStorage = new AndroidJavaObject("es.socialpoint.unity.base.PersistentAttrStorage", AndroidContext.CurrentActivity, deviceUid);
#else
			_playerPrefs = new PlayerPrefsAttrStorage();
			_playerPrefs.Parser = parser;
			_playerPrefs.Serializer = serializer;
			_playerPrefs.Prefix = "pas_" + _prefix;
#endif
		}

		[Conditional("DEBUG_SPPERSISTENT")]
		private void DebugLog(string msg)
		{
		}

		public Attr Load(string key)
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			string data = persistentAttrStorage.Call<string>("getAttrForKey", new object[3]
			{
				_prefix,
				key,
				string.Empty
			});
			return _parser.ParseString(data);
#else
			return _playerPrefs.Load(key);
#endif
		}

		public void Save(string key, Attr attr)
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			persistentAttrStorage.Call<bool>("setAttrForKey", new object[3]
			{
				_prefix,
				key,
				_serializer.SerializeString(attr)
			});
#else
			_playerPrefs.Save(key, attr);
#endif
		}

		public void Remove(string key)
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			persistentAttrStorage.Call<bool>("removeAttrForKey", new object[2] { _prefix, key });
#else
			_playerPrefs.Remove(key);
#endif
		}

		public bool Has(string key)
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			return persistentAttrStorage.Call<bool>("contains", new object[2] { _prefix, key });
#else
			return _playerPrefs.Has(key);
#endif
		}
	}
}
