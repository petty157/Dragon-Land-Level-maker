using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using SocialPoint.AppEvents;
using SocialPoint.Attributes;
using SocialPoint.IO;
using SocialPoint.ServerSync;
using SocialPoint.Utils;
using UnityEngine;

namespace SocialPoint.CrossPromotion
{
	public class CrossPromotionManager
	{
		public delegate void TrackEventDelegate(string eventName, AttrDic data = null, CommandErrorDelegate del = null);

		public delegate void CreateIconDelegate();

		public delegate void CreatePopupDelegate();

		private const int kCrossFailByAssetFailedErrorCode = 1;

		private const int kCrossFailByPopupTimeOutErrorCode = 2;

		private const string kAssetBundleExtension = ".assetBundle";

		private const string kAppsChecked = "xpromo_check_apps";

		private const string kLastAutoShowPopup = "xpromo_last_auto_show_popup";

		private const string kDefaultAppsToCheck = "es.socialpoint.DragonCity,es.socialpoint.MonsterLegends,es.parrotgames.restaurantcity,es.socialpoint.dragonland";

		public TrackEventDelegate TrackSystemEvent;

		public TrackEventDelegate TrackUrgentSystemEvent;

		public CreateIconDelegate CreateIcon;

		public CreatePopupDelegate CreatePopup;

		private CrossPromotionData _data;

		private string _assetsPath;

		private long _loginTime;

		private long _startTime;

		private bool _canOpenPopup;

		private bool _isAutoOpened;

		private bool _assetsReadyCalled;

		private List<string> _assetsFailed = new List<string>();

		private MonoBehaviour _behaviour;

		private IAttrStorage _storage;

		private IAppEvents _appEvents;

		private CrossPromotionIconConfiguration _iconConfig;

		private Coroutine _trackBannerClickEventTimeoutCoroutine;

		private int _remainingAssetsToDownload = -1;

		private List<WWW> _currentDownloads = new List<WWW>();

		private List<Coroutine> _currentDownloadsCoroutines = new List<Coroutine>();

		private Dictionary<string, Texture2D> _textures = new Dictionary<string, Texture2D>();

		private Texture2D _iconTexture;

		public CrossPromotionData Data
		{
			get
			{
				return _data;
			}
			private set
			{
				_data = value;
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

		public CrossPromotionManager(MonoBehaviour behaviour)
		{
			_behaviour = behaviour;
			_storage = new PlayerPrefsAttrStorage();
			_assetsPath = PathsManager.TemporaryCachePath;
			Reset();
		}

		private void ConnectAppEvents(IAppEvents appEvents)
		{
		}

		private void DisconnectAppEvents(IAppEvents appEvents)
		{
		}

		private void Reset()
		{
			DisposePopupTextures();
			DisposeIconTexture();
			ResetCurrentDownloads();
			_data = null;
			_loginTime = 0L;
			_startTime = 0L;
			_canOpenPopup = false;
			_isAutoOpened = false;
			_assetsReadyCalled = false;
			_assetsFailed.Clear();
			_iconConfig = null;
			_trackBannerClickEventTimeoutCoroutine = null;
			_remainingAssetsToDownload = -1;
		}

		private void ResetCurrentDownloads()
		{
			for (int i = 0; i < _currentDownloadsCoroutines.Count; i++)
			{
				if (_currentDownloadsCoroutines[i] != null)
				{
					_behaviour.StopCoroutine(_currentDownloadsCoroutines[i]);
				}
			}
			_currentDownloadsCoroutines.Clear();
			for (int j = 0; j < _currentDownloads.Count; j++)
			{
				if (_currentDownloads[j] != null)
				{
					_currentDownloads[j].Dispose();
				}
			}
			_currentDownloads.Clear();
		}

		public void OnGameWillRestart()
		{
			Reset();
		}

		public virtual bool CanOpenPopup()
		{
			if (_data == null)
			{
				return false;
			}
			return _data.showPopup && _data.bannerInfo.Count > 0 && CanOpenPopupByFreq();
		}

		public void Start()
		{
			if (_data != null)
			{
				_startTime = TimeUtils.Timestamp;
				_canOpenPopup = CanOpenPopup();
				DownloadAllAssets();
			}
		}

		public void Init(AttrDic config)
		{
			_data = new CrossPromotionData(config);
			_loginTime = TimeUtils.Timestamp;
			SendInitializedEvent();
			SaveGamesToCheck();
		}

		private bool CanOpenPopupByFreq()
		{
			bool result = true;
			if (_storage.Has("xpromo_last_auto_show_popup"))
			{
				long num = _storage.Load("xpromo_last_auto_show_popup").AsValue.ToLong();
				result = _startTime - num >= _data.popupFrequency;
			}
			return result;
		}

		private bool CanOpenPopupByTimeout()
		{
			return TimeUtils.Timestamp - _startTime < _data.popupTimeout;
		}

		private void DownloadAllAssets()
		{
			_assetsReadyCalled = false;
			HashSet<string> hashSet = new HashSet<string>();
			hashSet.Add(_data.iconImage);
			hashSet.Add(_data.popupTitleImage);
			foreach (KeyValuePair<int, CrossPromotionBannerData> item in _data.bannerInfo)
			{
				CrossPromotionBannerData value = item.Value;
				hashSet.Add(value.buttonTextImage);
				hashSet.Add(value.bgImage);
				hashSet.Add(value.iconImage);
			}
			_remainingAssetsToDownload = hashSet.Count;
			foreach (string item2 in hashSet)
			{
				LoadAssetFromCacheOrDownload(item2, OnAssetDownloaded);
			}
		}

		private bool AreAssetsReady()
		{
			if (_remainingAssetsToDownload != 0)
			{
				return false;
			}
			bool flag = true;
			flag &= FileUtils.Exists(FileUtils.Combine(_assetsPath, Path.GetFileName(_data.iconImage)));
			flag &= FileUtils.Exists(FileUtils.Combine(_assetsPath, Path.GetFileName(_data.popupTitleImage)));
			foreach (KeyValuePair<int, CrossPromotionBannerData> item in _data.bannerInfo)
			{
				CrossPromotionBannerData value = item.Value;
				flag &= FileUtils.Exists(FileUtils.Combine(_assetsPath, Path.GetFileName(value.buttonTextImage)));
				flag &= FileUtils.Exists(FileUtils.Combine(_assetsPath, Path.GetFileName(value.bgImage)));
				flag &= FileUtils.Exists(FileUtils.Combine(_assetsPath, Path.GetFileName(value.iconImage)));
			}
			return flag;
		}

		private void OnAssetsReady()
		{
			if (!_assetsReadyCalled)
			{
				_assetsReadyCalled = true;
				ResetCurrentDownloads();
				TryCreateIcon();
				TryAutoOpenPopup();
			}
		}

		private void OnAssetDownloaded(string url, bool success)
		{
			_remainingAssetsToDownload--;
			if (success)
			{
				if (AreAssetsReady())
				{
					OnAssetsReady();
				}
			}
			else if (_assetsFailed.Count == 0)
			{
				_assetsFailed.Add(url);
				SendCrossFailAssetFailedEvent();
			}
		}

		private void LoadAssetFromCacheOrDownload(string url, Action<string, bool> callback)
		{
			if (!string.IsNullOrEmpty(url))
			{
				_currentDownloadsCoroutines.Add(_behaviour.StartCoroutine(LoadAssetFromCacheOrDownloadCoroutine(url, callback)));
			}
			else
			{
				callback(url, false);
			}
		}

		private IEnumerator LoadAssetFromCacheOrDownloadCoroutine(string url, Action<string, bool> callback)
		{
			string filePath = FileUtils.Combine(_assetsPath, Path.GetFileName(url));
			if (!FileUtils.Exists(filePath))
			{
				WWW www = new WWW(DL_LevelMakerReleaseSafety.LocalFile(url, "local asset request"));
				_currentDownloads.Add(www);
				yield return www;
				_currentDownloads.Remove(www);
				if (!string.IsNullOrEmpty(www.error) || www.bytes == null)
				{
					www.Dispose();
					callback(url, false);
					yield break;
				}
				FileUtils.WriteAllBytes(filePath, www.bytes);
				www.Dispose();
			}
			callback(url, true);
		}

		private void SaveGamesToCheck()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string item in _data.appsToCheck)
			{
				stringBuilder.Append(item);
				stringBuilder.Append(",");
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			_storage.Save("xpromo_check_apps", new AttrString(stringBuilder.ToString()));
		}

		public string CheckedApps()
		{
			string text = null;
			if (_storage.Has("xpromo_check_apps"))
			{
				text = _storage.Load("xpromo_check_apps").AsValue.ToString();
			}
			if (string.IsNullOrEmpty(text))
			{
				text = "es.socialpoint.DragonCity,es.socialpoint.MonsterLegends,es.parrotgames.restaurantcity,es.socialpoint.dragonland";
			}
			return text;
		}

		public string InstalledApps()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = CheckedApps();
			string[] array = text.Split(',');
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				if (NativeUtils.IsInstalled(text2))
				{
					stringBuilder.Append(text2);
					stringBuilder.Append(",");
				}
			}
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Remove(stringBuilder.Length - 1, 1);
			}
			return stringBuilder.ToString();
		}

		private void TryCreateIcon()
		{
			if (_data.showIcon)
			{
				CreateIcon();
			}
		}

		private void TryAutoOpenPopup()
		{
			bool flag = CanOpenPopupByTimeout();
			if (_canOpenPopup && !flag)
			{
				SendCrossFailPopupTimeoutEvent();
			}
			if (_canOpenPopup && flag)
			{
				_storage.Save("xpromo_last_auto_show_popup", new AttrLong(TimeUtils.Timestamp));
				_isAutoOpened = true;
				CreatePopup();
			}
		}

		public void TryOpenPopup()
		{
			if (AreAssetsReady())
			{
				_isAutoOpened = false;
				CreatePopup();
			}
		}

		private AttrDic GetEventBasicInformation(bool setIconId, bool setAutoOpen)
		{
			AttrDic attrDic = new AttrDic();
			attrDic.SetValue("xpromoid", _data.id);
			attrDic.SetValue("init_ts", _loginTime);
			if (setAutoOpen)
			{
				attrDic.SetValue("automatically", _isAutoOpened);
			}
			if (setIconId)
			{
				attrDic.SetValue("id", _data.iconId);
			}
			return attrDic;
		}

		private void AddBannerListData(AttrDic data)
		{
			AttrList attrList = new AttrList();
			int num = 0;
			foreach (KeyValuePair<int, CrossPromotionBannerData> item in _data.bannerInfo)
			{
				CrossPromotionBannerData value = item.Value;
				AttrDic attrDic = new AttrDic();
				attrDic.SetValue("id", value.uid);
				attrDic.SetValue("xpromo_game", value.game);
				attrDic.SetValue("installed", NativeUtils.IsInstalled(value.appId));
				attrDic.SetValue("position", num);
				attrList.Add(attrDic);
				num++;
			}
			data.Set("banners", attrList);
		}

		private void SendInitializedEvent()
		{
			AttrDic eventBasicInformation = GetEventBasicInformation(false, false);
			AddBannerListData(eventBasicInformation);
			TrackSystemEvent("cross.initialized", eventBasicInformation);
		}

		public void SendIconImpressedEvent()
		{
			TrackSystemEvent("cross.icon_impressed", GetEventBasicInformation(true, false));
		}

		public void SendIconClickedEvent()
		{
			TrackSystemEvent("cross.icon_clicked", GetEventBasicInformation(true, false));
		}

		public void SendPopupImpressedEvent()
		{
			AttrDic eventBasicInformation = GetEventBasicInformation(false, true);
			AddBannerListData(eventBasicInformation);
			TrackSystemEvent("cross.popup_impressed", eventBasicInformation);
		}

		public void SendBannerImpressedEvent(int uid, int position)
		{
			AttrDic eventBasicInformation = GetEventBasicInformation(false, true);
			CrossPromotionBannerData crossPromotionBannerData = _data.bannerInfo[uid];
			eventBasicInformation.SetValue("id", uid);
			eventBasicInformation.SetValue("position", position);
			eventBasicInformation.SetValue("xpromo_game", crossPromotionBannerData.game);
			eventBasicInformation.SetValue("installed", NativeUtils.IsInstalled(crossPromotionBannerData.appId));
			TrackSystemEvent("cross.banner_impressed", eventBasicInformation);
		}

		public void SendBannerClickedEvent(int uid, int position, bool urgent, bool currentGame, Action endCallback)
		{
			AttrDic eventBasicInformation = GetEventBasicInformation(false, true);
			CrossPromotionBannerData crossPromotionBannerData = _data.bannerInfo[uid];
			eventBasicInformation.SetValue("id", uid);
			eventBasicInformation.SetValue("position", position);
			eventBasicInformation.SetValue("xpromo_game", crossPromotionBannerData.game);
			eventBasicInformation.SetValue("installed", NativeUtils.IsInstalled(crossPromotionBannerData.appId));
			eventBasicInformation.SetValue("urgent", urgent);
			if (urgent)
			{
				_trackBannerClickEventTimeoutCoroutine = _behaviour.StartCoroutine(TrackBannerClickEventTimeoutCoroutine(uid, position, endCallback));
				TrackUrgentSystemEvent("cross.banner_clicked", eventBasicInformation, delegate
				{
					if (_trackBannerClickEventTimeoutCoroutine != null)
					{
						_behaviour.StopCoroutine(_trackBannerClickEventTimeoutCoroutine);
						_trackBannerClickEventTimeoutCoroutine = null;
						endCallback();
						OpenApp(uid);
					}
				});
			}
			else
			{
				TrackSystemEvent("cross.banner_clicked", eventBasicInformation);
				endCallback();
				if (!currentGame)
				{
					OpenApp(uid);
				}
			}
		}

		private IEnumerator TrackBannerClickEventTimeoutCoroutine(int uid, int position, Action endCallback)
		{
			yield return new WaitForSeconds(_data.trackTimeout);
			_trackBannerClickEventTimeoutCoroutine = null;
			SendBannerClickedEvent(uid, position, false, false, endCallback);
		}

		public void SendPopupClosedEvent(long timeDisplayed)
		{
			AttrDic eventBasicInformation = GetEventBasicInformation(false, true);
			eventBasicInformation.SetValue("time_displayed", timeDisplayed);
			AddBannerListData(eventBasicInformation);
			TrackSystemEvent("cross.popup_closed", eventBasicInformation);
		}

		private void SendCrossFailAssetFailedEvent()
		{
			AttrDic attrDic = new AttrDic();
			attrDic.SetValue("error", 1);
			AttrList attrList = new AttrList();
			foreach (string item in _assetsFailed)
			{
				AttrDic attrDic2 = new AttrDic();
				attrDic2.SetValue("src", item);
				attrList.Add(attrDic2);
			}
			attrDic.Set("assets", attrList);
			TrackSystemEvent("cross.failed", attrDic);
		}

		private void SendCrossFailPopupTimeoutEvent()
		{
			AttrDic attrDic = new AttrDic();
			attrDic.SetValue("error", 2);
			TrackSystemEvent("cross.failed", attrDic);
		}

		private void OpenApp(int uid)
		{
			CrossPromotionBannerData crossPromotionBannerData = _data.bannerInfo[uid];
			if (NativeUtils.IsInstalled(crossPromotionBannerData.appId))
			{
				NativeUtils.OpenApp(crossPromotionBannerData.appId);
			}
			else
			{
				NativeUtils.OpenStore(crossPromotionBannerData.storeId);
			}
		}

		private Texture2D GetTexture2DForImage(string url)
		{
			string path = FileUtils.Combine(_assetsPath, Path.GetFileName(url));
			byte[] array = FileUtils.ReadAllBytes(path);
			if (array != null)
			{
				Texture2D texture2D = new Texture2D(0, 0);
				if (texture2D.LoadImage(array))
				{
					return texture2D;
				}
			}
			return null;
		}

		public Texture2D GetTexture2DForPopupImage(string url)
		{
			Texture2D value;
			_textures.TryGetValue(url, out value);
			if (value == null)
			{
				value = GetTexture2DForImage(url);
				_textures.Add(url, value);
			}
			return value;
		}

		public Texture2D GetIconImage()
		{
			if (_iconTexture == null && IsIconAnImage())
			{
				_iconTexture = GetTexture2DForImage(_data.iconImage);
			}
			return _iconTexture;
		}

		public CrossPromotionIconConfiguration GetIconConfiguration()
		{
			if (_iconConfig == null)
			{
				string path = FileUtils.Combine(_assetsPath, Path.GetFileName(_data.iconImage));
				AssetBundle assetBundle = AssetBundle.LoadFromFile(path);
				if (assetBundle != null)
				{
					GameObject gameObject = UnityEngine.Object.Instantiate(assetBundle.mainAsset) as GameObject;
					if (gameObject != null)
					{
						_iconConfig = gameObject.GetComponent<CrossPromotionIconConfiguration>();
					}
					assetBundle.Unload(false);
				}
			}
			return _iconConfig;
		}

		public void DisposePopupTextures()
		{
			foreach (KeyValuePair<string, Texture2D> texture in _textures)
			{
				if (texture.Value != null)
				{
					texture.Value.Destroy();
				}
			}
			_textures.Clear();
		}

		private void DisposeIconTexture()
		{
			if (_iconTexture != null)
			{
				_iconTexture.Destroy();
				_iconTexture = null;
			}
		}

		public bool CanShowIcon()
		{
			return _data != null && _data.showIcon && AreAssetsReady();
		}

		public bool IsIconAnImage()
		{
			return Path.GetExtension(_data.iconImage) != ".assetBundle";
		}
	}
}
