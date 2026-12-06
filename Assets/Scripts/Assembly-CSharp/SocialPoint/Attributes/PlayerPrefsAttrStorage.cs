using UnityEngine;

namespace SocialPoint.Attributes
{
	public class PlayerPrefsAttrStorage : IAttrStorage
	{
		public IAttrSerializer Serializer = new JsonAttrSerializer();

		public IAttrParser Parser = new JsonAttrParser();

		public string Prefix = string.Empty;

		public Attr Load(string key)
		{
			if (Prefix != null)
			{
				key = Prefix + key;
			}
			string text = PlayerPrefs.GetString(key, null);
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			return Parser.ParseString(text);
		}

		public bool Has(string key)
		{
			if (Prefix != null)
			{
				key = Prefix + key;
			}
			return PlayerPrefs.HasKey(key);
		}

		public void Save(string key, Attr attr)
		{
			string value = Serializer.SerializeString(attr);
			if (Prefix != null)
			{
				key = Prefix + key;
			}
			PlayerPrefs.SetString(key, value);
			PlayerPrefs.Save();
		}

		public void Remove(string key)
		{
			if (Prefix != null)
			{
				key = Prefix + key;
			}
			PlayerPrefs.DeleteKey(key);
		}
	}
}
