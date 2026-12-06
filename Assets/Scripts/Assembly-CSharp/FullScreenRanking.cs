using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FullScreenRanking : ScreenController
{
	public GameObject prefabRankingCell;

	public GameObject tabCampaignButton;

	public GameObject tabMultiplayerButton;

	public GameObject tabFastTrackButton;

	public GameObject tabNoCampaignButton;

	public GameObject tabNoMultiplayerButton;

	public GameObject tabNoFastTrackButton;

	public GameObject contentCampaign;

	public GameObject contentMultiplayer;

	public GameObject contentFastTrack;

	public GameObject contentWithoutFriends;

	public GameObject GCLogin;

	public GameObject GPLogin;

	public GameObject ShowFriendsButton;

	public GameObject globalButtonSelected;

	public GameObject globalButtonUnselected;

	public GameObject friendButtonSelected;

	public GameObject friendButtonUnselected;

	public GameObject shownCell;

	private GameObject _topPlayerCurrentContent;

	private GameObject _botPlayerCurrentContent;

	private SPScrollView _spscvCurrent;

	public SPScrollView spscvCampaign;

	public GameObject topPlayerCampaign;

	public GameObject botPlayerCampaign;

	public SPScrollView spscvFastTrack;

	public GameObject topPlayerFastTrack;

	public GameObject botPlayerFastTrack;

	public SPScrollView spscvMultiplayer;

	public UILabel globalTournamentLabel;

	public GameObject topPlayerMultiplayer;

	public GameObject botPlayerMultiplayer;

	private RankingMode pressedCategory;

	private FSRankings state;

	private float _updateTime = 60f;

	private bool rankInsideScroll;

	public GameObject LoadingSprite;

	private bool inited;

	private FriendPortrait _playerPortrait;

	private List<RankingCellData> rcdList;

	private void OnEnable()
	{
		_updateTime = GameData.Instance.GetGlobalSettingsByKey("time_refresh_ranking", 60f);
		LoadingSprite.SetActive(GameData.Instance.GetRankingData().GetRanking(RankingType.CAMPAIGN) == null);
		HttpConnectionManager.Instance.SendGetSocialRanking(UpdateIfNeeded);
		pressedCategory = RankingMode.GLOBAL;
		GlobalData globalByKey = GameData.Instance.GetGlobalByKey("minimum_open_ranking_friends");
		int num = ((globalByKey == null) ? 3 : globalByKey.Value.ToInt());
		if (GameData.Instance.GetRankingData().GetRanking(RankingType.CAMPAIGN_FRIENDS) != null && GameData.Instance.GetRankingData().GetRanking(RankingType.CAMPAIGN_FRIENDS).Count >= num)
		{
			pressedCategory = RankingMode.FRIENDS;
		}
		state = FSRankings.CAMPAIGN;
		spscvCampaign.popDel = UpdateScroll;
		spscvCampaign.itemPrefab = prefabRankingCell;
		spscvFastTrack.popDel = UpdateScroll;
		spscvFastTrack.itemPrefab = prefabRankingCell;
		spscvMultiplayer.popDel = UpdateScroll;
		spscvMultiplayer.itemPrefab = prefabRankingCell;
		spscvCampaign.SetExtraBuffer(16);
		spscvFastTrack.SetExtraBuffer(16);
		spscvMultiplayer.SetExtraBuffer(16);
		SetPlayerTexture();
		SetCategoryButtons();
		SelectedTab(state);
		if (ShowFriendsButton != null)
		{
			bool isFb = false;
			try
			{
				if (ServiceLocator.Instance != null && ServiceLocator.Instance.HttpManager != null && ServiceLocator.Instance.HttpManager.SPLogin != null && ServiceLocator.Instance.HttpManager.SPLogin.User != null)
				{
					isFb = ServiceLocator.Instance.HttpManager.SPLogin.User.IsFacebookEnabled;
				}
			}
			catch {}
			ShowFriendsButton.SetActive(isFb);
		}
		DL_DisableRankingParticles();
	}

	private void SetPlayerTexture()
	{
		if (_playerPortrait == null)
		{
			GameObject gameObject = NGUITools.AddChild(base.gameObject, Resources.Load("FriendPortrait") as GameObject);
			_playerPortrait = gameObject.GetComponent<FriendPortrait>();
			gameObject.transform.localPosition = new Vector3(99999f, 99999f, 0f);
			UIWidget[] widgets = gameObject.GetComponentsInChildren<UIWidget>(true);
			for (int i = 0; i < widgets.Length; i++)
			{
				if (widgets[i] != null) widgets[i].alpha = 0.0001f;
			}
		}
		if (_playerPortrait != null && _playerPortrait.LoadingObj != null)
		{
			_playerPortrait.LoadingObj.SetActive(false);
		}
		RankingCellData userRankingData = GameData.Instance.GetRankingData().GetUserRankingData(RankingType.CAMPAIGN);
		_playerPortrait.enabled = true;
		if (userRankingData != null && !string.IsNullOrEmpty(userRankingData.provider))
		{
			_playerPortrait.SetFriend(userRankingData.provider, userRankingData.externalID.ToString());
			return;
		}
		TextureDownloader textureDownloader = _playerPortrait.gameObject.GetComponent<TextureDownloader>();
		if (textureDownloader == null)
		{
			textureDownloader = _playerPortrait.gameObject.AddComponent<TextureDownloader>();
		}
		_playerPortrait.enabled = false;
		textureDownloader.LoadingSprite = null;
		textureDownloader.TextureObject = _playerPortrait.PortraitTexture;
		textureDownloader.SetTexture("dragon_no_thumbnail");
	}

	public string GetCategoryTexture(MPCategory categ)
	{
		switch (categ)
		{
		case MPCategory.BRONZE:
			return "ic-bronze";
		case MPCategory.SILVER:
			return "ic-silver";
		case MPCategory.GOLD:
			return "ic-gold";
		default:
			return null;
		}
	}

	public void OpenInfoPopup()
	{
		SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.RankingCampaign);
	}

	private void UpdateScroll(Transform item, int dataIndex)
	{
		if (item == null || item.gameObject == null) return;
		if (rcdList == null || dataIndex < 0 || dataIndex >= rcdList.Count)
		{
			UIWidget widget = item.gameObject.GetComponent<UIWidget>();
			if (widget != null) widget.alpha = 0.001f;
			return;
		}
		RankingCellData rankingCellData = rcdList[dataIndex];
		UIWidget w = item.gameObject.GetComponent<UIWidget>();
		if (w != null) w.alpha = 1f;
		RankingCellController component = item.GetComponent<RankingCellController>();
		if (component != null)
		{
			component.Init(dataIndex, rankingCellData, this, GetRankingType(pressedCategory, state));
		}
		if (rankingCellData.id == HttpConnectionManager.Instance.UserId)
		{
			shownCell = item.gameObject;
		}
		RankingCellData userRankingData = GameData.Instance.GetRankingData().GetUserRankingData(GetRankingType(pressedCategory, state));
		if (!inited || shownCell != null)
		{
			return;
		}
		if (userRankingData == null)
		{
			_topPlayerCurrentContent.SetActive(false);
			_botPlayerCurrentContent.SetActive(false);
			return;
		}
		int position = userRankingData.position;
		if (dataIndex < position - 10)
		{
			_topPlayerCurrentContent.SetActive(false);
			_botPlayerCurrentContent.SetActive(true);
		}
		else if (dataIndex > position + 10 && position > 6)
		{
			_topPlayerCurrentContent.SetActive(true);
			_botPlayerCurrentContent.SetActive(false);
		}
	}

	public void ShownCellHidden(GameObject obj)
	{
		shownCell = obj;
	}

	private bool IsInCategory(RankingType type)
	{
		return GameData.Instance.GetRankingData().GetUserRankingData(type) != null;
	}

	public void UpdateIfNeeded()
	{
		if (!(this == null) && !(base.gameObject == null))
		{
			LoadingSprite.SetActive(false);
			if (base.gameObject.activeSelf)
			{
				SelectedTab(state);
			}
		}
	}

	private void ForceReload()
	{
		UIController.Instance.HideSpin();
		SelectedTab(state);
	}

	public static RankingType GetRankingType(RankingMode categ, FSRankings state)
	{
		switch (state)
		{
		case FSRankings.CAMPAIGN:
			if (categ == RankingMode.FRIENDS)
			{
				return RankingType.CAMPAIGN_FRIENDS;
			}
			return RankingType.CAMPAIGN;
		case FSRankings.MULTIPLAYER:
			if (categ == RankingMode.FRIENDS)
			{
				return RankingType.MP_GLOBAL_FRIENDS;
			}
			return RankingType.MP_GLOBAL;
		default:
			if (categ == RankingMode.FRIENDS)
			{
				return RankingType.FAST_TRACK_FRIENDS;
			}
			return RankingType.FAST_TRACK;
		}
	}

	private void SetTab(FSRankings astate)
	{
		tabCampaignButton.SetActive(astate == FSRankings.CAMPAIGN);
		tabFastTrackButton.SetActive(astate == FSRankings.FAST_TRACK);
		tabMultiplayerButton.SetActive(astate == FSRankings.MULTIPLAYER);
		tabNoCampaignButton.SetActive(astate != FSRankings.CAMPAIGN);
		tabNoFastTrackButton.SetActive(astate != FSRankings.FAST_TRACK);
		tabNoMultiplayerButton.SetActive(astate != FSRankings.MULTIPLAYER);
	}

	private void SelectedTab(FSRankings astate)
	{
		if (this == null)
		{
			return;
		}
		SetTab(astate);
		shownCell = null;
		state = astate;
		rankInsideScroll = false;
		if (ShowLogOnSocial())
		{
			return;
		}
		contentCampaign.SetActive(state == FSRankings.CAMPAIGN);
		contentFastTrack.SetActive(state == FSRankings.FAST_TRACK);
		contentMultiplayer.SetActive(state == FSRankings.MULTIPLAYER);
		contentWithoutFriends.SetActive(false);
		topPlayerCampaign.SetActive(false);
		botPlayerCampaign.SetActive(false);
		topPlayerFastTrack.SetActive(false);
		botPlayerFastTrack.SetActive(false);
		topPlayerMultiplayer.SetActive(false);
		botPlayerMultiplayer.SetActive(false);
		RankingType curRankType = GetRankingType(pressedCategory, state);
		List<RankingCellData> rankList = (GameData.Instance != null && GameData.Instance.GetRankingData() != null) ? GameData.Instance.GetRankingData().GetRanking(curRankType) : null;
		if (rankList != null && rankList.Count > 0)
		{
			if (LoadingSprite != null) LoadingSprite.SetActive(false);
			if (state == FSRankings.CAMPAIGN)
			{
				SetTScrollView(spscvCampaign, topPlayerCampaign, botPlayerCampaign);
			}
			else if (state == FSRankings.FAST_TRACK)
			{
				SetTScrollView(spscvFastTrack, topPlayerFastTrack, botPlayerFastTrack);
			}
			else if (state == FSRankings.MULTIPLAYER)
			{
				SetTScrollView(spscvMultiplayer, topPlayerMultiplayer, botPlayerMultiplayer);
			}
		}
		else
		{
			if (LoadingSprite != null) LoadingSprite.SetActive(true);
			if (HttpConnectionManager.Instance != null)
			{
				HttpConnectionManager.Instance.SendGetSocialRanking(UpdateIfNeeded);
			}
		}
	}

	private static bool IsFake(RankingCellData rcd)
	{
		return rcd.fake;
	}

	private void SetTScrollView(SPScrollView spscv, GameObject topUObj, GameObject botUObj)
	{
		_spscvCurrent = spscv;
		_topPlayerCurrentContent = topUObj;
		_botPlayerCurrentContent = botUObj;
		spscv.itemPrefab = prefabRankingCell;
		spscv.ClearTable();
		_topPlayerCurrentContent.SetActive(false);
		_botPlayerCurrentContent.SetActive(false);
		if (prefabRankingCell == null)
		{
			return;
		}
		RankingType rankingType = GetRankingType(pressedCategory, state);
		RankingCellData userRankingData = GameData.Instance.GetRankingData().GetUserRankingData(rankingType);
		if (userRankingData != null)
		{
			if (_topPlayerCurrentContent != null)
			{
				RankingCellController topCtrl = _topPlayerCurrentContent.GetComponent<RankingCellController>();
				if (topCtrl != null) topCtrl.Init(userRankingData.position, userRankingData, this, rankingType, true);
			}
			if (_botPlayerCurrentContent != null)
			{
				RankingCellController botCtrl = _botPlayerCurrentContent.GetComponent<RankingCellController>();
				if (botCtrl != null) botCtrl.Init(userRankingData.position, userRankingData, this, rankingType, true);
			}
			if (GameData.Instance.GetRankingData().GetUserRanking(rankingType) <= 100)
			{
				rankInsideScroll = true;
			}
		}
		ArrayList arrayList = new ArrayList();
		rcdList = new List<RankingCellData>(GameData.Instance.GetRankingData().GetRanking(GetRankingType(pressedCategory, state)));
		if (state == FSRankings.FAST_TRACK && pressedCategory == RankingMode.FRIENDS)
		{
			rcdList.RemoveAll(IsFake);
			for (int i = 0; i < rcdList.Count; i++)
			{
				rcdList[i].position = i + 1;
			}
		}
		for (int j = 0; j < rcdList.Count; j++)
		{
			arrayList.Add(0);
		}
		RankingCellData userRankingData2 = GameData.Instance.GetRankingData().GetUserRankingData(rankingType);
		if (userRankingData2 != null && userRankingData2.position > 100)
		{
			arrayList.Add(0);
		}
		spscv.InitTableView(arrayList);
		if (spscv.transform.parent != null)
		{
			UIScrollView usv = spscv.transform.parent.GetComponent<UIScrollView>();
			if (usv != null) usv.ResetPosition();
		}
		if (GameData.Instance != null && GameData.Instance.GetRankingData() != null && GameData.Instance.GetRankingData().GetUserRankingData(GetRankingType(pressedCategory, state)) != null)
		{
			bool active = GameData.Instance.GetRankingData().GetUserRanking(GetRankingType(pressedCategory, state)) > 6;
			_botPlayerCurrentContent.SetActive(active);
			_topPlayerCurrentContent.SetActive(false);
			Texture pTex = (_playerPortrait != null && _playerPortrait.PortraitTexture != null) ? _playerPortrait.PortraitTexture.mainTexture : null;
			RankingCellController topCtrl = _topPlayerCurrentContent.GetComponent<RankingCellController>();
			if (topCtrl != null) topCtrl.SetThumbnail(pTex);
			RankingCellController botCtrl = _botPlayerCurrentContent.GetComponent<RankingCellController>();
			if (botCtrl != null) botCtrl.SetThumbnail(pTex);
		}
	}

	public void OnFriendsClicked()
	{
		if (pressedCategory != RankingMode.FRIENDS)
		{
			pressedCategory = RankingMode.FRIENDS;
			SetCategoryButtons();
			SelectedTab(state);
		}
	}

	private void SetCategoryButtons()
	{
		globalButtonSelected.SetActive(pressedCategory == RankingMode.GLOBAL);
		globalButtonUnselected.SetActive(pressedCategory != RankingMode.GLOBAL);
		friendButtonSelected.SetActive(pressedCategory == RankingMode.FRIENDS);
		friendButtonUnselected.SetActive(pressedCategory != RankingMode.FRIENDS);
	}

	public void OnGlobalClicked()
	{
		if (pressedCategory != RankingMode.GLOBAL)
		{
			pressedCategory = RankingMode.GLOBAL;
			SetCategoryButtons();
			SelectedTab(state);
		}
	}

	private bool ShowLogOnSocial()
	{
		if (ServiceLocator.Instance.HttpManager.IsSocialLogged() || pressedCategory == RankingMode.GLOBAL)
		{
			return false;
		}
		contentCampaign.SetActive(false);
		contentMultiplayer.SetActive(false);
		contentFastTrack.SetActive(false);
		contentWithoutFriends.SetActive(true);
		GPLogin.SetActive(true);
		GCLogin.SetActive(true);
		GCLogin.SetActive(false);
		return true;
	}

	public void OnPressFacebook()
	{
		EventTrackerHelper.LinkExternalPlatform("ranking_screen", "facebook");
		ServiceLocator.Instance.HttpManager.FacebookLogin(delegate
		{
			if (ServiceLocator.Instance.HttpManager.IsSocialLogged())
			{
				HttpConnectionManager.Instance.SendGetSocialRanking(ForceReload);
			}
			else
			{
				UIController.Instance.HideSpin();
			}
		});
	}

	public void OnPressGooglePlay()
	{
		EventTrackerHelper.LinkExternalPlatform("ranking_screen", "google_play");
		if (ServiceLocator.Instance.HttpManager.LoginGooglePlay())
		{
			if (ServiceLocator.Instance.HttpManager.IsSocialLogged())
			{
				HttpConnectionManager.Instance.SendGetSocialRanking(ForceReload);
			}
			else
			{
				UIController.Instance.HideSpin();
			}
		}
	}

	public void OnCampaignClicked()
	{
		if (state != FSRankings.CAMPAIGN)
		{
			SelectedTab(FSRankings.CAMPAIGN);
		}
	}

	public void OnFastTrackClicked()
	{
		if (state != FSRankings.FAST_TRACK)
		{
			SelectedTab(FSRankings.FAST_TRACK);
		}
	}

	public void OnMultiplayerClicked()
	{
		if (state != FSRankings.MULTIPLAYER)
		{
			SelectedTab(FSRankings.MULTIPLAYER);
		}
	}

	private void UpdateRankingTournament(Transform parentTransform)
	{
		foreach (Transform item in parentTransform)
		{
			RankingCellController component = item.GetComponent<RankingCellController>();
			if (component != null)
			{
				component.VerifyVisibility();
			}
		}
	}

	private void FixedUpdate()
	{
		if (state == FSRankings.MULTIPLAYER)
		{
			_updateTime += Time.deltaTime;
			if (_updateTime >= 1f)
			{
				float num = GameData.Instance.UpdateCurrentTournamentTimeRemainingSinceLogin();
				globalTournamentLabel.SetKey("tid_tournament_hud_leaderboard_global_resets_in_label", false, (!(num > 0f)) ? "-" : PrototypeHelper.FormatTournamentTime(num));
				_updateTime = 0f;
			}
		}
		if (!rankInsideScroll)
		{
			return;
		}
		Transform containerTf = (_spscvCurrent != null && _spscvCurrent.scrollView != null) ? _spscvCurrent.scrollView.transform : ((_spscvCurrent != null) ? _spscvCurrent.transform.parent : null);
		if (containerTf != null)
		{
			UpdateRankingTournament(containerTf);
		}
		if (shownCell != null && _topPlayerCurrentContent != null && _botPlayerCurrentContent != null)
		{
			float y = shownCell.transform.position.y;
			float topY = _topPlayerCurrentContent.transform.position.y;
			float botY = _botPlayerCurrentContent.transform.position.y;
			if (topY < botY) { float tmp = topY; topY = botY; botY = tmp; }

			if (y <= topY && y >= botY)
			{
				_topPlayerCurrentContent.SetActive(false);
				_botPlayerCurrentContent.SetActive(false);
			}
			else if (y > topY)
			{
				_topPlayerCurrentContent.SetActive(true);
				_botPlayerCurrentContent.SetActive(false);
			}
			else if (y < botY)
			{
				_topPlayerCurrentContent.SetActive(false);
				_botPlayerCurrentContent.SetActive(true);
			}
			if (_playerPortrait != null && _playerPortrait.PortraitTexture != null && _playerPortrait.PortraitTexture.mainTexture != null)
			{
				_topPlayerCurrentContent.GetComponent<RankingCellController>().SetThumbnail(_playerPortrait.PortraitTexture.mainTexture);
				_botPlayerCurrentContent.GetComponent<RankingCellController>().SetThumbnail(_playerPortrait.PortraitTexture.mainTexture);
			}
		}
		else if (!inited)
		{
			inited = true;
		}
	}

	public override void OnBack()
	{
		OnClose();
	}

	public override void OnClose()
	{
		NodemapScenesController.Instance.OnBack();
	}

	private void DL_DisableRankingParticles()
	{
		DL_RankingFx.Fix(this);
	}
}