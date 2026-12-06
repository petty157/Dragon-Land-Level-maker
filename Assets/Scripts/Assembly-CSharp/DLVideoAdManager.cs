using System;
using DarkTonic.MasterAudio;
using FyberPlugin;

public class DLVideoAdManager : VideoAdManager
{
	public enum VideoAdSource
	{
		None = 0,
		RewardLive = 1,
		RewardResource = 2,
		GachaDoubleReward = 3
	}

	private double _rewardedVideoTS;

	private VideoAdSource _rewardSource;

	private string _showSource;

	private Action _videoAdStarted;

	private Action<bool> _videoAdFinished;

	private Action _offerWallStarted;

	private Action<bool> _offerWallFinished;

	public bool ShowVideoAdRewardAccesors
	{
		get
		{
			VideoAdsData videoAdsData = GameData.Instance.GetVideoAdsData();
			if (!UserState.Instance.LevelHasBeenCompleted(videoAdsData.MinLevelIdResourceRequired))
			{
				return false;
			}
			return true;
		}
	}

	public override void Init(bool notifyUser, bool userVirtualCurrency, bool enable, string appId, string userId, string securityToken)
	{
		base.Init(notifyUser, userVirtualCurrency, enable, appId, userId, securityToken);
		_rewardedVideoTS = 0.0;
	}

	public void RegisterOnAdStarted(Action action)
	{
		_videoAdStarted = (Action)Delegate.Combine(_videoAdStarted, action);
	}

	public void UnRegisterOnAdStarted(Action action)
	{
		_videoAdStarted = (Action)Delegate.Remove(_videoAdStarted, action);
	}

	public void RegisterOnOfferWallStarted(Action action)
	{
		_offerWallStarted = (Action)Delegate.Combine(_offerWallStarted, action);
	}

	public void UnRegisterOnOfferWallStarted(Action action)
	{
		_offerWallStarted = (Action)Delegate.Remove(_offerWallStarted, action);
	}

	public void RegisterOnAdFinished(Action<bool> action)
	{
		_videoAdFinished = (Action<bool>)Delegate.Combine(_videoAdFinished, action);
	}

	public void UnRegisterOnAdFinished(Action<bool> action)
	{
		_videoAdFinished = (Action<bool>)Delegate.Remove(_videoAdFinished, action);
	}

	public void RegisterOnOfferWallFinished(Action<bool> action)
	{
		_offerWallFinished = (Action<bool>)Delegate.Combine(_offerWallFinished, action);
	}

	public void UnRegisterOnOfferWallFinished(Action<bool> action)
	{
		_offerWallFinished = (Action<bool>)Delegate.Remove(_offerWallFinished, action);
	}

	public void UpdateLiveReward()
	{
		UserState.Instance.GetVideoAdsUserState().UpdateLiveReward(TimeEx.GetTimeStampMidNightD());
	}

	public bool IsVideoAdRewardLivesAvaliable(int currentLives)
	{
		if (!IsEnabled())
		{
			return false;
		}
		VideoAdsData videoAdsData = GameData.Instance.GetVideoAdsData();
		if (!UserState.Instance.LevelHasBeenCompleted(videoAdsData.MinLevelIdLivesRequired))
		{
			return false;
		}
		VideoAdsUserState videoAdsUserState = UserState.Instance.GetVideoAdsUserState();
		if (!videoAdsUserState.IsVideoAdRewardLivesAvaliable(currentLives, videoAdsData.MinLiveRequired, videoAdsData.DailyMaxLive, videoAdsData.CooldownLive, TimeEx.GetTimeStampD()))
		{
			return false;
		}
		return true;
	}

	public bool IsVideoGachaDoubleRewardAvaliable()
	{
		if (!IsEnabled())
		{
			return false;
		}
		VideoAdsData videoAdsData = GameData.Instance.GetVideoAdsData();
		return UserState.Instance.MaxLevelCompleted >= videoAdsData.MinLevelIdLivesRequired;
	}

	public bool IsVideoAdRewardResourceAvaliable()
	{
		if (!IsEnabled())
		{
			return false;
		}
		if (!ShowVideoAdRewardAccesors)
		{
			return false;
		}
		return UserState.Instance.GetVideoAdsUserState().UpdateRewardResource(TimeEx.GetTimeStampD());
	}

	public float VideoAdRewardResourceTimeLeft()
	{
		return UserState.Instance.GetVideoAdsUserState().VideoAdRewardResourceTimeLeft(TimeEx.GetTimeStampD());
	}

	protected override void AdStarted(Ad ad)
	{
		base.AdStarted(ad);
		switch (ad.AdFormat)
		{
		case AdFormat.REWARDED_VIDEO:
			_rewardedVideoTS = TimeEx.GetTimeStampD();
			EventTrackerHelper.VideoAdShow(_showSource);
			MasterAudio.PauseAllPlaylists();
			if (_videoAdStarted != null)
			{
				_videoAdStarted();
			}
			break;
		case AdFormat.OFFER_WALL:
			if (_offerWallStarted != null)
			{
				_offerWallStarted();
			}
			break;
		}
	}

	protected override void AdFinished(AdResult result)
	{
		bool obj = false;
		base.AdFinished(result);
		if (result.Status == AdStatus.Error)
		{
			SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.NoConnectionVideoAd);
		}
		else
		{
			AdFormat adFormat = result.AdFormat;
			if (adFormat != AdFormat.OFFER_WALL && adFormat == AdFormat.REWARDED_VIDEO)
			{
				MasterAudio.ResumeAllPlaylists();
				if (RewardVideoFinished(result))
				{
					obj = true;
					ResourceData resourceData = null;
					switch (_rewardSource)
					{
					case VideoAdSource.RewardLive:
						resourceData = UserState.Instance.GetVideoAdsUserState().WatchVideoForLiveReward(_rewardedVideoTS);
						break;
					case VideoAdSource.RewardResource:
						resourceData = UserState.Instance.GetVideoAdsUserState().WatchVideoForRewardResource(_rewardedVideoTS);
						break;
					}
					if (resourceData != null)
					{
						PopupVideoAdReward popupVideoAdReward = UIController.Instance.Push(POPUP_TYPE.VIDEO_AD_REWARD) as PopupVideoAdReward;
						if (popupVideoAdReward != null)
						{
							popupVideoAdReward.SetReward(_rewardSource, resourceData);
						}
					}
				}
				ClearRewardSource();
			}
		}
		switch (result.AdFormat)
		{
		case AdFormat.REWARDED_VIDEO:
			if (_videoAdFinished != null)
			{
				_videoAdFinished(obj);
			}
			break;
		case AdFormat.OFFER_WALL:
			if (_offerWallFinished != null)
			{
				_offerWallFinished(obj);
			}
			break;
		}
	}

	public void ShowOfferWall(string source)
	{
		_showSource = source;
		ShowWallOffer();
	}

	public void ShowRewardedVideoResource(string source)
	{
		_showSource = source;
		ShowRewardedVideo(VideoAdSource.RewardResource);
	}

	public void ShowGachaDoubleRewardVideoResource(string source)
	{
		_showSource = source;
		ShowRewardedVideo(VideoAdSource.GachaDoubleReward);
	}

	public void ShowRewardedVideoLive(string source)
	{
		_showSource = source;
		ShowRewardedVideo(VideoAdSource.RewardLive);
	}

	private void ShowRewardedVideo(VideoAdSource videoAdSource)
	{
		SetVideoAdSource(videoAdSource);
		ShowRewardedVideo();
	}

	public void UserStateLifeLost()
	{
		if (UserState.Instance.HasNoLives)
		{
			RequestRewardedVideo();
		}
	}

	private void SetVideoAdSource(VideoAdSource videoAdSource)
	{
		_rewardSource = videoAdSource;
	}

	private void ClearRewardSource()
	{
		SetVideoAdSource(VideoAdSource.None);
	}
}
