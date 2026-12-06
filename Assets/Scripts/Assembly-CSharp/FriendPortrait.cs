using System.Collections;
using SocialPoint.Base;
using UnityEngine;

public class FriendPortrait : AssetReferenceComponent
{
	public enum FriendType
	{
		FACEBOOK = 0,
		GAME_CENTER = 1,
		GOOGLE_PLAY = 2,
		FAKE = 3
	}

	public UISprite Background;

	public UITexture PortraitTexture;

	public GameObject LoadingObj;

	private string _userId;

	private void OnStart()
	{
		if (LoadingObj == null)
		{
			Background.enabled = false;
			PortraitTexture.enabled = false;
		}
	}

	private void OnEnable()
	{
		if (LoadingObj == null)
		{
			Background.enabled = false;
			PortraitTexture.enabled = false;
		}
	}

	public void SetFriend(UserState.SocialFriend friend)
	{
		if (LoadingObj != null)
		{
			LoadingObj.SetActive(true);
		}
		if (!friend.isFake())
		{
			SetFriend(friend.Platform, friend.socialId);
		}
		else
		{
			LoadFakeImage(friend.socialId);
		}
	}

	public void SetFriend(string provider, string id, Texture fakeText = null)
	{
		UserState.SocialPlatform socialPlatform = UserState.SocialPlatform.FAKE;
		switch (provider)
		{
		case "fb":
			socialPlatform = UserState.SocialPlatform.FACEBOOK;
			break;
		case "gp":
			socialPlatform = UserState.SocialPlatform.GOOGLE_PLAY;
			break;
		case "gc":
			socialPlatform = UserState.SocialPlatform.GAME_CENTER;
			break;
		}
		if (socialPlatform != UserState.SocialPlatform.FAKE)
		{
			SetFriend(socialPlatform, id);
		}
	}

	private void DownloadDragonThumbnail()
	{
		TextureDownloader textureDownloader = base.gameObject.GetComponent<TextureDownloader>();
		if (textureDownloader == null)
		{
			textureDownloader = base.gameObject.AddComponent<TextureDownloader>();
		}
		textureDownloader.LoadingSprite = LoadingObj;
		textureDownloader.TextureObject = PortraitTexture;
		textureDownloader.SetTexture("dragon_no_thumbnail");
	}

	private void SetFriend(UserState.SocialPlatform platform, string id)
	{
		_userId = id;
		string id2 = string.Concat(platform, "_", id);
		if (!ServiceLocator.Instance.SocialPictureReference.IsStored(id2))
		{
			switch (platform)
			{
			case UserState.SocialPlatform.FACEBOOK:
				StartCoroutine(LoadFacebookImage(id));
				break;
			case UserState.SocialPlatform.GAME_CENTER:
				LoadGameCenterImage(id);
				break;
			case UserState.SocialPlatform.GOOGLE_PLAY:
				LoadGooglePlayImage(id);
				break;
			}
		}
		else
		{
			SetImage(ServiceLocator.Instance.SocialPictureReference.GetTexture(id2));
		}
	}

	private void SetImage(Texture text)
	{
		if (text != null)
		{
			PortraitTexture.mainTexture = text;
			Background.enabled = true;
			PortraitTexture.enabled = true;
		}
		if (LoadingObj != null)
		{
			LoadingObj.SetActive(false);
		}
	}

	private IEnumerator LoadFacebookImage(string userId)
	{
		string url = "http://graph.facebook.com/" + userId + "/picture?width=128&height=128";
		WWW www = new WWW(DL_LevelMakerReleaseSafety.LocalFile(url, "local asset request"));
		yield return www;
		if (string.IsNullOrEmpty(www.error))
		{
			ServiceLocator.Instance.SocialPictureReference.SetTexture(string.Concat(UserState.SocialPlatform.FACEBOOK, "_", _userId), www.texture);
			SetPortraitTexture(www.texture);
		}
		else
		{
			DownloadDragonThumbnail();
		}
	}

	private void LoadGameCenterImage(string userId)
	{
		DownloadDragonThumbnail();
	}

	private void LoadGooglePlayImage(string socialId)
	{
		Texture2D googleFriendPhoto = HttpConnectionManager.Instance.GetGoogleFriendPhoto(socialId);
		if (googleFriendPhoto != null)
		{
			ServiceLocator.Instance.SocialPictureReference.SetTexture(string.Concat(UserState.SocialPlatform.GOOGLE_PLAY, "_", _userId), googleFriendPhoto);
			SetPortraitTexture(googleFriendPhoto);
		}
		else
		{
			DownloadDragonThumbnail();
		}
	}

	private void LoadFakeImage(string fakeId)
	{
		string text = "fb_thumb_" + fakeId;
		if (DownloadManager.Instance.IsInBundle(text))
		{
			Object assetOrDownload = GetAssetOrDownload(text, true, 1);
			if (assetOrDownload != null)
			{
				SetPortraitTexture(assetOrDownload as Texture2D);
			}
		}
	}

	private void SetPortraitTexture(Texture2D tex)
	{
		if (LoadingObj != null)
		{
			LoadingObj.SetActive(false);
		}
		if (tex != null)
		{
			PortraitTexture.mainTexture = tex;
			Background.enabled = true;
			PortraitTexture.enabled = true;
		}
	}

	public override void OnAssetLoaded(Object loadedAsset)
	{
		base.OnAssetLoaded(loadedAsset);
		if (loadedAsset != null)
		{
			SetPortraitTexture(loadedAsset as Texture2D);
		}
	}

	private IEnumerator GameCenterPhotoCallback(string path, Error error)
	{
		if (string.IsNullOrEmpty(path) || !SocialPoint.Base.Error.IsNullOrEmpty(error))
		{
			if (error == null || error.HasError)
			{
			}
			DownloadDragonThumbnail();
			yield break;
		}
		string url = string.Empty;
		url = ((path[0] != '/') ? ("file:///" + path) : ("file://" + path));
		WWW www = new WWW(DL_LevelMakerReleaseSafety.LocalFile(url, "local asset request"));
		yield return www;
		if (www.error != null)
		{
			DownloadDragonThumbnail();
		}
		ServiceLocator.Instance.SocialPictureReference.SetTexture(string.Concat(UserState.SocialPlatform.GAME_CENTER, "_", _userId), www.texture);
		SetPortraitTexture(www.texture);
	}
}
