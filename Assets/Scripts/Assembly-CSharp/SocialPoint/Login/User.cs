using System;
using System.Collections.Generic;
using System.IO;
using SocialPoint.Attributes;
using SocialPoint.Utils;
using UnityEngine;

namespace SocialPoint.Login
{
	public class User
	{
		private Texture2D _photoTexture;

		public ulong Id { get; set; }

		public Dictionary<string, string> Names { get; set; }

		public Dictionary<string, string> PhotoPaths { get; set; }

		public List<UserMapping> Links { get; set; }

		public AttrDic Info { get; set; }

		public string TempId { get; set; }

		public Texture2D PhotoTexture
		{
			get
			{
				if (_photoTexture == null && File.Exists(PhotoPath))
				{
					byte[] data = File.ReadAllBytes(PhotoPath);
					_photoTexture = new Texture2D(1, 1);
					_photoTexture.LoadImage(data);
				}
				return _photoTexture;
			}
		}

		public UserMapping AppRequestRecipient
		{
			get
			{
				if (AppInstalled)
				{
					return new UserMapping(Id.ToString(), null);
				}
				if (Links.Count > 0)
				{
					return Links[0];
				}
				return default(UserMapping);
			}
		}

		public string Name
		{
			get
			{
				Dictionary<string, string>.Enumerator enumerator = Names.GetEnumerator();
				while (enumerator.MoveNext())
				{
					KeyValuePair<string, string> current = enumerator.Current;
					if (!string.IsNullOrEmpty(current.Value))
					{
						return current.Value;
					}
				}
				return null;
			}
		}

		public string PhotoPath
		{
			get
			{
				Dictionary<string, string>.Enumerator enumerator = PhotoPaths.GetEnumerator();
				while (enumerator.MoveNext())
				{
					KeyValuePair<string, string> current = enumerator.Current;
					if (!string.IsNullOrEmpty(current.Value))
					{
						return current.Value;
					}
				}
				return null;
			}
		}

		public bool AppInstalled
		{
			get
			{
				return Id != 0;
			}
		}

		public User()
			: this(0uL)
		{
		}

		public User(ulong userId, List<UserMapping> links = null, AttrDic info = null)
		{
			Id = userId;
			TempId = RandomUtils.GenerateSecurityToken();
			Names = new Dictionary<string, string>();
			PhotoPaths = new Dictionary<string, string>();
			Links = links ?? new List<UserMapping>();
			Info = info ?? new AttrDic();
		}

		public User(User other)
		{
			Id = other.Id;
			Names = other.Names;
			PhotoPaths = ((other.PhotoPaths == null) ? new Dictionary<string, string>() : new Dictionary<string, string>(other.PhotoPaths));
			Links = new List<UserMapping>(other.Links);
			Info = new AttrDic(other.Info);
			TempId = other.TempId;
		}

		[Obsolete("Use AppRequestRecipient property")]
		public UserMapping GetAppRequestRecipient()
		{
			return AppRequestRecipient;
		}

		public string GetExternalId(string provider)
		{
			List<UserMapping>.Enumerator enumerator = Links.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UserMapping current = enumerator.Current;
				if (current.Provider == provider)
				{
					return current.Id;
				}
			}
			return null;
		}

		public List<string> GetExternalIds(string provider)
		{
			List<string> list = new List<string>();
			List<UserMapping>.Enumerator enumerator = Links.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UserMapping current = enumerator.Current;
				if (current.Provider == provider)
				{
					list.Add(current.Id);
				}
			}
			return list;
		}

		public bool HasLink(string provider, string externalId = null)
		{
			List<UserMapping>.Enumerator enumerator = Links.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UserMapping current = enumerator.Current;
				if (current.Provider == provider && (externalId == null || current.Id == externalId))
				{
					return true;
				}
			}
			return false;
		}

		public bool HasExactLink(string provider, string externalId = null)
		{
			List<UserMapping>.Enumerator enumerator = Links.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UserMapping current = enumerator.Current;
				if (current.Provider == provider && current.Id == externalId)
				{
					return true;
				}
			}
			return false;
		}

		public bool AddLink(string externalId, string provider)
		{
			if (HasLink(provider, externalId))
			{
				return false;
			}
			Links.Add(new UserMapping(externalId, provider));
			return true;
		}

		public void AddName(string name, string provider = "")
		{
			Names[provider] = name;
		}

		public string GetName(string provider)
		{
			string value = null;
			Names.TryGetValue(provider, out value);
			return value;
		}

		[Obsolete("Use Name property")]
		public string GetName()
		{
			return Name + string.Empty;
		}

		public void AddPhotoPath(string photoPath, string provider = "")
		{
			PhotoPaths[provider] = photoPath;
		}

		public string GetPhotoPath(string provider)
		{
			string value = null;
			PhotoPaths.TryGetValue(provider, out value);
			return value;
		}

		[Obsolete("Use PhotoPath property")]
		public string GetPhotoPath()
		{
			return PhotoPath;
		}

		[Obsolete("Use AppInstalled property")]
		public bool UsesApp()
		{
			return AppInstalled;
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			User user = obj as User;
			if ((object)user == null)
			{
				return false;
			}
			return this == user;
		}

		public override int GetHashCode()
		{
			return (int)Id;
		}

		public bool Combine(User other)
		{
			if (this != other)
			{
				Id = other.Id;
				TempId = other.TempId;
				Links = new List<UserMapping>(other.Links);
				Info = new AttrDic(other.Info);
				PhotoPaths = new Dictionary<string, string>(other.PhotoPaths);
				Names = new Dictionary<string, string>(other.Names);
				return true;
			}
			return false;
		}

		public override string ToString()
		{
			return string.Format("[User: Id={0}, Names={1}, PhotoPaths={2}, Links={3}, Info={4}, TempId={5}]", Id, Name, PhotoPath, Links, Info, TempId);
		}

		public static bool operator ==(User lu, User ru)
		{
			if (object.ReferenceEquals(lu, null))
			{
				if (object.ReferenceEquals(ru, null))
				{
					return true;
				}
				return false;
			}
			if (object.ReferenceEquals(ru, null))
			{
				return false;
			}
			if (lu.AppInstalled && lu.Id == ru.Id)
			{
				return true;
			}
			List<UserMapping>.Enumerator enumerator = lu.Links.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UserMapping current = enumerator.Current;
				if (ru.HasLink(current.Provider, current.Id))
				{
					return true;
				}
			}
			return false;
		}

		public static bool operator !=(User lu, User ru)
		{
			return !(lu == ru);
		}
	}
}
