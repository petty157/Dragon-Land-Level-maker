using System;
using System.Collections.Generic;
using FyberPlugin;
using UnityEngine;

public class VideoAdManager : MonoBehaviour
{
	private const string CloseFinished = "CLOSE_FINISHED";

	private const string CloseAborted = "CLOSE_ABORTED";

	private const string CloseError = "ERROR";

	private const string Param1Key = "pub0";

	private const string Param2Key = "pub1";

	private const string ProviderInfo = "offerwall";

	private bool _enabled;

	private bool _notifyUser;

	private bool _useVirtualCurrency;

	private bool _rewardedVideoRequested;

	private bool _offerWallRequested;

	private Ad _rewardedVideoAd;

	private Ad _offerWallAd;

	private Action _rewardVideoAdAvailable;

	private Action _offerWallAvailable;

	private bool was_paused = true;

	public bool IsSDKLoaded { get; protected set; }

	private void OnApplicationPause(bool pauseStatus)
	{
		if (_enabled)
		{
			was_paused = true;
#if UNITY_ANDROID && !UNITY_EDITOR
			FyberAdColonyFix.AndroidPause();
#endif
		}
	}

	private void Update()
	{
		if (_enabled && was_paused)
		{
			was_paused = false;
#if UNITY_ANDROID && !UNITY_EDITOR
			FyberAdColonyFix.AndroidResume();
#endif
		}
	}

	public virtual void Init(bool notifyUser, bool userVirtualCurrency, bool enable, string appId, string userId, string securityToken)
	{
		_notifyUser = notifyUser;
		_useVirtualCurrency = userVirtualCurrency;
		_enabled = enable;
		if (_enabled)
		{
			Fyber.With(appId).WithUserId(userId).WithSecurityToken(securityToken)
				.Start();
#if UNITY_ANDROID && !UNITY_EDITOR
			FyberAdColonyFix.AndroidInitializePlugin();
#endif
			FyberCallback.AdAvailable += OnAdAvailable;
			FyberCallback.AdNotAvailable += OnAdNotAvailable;
			FyberCallback.RequestFail += OnRequestFail;
			FyberCallback.AdStarted += OnAdStarted;
			FyberCallback.AdFinished += OnAdFinished;
			FyberCallback.VirtualCurrencySuccess += OnCurrencyResponse;
			FyberCallback.VirtualCurrencyError += OnCurrencyErrorResponse;
		}
		IsSDKLoaded = true;
	}

	public void RegisterOnAdAvailable(Action action)
	{
		_rewardVideoAdAvailable = action;
	}

	public void UnregisterOnAdAvailable(Action action)
	{
		if (_rewardVideoAdAvailable == action)
		{
			_rewardVideoAdAvailable = null;
		}
	}

	public void RegisterOnOfferWallAvailable(Action action)
	{
		_offerWallAvailable = action;
	}

	public void UnRegisterOnOfferWallAvailable(Action action)
	{
		if (_offerWallAvailable == action)
		{
			_offerWallAvailable = null;
		}
	}

	private void OnAdAvailable(Ad ad)
	{
		AdAvailable(ad);
	}

	protected virtual void AdAvailable(Ad ad)
	{
		switch (ad.AdFormat)
		{
		case AdFormat.REWARDED_VIDEO:
			_rewardedVideoAd = ad;
			if (_rewardVideoAdAvailable != null)
			{
				_rewardVideoAdAvailable();
				_rewardVideoAdAvailable = null;
			}
			break;
		case AdFormat.OFFER_WALL:
			_offerWallAd = ad;
			if (_offerWallAvailable != null)
			{
				_offerWallAvailable();
				_offerWallAvailable = null;
			}
			break;
		}
	}

	private void OnAdNotAvailable(AdFormat adFormat)
	{
		AdNotAvailable(adFormat);
	}

	protected virtual void AdNotAvailable(AdFormat adFormat)
	{
		switch (adFormat)
		{
		case AdFormat.REWARDED_VIDEO:
			ResetRewardedVideo();
			break;
		case AdFormat.OFFER_WALL:
			ResetOfferWall();
			break;
		}
	}

	private void OnAdStarted(Ad ad)
	{
		AdStarted(ad);
	}

	protected virtual void AdStarted(Ad ad)
	{
		AdFormat adFormat = ad.AdFormat;
		if (adFormat == AdFormat.REWARDED_VIDEO)
		{
		}
	}

	private void OnAdFinished(AdResult result)
	{
		AdFinished(result);
	}

	protected virtual void AdFinished(AdResult result)
	{
		AdFormat adFormat = result.AdFormat;
		if (adFormat == AdFormat.REWARDED_VIDEO)
		{
		}
	}

	private void OnCurrencyResponse(VirtualCurrencyResponse response)
	{
		CurrencyResponse(response);
	}

	protected virtual void CurrencyResponse(VirtualCurrencyResponse response)
	{
	}

	private void OnCurrencyErrorResponse(VirtualCurrencyErrorResponse errorResponse)
	{
		CurrencyErrorResponse(errorResponse);
	}

	protected virtual void CurrencyErrorResponse(VirtualCurrencyErrorResponse errorResponse)
	{
	}

	private void OnRequestFail(RequestError error)
	{
		RequestFail(error);
	}

	protected virtual void RequestFail(RequestError error)
	{
		ResetRewardedVideo();
	}

	private void ResetRewardedVideo()
	{
		_rewardedVideoAd = null;
		_rewardedVideoRequested = false;
	}

	private void ResetOfferWall()
	{
		_offerWallAd = null;
		_offerWallRequested = false;
	}

	public void RequestRewardedVideo()
	{
		if (_enabled && !_rewardedVideoRequested)
		{
			if (_useVirtualCurrency)
			{
				VirtualCurrencyRequester requester = VirtualCurrencyRequester.Create();
				RewardedVideoRequester.Create().NotifyUserOnCompletion(_notifyUser).WithVirtualCurrencyRequester(requester)
					.Request();
			}
			else
			{
				RewardedVideoRequester.Create().NotifyUserOnCompletion(_notifyUser).Request();
			}
			_rewardedVideoRequested = true;
		}
	}

	public void RequestOfferWall()
	{
		if (_enabled && !_offerWallRequested)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("pub0", "offerwall");
			dictionary.Add("pub1", GlobalAppData.ShortVersion);
			OfferWallRequester.Create().CloseOnRedirect(true).AddParameters(dictionary)
				.Request();
			_offerWallRequested = true;
		}
	}

	public virtual void ShowRewardedVideo()
	{
		if (_rewardedVideoAd != null)
		{
			_rewardedVideoAd.Start();
			ResetRewardedVideo();
		}
	}

	public virtual void ShowWallOffer()
	{
		if (_offerWallAd != null)
		{
			_offerWallAd.Start();
			ResetOfferWall();
		}
	}

	public bool IsRewardedVideoAvailable()
	{
		return _rewardedVideoAd != null;
	}

	public bool IsOfferWallAvailable()
	{
		return _offerWallAd != null;
	}

	public bool IsEnabled()
	{
		return _enabled;
	}

	public bool RewardVideoFinished(AdResult result)
	{
		return result.AdFormat == AdFormat.REWARDED_VIDEO && result.Status == AdStatus.OK && "CLOSE_FINISHED" == result.Message;
	}
}
