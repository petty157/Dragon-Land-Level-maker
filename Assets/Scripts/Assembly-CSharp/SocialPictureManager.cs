using System;
using System.Collections;
using System.Collections.Generic;
using Facebook.MiniJSON;
using Facebook.Unity;
using UnityEngine;

public class SocialPictureManager : MonoBehaviour
{
	public class FacebookAvatar
	{
		public Callback callback;

		public Texture texture;
	}

	public delegate void Callback(Texture texture);

	private delegate void LoadPictureCallback(Texture texture);

	private Dictionary<string, FacebookAvatar> _sFBAvatars;

	private static SocialPictureManager _instance;

	public static SocialPictureManager Instance
	{
		get
		{
			return _instance;
		}
	}

	private void Awake()
	{
		_instance = this;
	}

	private void Start()
	{
		_sFBAvatars = new Dictionary<string, FacebookAvatar>();
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	public void getAvatar(string userId, Callback callback)
	{
		if (_sFBAvatars.ContainsKey(userId))
		{
			FacebookAvatar facebookAvatar = _sFBAvatars[userId];
			if (facebookAvatar.texture == null)
			{
				facebookAvatar.callback = (Callback)Delegate.Combine(facebookAvatar.callback, callback);
			}
			else
			{
				callback(facebookAvatar.texture);
			}
			return;
		}
		FacebookAvatar fbAvatar = new FacebookAvatar();
		_sFBAvatars.Add(userId, fbAvatar);
		FacebookAvatar facebookAvatar2 = fbAvatar;
		facebookAvatar2.callback = (Callback)Delegate.Combine(facebookAvatar2.callback, callback);
		if (userId.Length > 2)
		{
			LoadPictureAPI(GetPictureURL(userId, 64, 64), delegate(Texture pictureTexture)
			{
				if (pictureTexture != null)
				{
					fbAvatar.texture = pictureTexture;
					if (fbAvatar.callback != null)
					{
						fbAvatar.callback(pictureTexture);
						fbAvatar.callback = null;
					}
				}
			});
			return;
		}
		string url = "file://" + Application.streamingAssetsPath + "/FriendThumbs/fb_thumb_" + userId + ".jpg";
		StartCoroutine(LoadPictureEnumerator(url, delegate(Texture pictureTexture)
		{
			if (pictureTexture != null)
			{
				fbAvatar.texture = pictureTexture;
				if (fbAvatar.callback != null)
				{
					fbAvatar.callback(pictureTexture);
					fbAvatar.callback = null;
				}
			}
		}));
	}

	public void cancelGetAvatar(string userId, Callback callback)
	{
		if (_sFBAvatars.ContainsKey(userId))
		{
			FacebookAvatar facebookAvatar = _sFBAvatars[userId];
			facebookAvatar.callback = (Callback)Delegate.Remove(facebookAvatar.callback, callback);
		}
	}

	public static string GetPictureURL(string facebookID, int? width = null, int? height = null, string type = null)
	{
		string text = string.Format("/{0}/picture", facebookID);
		string text2 = ((!width.HasValue) ? string.Empty : ("&width=" + width));
		text2 += ((!height.HasValue) ? string.Empty : ("&height=" + height));
		text2 += ((type == null) ? string.Empty : ("&type=" + type));
		text2 += "&redirect=false";
		if (text2 != string.Empty)
		{
			text = text + "?g" + text2;
		}
		return text;
	}

	public static string DeserializePictureURLString(string response)
	{
		return DeserializePictureURLObject(Json.Deserialize(response));
	}

	public static string DeserializePictureURLObject(object pictureObj)
	{
		Dictionary<string, object> dictionary = (Dictionary<string, object>)((Dictionary<string, object>)pictureObj)["data"];
		object value = null;
		if (dictionary.TryGetValue("url", out value))
		{
			return (string)value;
		}
		return null;
	}

	private IEnumerator LoadPictureEnumerator(string url, LoadPictureCallback callback)
	{
		WWW www = new WWW(DL_LevelMakerReleaseSafety.LocalFile(url, "local asset request"));
		yield return www;
		callback(www.texture);
	}

	private void LoadPictureAPI(string url, LoadPictureCallback callback)
	{
		FB.API(url, HttpMethod.GET, delegate(IGraphResult result)
		{
			if (result.Error != null)
			{
				Debug.LogError(result.Error);
			}
			else
			{
				string url2 = DeserializePictureURLString(result.RawResult);
				StartCoroutine(LoadPictureEnumerator(url2, callback));
			}
		});
	}

	private void LoadPictureURL(string url, LoadPictureCallback callback)
	{
		StartCoroutine(LoadPictureEnumerator(url, callback));
	}
}
