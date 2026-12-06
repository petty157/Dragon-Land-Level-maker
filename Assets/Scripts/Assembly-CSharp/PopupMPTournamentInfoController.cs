using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PopupMPTournamentInfoController : ViewController
{
	public GameObject prefabRankingCell;

	public GameObject prefabRewardCell;

	public GameObject prefabGlobalRankingCell;

	public GameObject tabTournamentButton;

	public GameObject tabLastTournamentButton;

	public GameObject tabGlobalButton;

	public GameObject tabNoTournamentButton;

	public GameObject tabNoLastTournamentButton;

	public GameObject tabNoGlobalButton;

	public GameObject contentTournament;

	public GameObject contentLast;

	public GameObject contentGlobal;

	public GameObject bronzeTournamentPico;

	public GameObject silverTournamentPico;

	public GameObject goldTournamentPico;

	public GameObject bronzeLastPico;

	public GameObject silverLastPico;

	public GameObject goldLastPico;

	public GameObject bronzeButton;

	public GameObject silverButton;

	public GameObject goldButton;

	public GameObject touramentInfoObj;

	public GameObject rewardInfoObj;

	public GameObject rankingObj;

	public SPScrollView spscvTournament;

	public UILabel promoLabel;

	public UILabel demoLabel;

	public UILabel rewardsButtonLabel;

	public GameObject topPlayerTournament;

	public GameObject botPlayerTournament;

	public GameObject topPlayerTournamentRewards;

	public GameObject botPlayerTournamentRewards;

	public GameObject topLastPlayerTournament;

	public GameObject botLastPlayerTournament;

	public GameObject topGlobalPlayerTournament;

	public GameObject botGlobalPlayerTournament;

	public GameObject shownCell;

	private bool rewardPressed;

	private bool inited;

	private GameObject topPlayerRanking;

	private GameObject botPlayerRanking;

	public UILabel labelRemainingTime;

	public SPScrollView spscvRewards;

	public MultiplayerGoalUIController goal1;

	public MultiplayerGoalUIController goal2;

	public MultiplayerGoalUIController goal3;

	public GameObject rewardLeftObj;

	public GameObject rewardRightObj;

	public GameObject bronzeLastButton;

	public GameObject silverLastButton;

	public GameObject goldLastButton;

	public GameObject lastRankingObj;

	public SPScrollView spscvLast;

	public UILabel lastTournamentLabel;

	public SPScrollView spscvGlobal;

	public UILabel globalTournamentLabel;

	private MPCategory pressedCategory = MPCategory.COUNT;

	private MPTournamentStates state = MPTournamentStates.COUNT;

	private float _updateTime;

	private bool _updateTournamentRequired = true;

	private bool rankInsideScroll;

	public static PopupMPTournamentInfoController Create()
	{
		GameObject original = Resources.Load("Popups/PopUpMPTournamentInfo") as GameObject;
		GameObject gameObject = UnityEngine.Object.Instantiate(original);
		PopupMPTournamentInfoController component = gameObject.GetComponent<PopupMPTournamentInfoController>();
		component.Init();
		return component;
	}

	private void ShowCategoryPromotionDemotion(MPCategory cat)
	{
		MPTournamentCategory currentTournamentCategory = GameData.Instance.GetCurrentTournamentCategory(cat);
		if (currentTournamentCategory != null)
		{
			float promoAmount = currentTournamentCategory.PromoAmount;
			float demoAmount = currentTournamentCategory.DemoAmount;
			if (promoAmount > 1f || demoAmount > 1f)
			{
				promoLabel.SetKey("tid_tournament_hud_promo_label_fix", false, promoAmount.ToString());
				demoLabel.SetKey("tid_tournament_hud_demo_label_fix", false, demoAmount.ToString());
			}
			else
			{
				promoLabel.SetKey("tid_tournament_hud_promo_label_perc", false, (promoAmount * 100f).ToString());
				demoLabel.SetKey("tid_tournament_hud_demo_label_perc", false, (demoAmount * 100f).ToString());
			}
		}
	}

	public void Initialize(bool showReward = false)
	{
		HttpConnectionManager.Instance.SendGetAllTournaments(UpdateIfNeeded);
		state = MPTournamentStates.TOURNAMENT;
		if (GameData.Instance.GetCurrentTournament() == null)
		{
			tabTournamentButton.transform.parent.GetComponent<UIButton>().isEnabled = false;
			tabGlobalButton.transform.parent.GetComponent<UIButton>().isEnabled = false;
			tabLastTournamentButton.transform.parent.GetComponent<UIButton>().isEnabled = true;
			state = MPTournamentStates.LAST;
		}
		ShowCategoryPromotionDemotion(UserState.Instance.CurrentTournamentCategoryType);
		spscvTournament.popDel = UpdateTournamentCell;
		spscvTournament.itemPrefab = prefabRankingCell;
		spscvLast.popDel = UpdateLastTournamentCell;
		spscvLast.itemPrefab = prefabRankingCell;
		spscvGlobal.popDel = UpdateGlobalCell;
		spscvGlobal.itemPrefab = prefabGlobalRankingCell;
		spscvRewards.popDel = UpdateRewardCell;
		spscvRewards.itemPrefab = prefabRewardCell;
		int num = 0;
		foreach (KeyValuePair<string, MPTournamentGoalData> goalsDatum in GameData.Instance.GetTournamentsGoals().GetGoalsData())
		{
			if (goalsDatum.Value.IsActive)
			{
				switch (num)
				{
				case 0:
					goal1.Init(goalsDatum.Value);
					break;
				case 1:
					goal2.Init(goalsDatum.Value);
					break;
				default:
					goal3.Init(goalsDatum.Value);
					break;
				}
				num++;
			}
		}
		SelectedTab(state);
		if (showReward)
		{
			OnClickReward();
		}
		else
		{
			UpdateRewardButton(false, true);
		}
	}

	public void UpdateRewardCell(Transform item, int dataIndex)
	{
		MPTournamentCategory currentTournamentCategory = GameData.Instance.GetCurrentTournamentCategory(pressedCategory);
		if (currentTournamentCategory == null || dataIndex >= currentTournamentCategory.listPosRewards.Count)
		{
			return;
		}
		TournamentRewardCellController component = item.GetComponent<TournamentRewardCellController>();
		int num = -1;
		int num2 = -1;
		RankingCellData userRankingData = GameData.Instance.GetRankingData().GetUserRankingData(GetRankingType(pressedCategory, state));
		if (pressedCategory == UserState.Instance.CurrentTournamentCategoryType && userRankingData != null)
		{
			num = userRankingData.position;
			num2 = currentTournamentCategory.GetIndexReward(num);
		}
		component.Init(dataIndex, num, currentTournamentCategory.listPosRewards[dataIndex], this, pressedCategory);
		if (pressedCategory == UserState.Instance.CurrentTournamentCategoryType && num > 0)
		{
			if (dataIndex == num2)
			{
				shownCell = item.gameObject;
			}
			if (inited)
			{
				if (dataIndex < num - 10)
				{
					topPlayerRanking.SetActive(false);
					botPlayerRanking.SetActive(true);
				}
				else if (dataIndex > num + 10)
				{
					topPlayerRanking.SetActive(true);
					botPlayerRanking.SetActive(false);
				}
			}
		}
		else
		{
			topPlayerRanking.SetActive(false);
			botPlayerRanking.SetActive(false);
		}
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

	public void UpdateGlobalCell(Transform item, int dataIndex)
	{
		List<RankingCellData> ranking = GameData.Instance.GetRankingData().GetRanking(GetRankingType(pressedCategory, state));
		TournamentGlobalCellController component = item.GetComponent<TournamentGlobalCellController>();
		RankingCellData rankingCellData = ranking[dataIndex];
		component.Init(dataIndex, rankingCellData, this, GetCategoryTexture(rankingCellData.category));
		if (rankingCellData.id == HttpConnectionManager.Instance.UserId)
		{
			shownCell = item.gameObject;
		}
		if (inited)
		{
			int position = GameData.Instance.GetRankingData().GetUserRankingData(RankingType.MP_GLOBAL).position;
			if (dataIndex < position - 10)
			{
				topPlayerRanking.SetActive(false);
				botPlayerRanking.SetActive(true);
			}
			else if (dataIndex > position + 10)
			{
				topPlayerRanking.SetActive(true);
				botPlayerRanking.SetActive(false);
			}
		}
	}

	public void UpdateTournamentCell(Transform item, int dataIndex)
	{
		RankingCellData rankingCellData = GameData.Instance.GetRankingData().GetRanking(GetRankingType(pressedCategory, state))[dataIndex];
		TournamentCellController component = item.GetComponent<TournamentCellController>();
		component.Init(dataIndex, rankingCellData, this, false);
		if (rankingCellData.id == HttpConnectionManager.Instance.UserId)
		{
			shownCell = item.gameObject;
		}
		if (inited)
		{
			int position = GameData.Instance.GetRankingData().GetUserRankingData(GetRankingType(pressedCategory, state)).position;
			if (dataIndex < position - 10)
			{
				topPlayerRanking.SetActive(false);
				botPlayerRanking.SetActive(true);
			}
			else if (dataIndex > position + 10)
			{
				topPlayerRanking.SetActive(true);
				botPlayerRanking.SetActive(false);
			}
		}
	}

	public void UpdateLastTournamentCell(Transform item, int dataIndex)
	{
		TournamentCellController component = item.GetComponent<TournamentCellController>();
		RankingCellData rankingCellData = GameData.Instance.GetRankingData().GetRanking(GetRankingType(pressedCategory, state))[dataIndex];
		component.Init(dataIndex, rankingCellData, this, true);
		if (rankingCellData.id == HttpConnectionManager.Instance.UserId)
		{
			shownCell = item.gameObject;
		}
		if (inited && GameData.Instance.GetRankingData().GetUserRankingData(GetRankingType(pressedCategory, state)) != null)
		{
			int position = GameData.Instance.GetRankingData().GetUserRankingData(GetRankingType(pressedCategory, state)).position;
			if (dataIndex < position - 10)
			{
				topPlayerRanking.SetActive(false);
				botPlayerRanking.SetActive(true);
			}
			else if (dataIndex > position + 10)
			{
				topPlayerRanking.SetActive(true);
				botPlayerRanking.SetActive(false);
			}
		}
	}

	public void ShownCellHidden(GameObject obj)
	{
		shownCell = obj;
	}

	private bool IsInCategory(RankingType type)
	{
		if (state == MPTournamentStates.TOURNAMENT)
		{
			if (pressedCategory == MPCategory.BRONZE && type == RankingType.MP_BRONZE)
			{
				return true;
			}
			if (pressedCategory == MPCategory.SILVER && type == RankingType.MP_SILVER)
			{
				return true;
			}
			if (pressedCategory == MPCategory.GOLD && type == RankingType.MP_GOLD)
			{
				return true;
			}
		}
		else if (state == MPTournamentStates.LAST)
		{
			if (pressedCategory == MPCategory.BRONZE && type == RankingType.MP_PREVIOUS_BRONZE)
			{
				return true;
			}
			if (pressedCategory == MPCategory.SILVER && type == RankingType.MP_PREVIOUS_SILVER)
			{
				return true;
			}
			if (pressedCategory == MPCategory.GOLD && type == RankingType.MP_PREVIOUS_GOLD)
			{
				return true;
			}
		}
		else if (state == MPTournamentStates.GLOBAL && type == RankingType.MP_GLOBAL)
		{
			return true;
		}
		return false;
	}

	public void UpdateIfNeeded()
	{
		SelectedTab(state);
	}

	private void ForceReload()
	{
		SelectedTab(state);
	}

	public static MPTournamentStates GetState(RankingType type)
	{
		switch (type)
		{
		case RankingType.MP_BRONZE:
		case RankingType.MP_SILVER:
		case RankingType.MP_GOLD:
			return MPTournamentStates.TOURNAMENT;
		case RankingType.MP_GLOBAL:
			return MPTournamentStates.GLOBAL;
		default:
			return MPTournamentStates.LAST;
		}
	}

	public static RankingType GetRankingType(MPCategory categ, MPTournamentStates state)
	{
		switch (state)
		{
		case MPTournamentStates.TOURNAMENT:
			switch (categ)
			{
			case MPCategory.BRONZE:
				return RankingType.MP_BRONZE;
			case MPCategory.SILVER:
				return RankingType.MP_SILVER;
			default:
				return RankingType.MP_GOLD;
			}
		case MPTournamentStates.LAST:
			switch (categ)
			{
			case MPCategory.BRONZE:
				return RankingType.MP_PREVIOUS_BRONZE;
			case MPCategory.SILVER:
				return RankingType.MP_PREVIOUS_SILVER;
			default:
				return RankingType.MP_PREVIOUS_GOLD;
			}
		default:
			return RankingType.MP_GLOBAL;
		}
	}

	private void DeactivatePicos()
	{
		bronzeTournamentPico.SetActive(false);
		silverTournamentPico.SetActive(false);
		goldTournamentPico.SetActive(false);
		bronzeLastPico.SetActive(false);
		silverLastPico.SetActive(false);
		goldLastPico.SetActive(false);
	}

	private void SetButtonsToCateg(MPCategory categ)
	{
		rankInsideScroll = false;
		inited = false;
		pressedCategory = categ;
		switch (categ)
		{
		case MPCategory.BRONZE:
			DeactivatePicos();
			if (!rewardPressed)
			{
				if (state == MPTournamentStates.TOURNAMENT)
				{
					bronzeTournamentPico.SetActive(true);
				}
				else
				{
					bronzeLastPico.SetActive(true);
				}
			}
			rankingObj.GetComponent<UISprite>().spriteName = "gr-backgroundbronze";
			lastRankingObj.GetComponent<UISprite>().spriteName = "gr-backgroundbronze";
			rewardLeftObj.GetComponent<UISprite>().spriteName = "gr-backgroundbronze";
			rewardRightObj.GetComponent<UISprite>().spriteName = "gr-backgroundbronze";
			break;
		case MPCategory.SILVER:
			DeactivatePicos();
			if (!rewardPressed)
			{
				if (state == MPTournamentStates.TOURNAMENT)
				{
					silverTournamentPico.SetActive(true);
				}
				else
				{
					silverLastPico.SetActive(true);
				}
			}
			rankingObj.GetComponent<UISprite>().spriteName = "gr-backgroundsilver";
			lastRankingObj.GetComponent<UISprite>().spriteName = "gr-backgroundsilver";
			rewardLeftObj.GetComponent<UISprite>().spriteName = "gr-backgroundsilver";
			rewardRightObj.GetComponent<UISprite>().spriteName = "gr-backgroundsilver";
			break;
		case MPCategory.GOLD:
			DeactivatePicos();
			if (!rewardPressed)
			{
				if (state == MPTournamentStates.TOURNAMENT)
				{
					goldTournamentPico.SetActive(true);
				}
				else
				{
					goldLastPico.SetActive(true);
				}
			}
			rankingObj.GetComponent<UISprite>().spriteName = "gr-backgroundgold";
			lastRankingObj.GetComponent<UISprite>().spriteName = "gr-backgroundgold";
			rewardLeftObj.GetComponent<UISprite>().spriteName = "gr-backgroundgold";
			rewardRightObj.GetComponent<UISprite>().spriteName = "gr-backgroundgold";
			break;
		}
		RankingType rankingType = GetRankingType(categ, state);
		RankingCellData userRankingData = GameData.Instance.GetRankingData().GetUserRankingData(rankingType);
		if (userRankingData != null && userRankingData.position <= 100)
		{
			rankInsideScroll = true;
		}
		if (rewardPressed)
		{
			rankInsideScroll = false;
			topPlayerRanking = topPlayerTournamentRewards;
			botPlayerRanking = botPlayerTournamentRewards;
			topPlayerRanking.SetActive(false);
			botPlayerRanking.SetActive(false);
			PosReward posReward = null;
			MPTournamentCategory currentTournamentCategory = GameData.Instance.GetCurrentTournamentCategory(pressedCategory);
			if (userRankingData != null && currentTournamentCategory != null)
			{
				posReward = currentTournamentCategory.GetPosReward(userRankingData.position);
			}
			if (userRankingData != null && posReward != null)
			{
				topPlayerTournamentRewards.GetComponent<TournamentRewardCellController>().Init(-1, userRankingData.position, posReward, this, pressedCategory, true);
				botPlayerTournamentRewards.GetComponent<TournamentRewardCellController>().Init(-1, userRankingData.position, posReward, this, pressedCategory, true);
				if (categ == UserState.Instance.CurrentTournamentCategoryType && GameData.Instance.GetRankingData().GetUserRanking(rankingType) <= 100)
				{
					rankInsideScroll = true;
				}
			}
			ArrayList arrayList = new ArrayList();
			if (currentTournamentCategory != null && currentTournamentCategory.listPosRewards != null)
			{
				for (int i = 0; i < currentTournamentCategory.listPosRewards.Count; i++)
				{
					arrayList.Add(1);
				}
			}
			spscvRewards.InitTableView(arrayList);
			spscvRewards.transform.parent.GetComponent<UIScrollView>().ResetPosition();
		}
		else if (state == MPTournamentStates.TOURNAMENT)
		{
			ShowCategoryPromotionDemotion(categ);
			topPlayerRanking = topPlayerTournament;
			botPlayerRanking = botPlayerTournament;
			topPlayerRanking.SetActive(false);
			botPlayerRanking.SetActive(false);
			if (userRankingData != null)
			{
				topPlayerTournament.GetComponent<TournamentCellController>().Init(userRankingData.position, userRankingData, this, false, true);
				botPlayerTournament.GetComponent<TournamentCellController>().Init(userRankingData.position, userRankingData, this, false, true);
				if (categ == UserState.Instance.CurrentTournamentCategoryType)
				{
					if (GameData.Instance.GetRankingData().GetUserRanking(rankingType) <= 100)
					{
						rankInsideScroll = true;
					}
					else
					{
						inited = true;
					}
				}
			}
			ArrayList arrayList2 = new ArrayList();
			for (int j = 0; j < GameData.Instance.GetRankingData().GetRanking(rankingType).Count; j++)
			{
				arrayList2.Add(23);
			}
			spscvTournament.InitTableView(arrayList2);
			spscvTournament.transform.parent.GetComponent<UIScrollView>().ResetPosition();
		}
		else
		{
			if (state != MPTournamentStates.LAST)
			{
				return;
			}
			MPTournamentData previousTournament = GameData.Instance.GetPreviousTournament();
			DateTime dateTime = DateTime.UtcNow.AddSeconds(HttpConnectionManager.Instance.GetServerDeltaTimestamp());
			int dayOfWeek = (int)dateTime.AddDays(-1.0).DayOfWeek;
			int num = previousTournament.StartDateWeekDay - dayOfWeek - 7;
			int num2 = previousTournament.EndDateWeekDay - dayOfWeek - 7;
			DateTime dateTime2 = dateTime;
			DateTime dateTime3 = dateTime2.Subtract(dateTime2.TimeOfDay).AddDays(num).AddSeconds(previousTournament.StartDateTime);
			DateTime dateTime4 = dateTime2.Subtract(dateTime2.TimeOfDay).AddDays(num2).AddSeconds(previousTournament.EndDateTime);
			lastTournamentLabel.SetKey("tid_tournament_hud_leaderboard_last_dates_label", false, PrototypeHelper.FormatMonthDayCulture(dateTime3), PrototypeHelper.FormatMonthDayCulture(dateTime4));
			topPlayerRanking = topLastPlayerTournament;
			botPlayerRanking = botLastPlayerTournament;
			topPlayerRanking.SetActive(false);
			botPlayerRanking.SetActive(false);
			if (userRankingData != null)
			{
				topPlayerRanking.GetComponent<TournamentCellController>().Init(userRankingData.position, userRankingData, this, true, true);
				botPlayerRanking.GetComponent<TournamentCellController>().Init(userRankingData.position, userRankingData, this, true, true);
				if (categ == UserState.Instance.PreviousTournamentCategoryType)
				{
					if (GameData.Instance.GetRankingData().GetUserRanking(rankingType) <= 100)
					{
						rankInsideScroll = true;
					}
					else
					{
						inited = true;
					}
				}
			}
			ArrayList arrayList3 = new ArrayList();
			for (int k = 0; k < GameData.Instance.GetRankingData().GetRanking(rankingType).Count; k++)
			{
				arrayList3.Add(23);
			}
			spscvLast.InitTableView(arrayList3);
			spscvLast.transform.parent.GetComponent<UIScrollView>().ResetPosition();
		}
	}

	private void DisableTabs()
	{
		tabTournamentButton.SetActive(false);
		tabLastTournamentButton.SetActive(false);
		tabGlobalButton.SetActive(false);
		tabNoTournamentButton.SetActive(false);
		tabNoLastTournamentButton.SetActive(false);
		tabNoGlobalButton.SetActive(false);
	}

	private void SetTab(MPTournamentStates tournamentState)
	{
		DisableTabs();
		switch (tournamentState)
		{
		case MPTournamentStates.TOURNAMENT:
			tabTournamentButton.SetActive(true);
			tabNoLastTournamentButton.SetActive(true);
			tabNoGlobalButton.SetActive(true);
			break;
		case MPTournamentStates.LAST:
			tabNoTournamentButton.SetActive(true);
			tabLastTournamentButton.SetActive(true);
			tabNoGlobalButton.SetActive(true);
			break;
		case MPTournamentStates.GLOBAL:
			tabNoTournamentButton.SetActive(true);
			tabNoLastTournamentButton.SetActive(true);
			tabGlobalButton.SetActive(true);
			break;
		}
	}

	private void SelectedTab(MPTournamentStates tournamentState)
	{
		if (this == null)
		{
			return;
		}
		SetTab(tournamentState);
		shownCell = null;
		state = tournamentState;
		rankInsideScroll = false;
		inited = false;
		contentTournament.SetActive(state == MPTournamentStates.TOURNAMENT);
		contentLast.SetActive(state == MPTournamentStates.LAST);
		contentGlobal.SetActive(state == MPTournamentStates.GLOBAL);
		if (state == MPTournamentStates.TOURNAMENT)
		{
			SetButtonsToCateg(UserState.Instance.CurrentTournamentCategoryType);
		}
		else if (state == MPTournamentStates.LAST)
		{
			SetButtonsToCateg(UserState.Instance.PreviousTournamentCategoryType);
		}
		else
		{
			if (state != MPTournamentStates.GLOBAL)
			{
				return;
			}
			inited = true;
			topPlayerRanking = topGlobalPlayerTournament;
			botPlayerRanking = botGlobalPlayerTournament;
			topPlayerRanking.SetActive(false);
			botPlayerRanking.SetActive(false);
			RankingCellData userRankingData = GameData.Instance.GetRankingData().GetUserRankingData(GetRankingType(pressedCategory, state));
			if (userRankingData != null)
			{
				topPlayerRanking.GetComponent<TournamentGlobalCellController>().Init(userRankingData.position, userRankingData, this, GetCategoryTexture(userRankingData.category), true);
				botPlayerRanking.GetComponent<TournamentGlobalCellController>().Init(userRankingData.position, userRankingData, this, GetCategoryTexture(userRankingData.category), true);
				if (GameData.Instance.GetRankingData().GetUserRanking(RankingType.MP_GLOBAL) <= 100)
				{
					rankInsideScroll = true;
				}
			}
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < GameData.Instance.GetRankingData().GetRanking(GetRankingType(pressedCategory, state)).Count; i++)
			{
				arrayList.Add(23);
			}
			spscvGlobal.InitTableView(arrayList);
			spscvGlobal.transform.parent.GetComponent<UIScrollView>().ResetPosition();
		}
	}

	public void OnTournamentClicked()
	{
		if (state != MPTournamentStates.TOURNAMENT)
		{
			UpdateRewardButton(false, true);
			SelectedTab(MPTournamentStates.TOURNAMENT);
		}
	}

	public void OnLastTournamentClicked()
	{
		if (state != MPTournamentStates.LAST)
		{
			UpdateRewardButton(false, true);
			SelectedTab(MPTournamentStates.LAST);
		}
	}

	public void OnGlobalTournamentClicked()
	{
		if (state != MPTournamentStates.GLOBAL)
		{
			UpdateRewardButton(false, true);
			SelectedTab(MPTournamentStates.GLOBAL);
		}
	}

	public void OnBronzeClicked()
	{
		if (pressedCategory != MPCategory.BRONZE)
		{
			SetButtonsToCateg(MPCategory.BRONZE);
		}
	}

	public void OnSilverClicked()
	{
		if (pressedCategory != MPCategory.SILVER)
		{
			SetButtonsToCateg(MPCategory.SILVER);
		}
	}

	public void OnGoldClicked()
	{
		if (pressedCategory != MPCategory.GOLD)
		{
			SetButtonsToCateg(MPCategory.GOLD);
		}
	}

	public void UpdateRewardButton(bool updateInfo = true, bool forceDeactivate = false)
	{
		rewardPressed = !rewardPressed && !forceDeactivate;
		touramentInfoObj.SetActive(!rewardPressed);
		rewardInfoObj.SetActive(rewardPressed);
		rewardsButtonLabel.SetKey((!rewardPressed) ? "tid_tournament_hud_rewards_button" : "tid_tournament_hud_leaderboards_button");
		if (updateInfo)
		{
			SetButtonsToCateg(UserState.Instance.CurrentTournamentCategoryType);
		}
	}

	private static void UpdateRankingTournament(Transform parentTransform)
	{
		foreach (Transform item in parentTransform)
		{
			TournamentCellController component = item.GetComponent<TournamentCellController>();
			if (component != null)
			{
				component.VerifyVisibility();
			}
		}
	}

	private void UpdateGlobalTournament()
	{
		foreach (Transform item in spscvGlobal.transform.parent)
		{
			TournamentGlobalCellController component = item.GetComponent<TournamentGlobalCellController>();
			if (component != null)
			{
				component.VerifyVisibility();
			}
		}
	}

	private void UpdateRewardTournament()
	{
		foreach (Transform item in spscvRewards.transform.parent)
		{
			TournamentRewardCellController component = item.GetComponent<TournamentRewardCellController>();
			if (component != null)
			{
				component.VerifyVisibility();
			}
		}
	}

	private void Update()
	{
		if (rewardPressed || state == MPTournamentStates.GLOBAL)
		{
			_updateTime += Time.deltaTime;
			if (_updateTime >= 1f)
			{
				float num = GameData.Instance.UpdateCurrentTournamentTimeRemainingSinceLogin();
				if (num <= 0f)
				{
					if (_updateTournamentRequired)
					{
						tabTournamentButton.transform.parent.GetComponent<UIButton>().isEnabled = false;
						tabGlobalButton.transform.parent.GetComponent<UIButton>().isEnabled = false;
						tabLastTournamentButton.transform.parent.GetComponent<UIButton>().isEnabled = true;
						HttpConnectionManager.Instance.SendGetAllTournaments(ForceReload);
						SelectedTab(MPTournamentStates.LAST);
					}
					_updateTournamentRequired = false;
				}
				else if (rewardPressed)
				{
					labelRemainingTime.SetText(PrototypeHelper.FormatTournamentTime(num));
				}
				else if (state == MPTournamentStates.GLOBAL)
				{
					globalTournamentLabel.SetKey("tid_tournament_hud_leaderboard_global_resets_in_label", false, PrototypeHelper.FormatTournamentTime(num));
				}
				_updateTime = 0f;
			}
		}
		if (!rankInsideScroll)
		{
			return;
		}
		if (state == MPTournamentStates.TOURNAMENT && !rewardPressed)
		{
			if (pressedCategory != UserState.Instance.CurrentTournamentCategoryType)
			{
				topPlayerRanking.SetActive(false);
				botPlayerRanking.SetActive(false);
			}
			else
			{
				UpdateRankingTournament(spscvTournament.transform.parent);
			}
		}
		else if (state == MPTournamentStates.TOURNAMENT && rewardPressed)
		{
			if (pressedCategory != UserState.Instance.CurrentTournamentCategoryType)
			{
				topPlayerRanking.SetActive(false);
				botPlayerRanking.SetActive(false);
			}
			else
			{
				UpdateRewardTournament();
			}
		}
		else if (state == MPTournamentStates.LAST)
		{
			if (pressedCategory != UserState.Instance.PreviousTournamentCategoryType)
			{
				topPlayerRanking.SetActive(false);
				botPlayerRanking.SetActive(false);
			}
			else
			{
				UpdateRankingTournament(spscvLast.transform.parent);
			}
		}
		else if (state == MPTournamentStates.GLOBAL)
		{
			UpdateGlobalTournament();
		}
		if (shownCell != null)
		{
			if (shownCell.transform.position.y < topPlayerRanking.transform.position.y && shownCell.transform.position.y > botPlayerRanking.transform.position.y)
			{
				topPlayerRanking.SetActive(false);
				botPlayerRanking.SetActive(false);
			}
			else if (shownCell.transform.position.y > topPlayerRanking.transform.position.y)
			{
				topPlayerRanking.SetActive(true);
				botPlayerRanking.SetActive(false);
			}
			else if (shownCell.transform.position.y < topPlayerRanking.transform.position.y)
			{
				topPlayerRanking.SetActive(false);
				botPlayerRanking.SetActive(true);
			}
		}
		else if (!inited)
		{
			inited = true;
			if (GameData.Instance.GetRankingData().GetUserRankingData(GetRankingType(pressedCategory, state)) != null)
			{
				botPlayerRanking.SetActive(GameData.Instance.GetRankingData().GetUserRanking(GetRankingType(pressedCategory, state)) > 6);
			}
		}
	}

	public void OnClickReward()
	{
		UpdateRewardButton();
	}
}
