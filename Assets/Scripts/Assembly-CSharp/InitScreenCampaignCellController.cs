using UnityEngine;

public class InitScreenCampaignCellController : MonoBehaviour
{
	private const string TOP_CARD_NAME = "card_campaign_small";

	private const string BOTTOM_CARD_NAME = "card_continue_node";

	private const string TOP_TITLE_CONTINUE = "tid_initScreen_title_EPISODE";

	private const string BOTTOM_TITLE_CONTINUE = "tid_initScreen_campaign_bottom_title_continue";

	private const string BOTTOM_TITLE_LEVEL_FORMAT = "tid_initScreen_campaign_bottom_desc";

	private const string DEFAULT_CARD = "card_coming_soon";

	[SerializeField]
	private UITexture _cardBottom;

	[SerializeField]
	private UILabel _topTitle;

	[SerializeField]
	private UILabel _topDesc;

	[SerializeField]
	private UILabel _bottomTitle;

	[SerializeField]
	private UILabel _bottomDesc;

	[SerializeField]
	private UIButton _buttonContinue;

	[SerializeField]
	private CardAssetReferenceComponent _topCard;

	[SerializeField]
	private CardAssetReferenceComponent _bottomCard;

	private GAMEMODE typeGame;

	private bool _initialized;

	private int _overrideLevelId = -1;

	public int GameModeDataId { get; private set; }

	public void Init(int gameModeDataId)
	{
		typeGame = GAMEMODE.EPISODE;
		GameModeDataId = gameModeDataId;
		SetupLocalizations();
		LoadTextures();
		_initialized = true;
	}

	private void OnEnable()
	{
		if (_initialized)
		{
			Init(GameModeDataId);
		}
	}

	private void SetupLocalizations()
	{
		SetupTitlesLocalizations();
		SetupContinuePlayingLocalization();
	}

	private void SetupTitlesLocalizations()
	{
		if (!_initialized)
		{
			_topTitle.gameObject.SetActive(true);
			_topTitle.SetKey("tid_initScreen_title_EPISODE", true);
		}
	}

	private void SetupContinuePlayingLocalization()
	{
		_bottomTitle.SetKey("tid_initScreen_campaign_bottom_title_continue", true);
		_overrideLevelId = UserState.Instance.MaxLevelReached;
		string maxPlayableCampaignIdForMode = UserState.Instance.GetMaxPlayableCampaignIdForMode(GAMEMODE.EPISODE);
		int num = GameData.Instance.GetLevelNodeIDByCampaignIDAndLevelID(GAMEMODE.EPISODE, maxPlayableCampaignIdForMode, _overrideLevelId);
		if (num == -1)
		{
			LevelData firstLevelInCampaign = GameData.Instance.GetFirstLevelInCampaign(GAMEMODE.EPISODE, maxPlayableCampaignIdForMode);
			if (firstLevelInCampaign != null)
			{
				_overrideLevelId = firstLevelInCampaign.Id;
				num = GameData.Instance.GetLevelNodeIDByCampaignIDAndLevelID(GAMEMODE.EPISODE, maxPlayableCampaignIdForMode, _overrideLevelId);
			}
		}
		if (num == -1)
		{
			num = 1;
			_overrideLevelId = -1;
		}
		int num2 = maxPlayableCampaignIdForMode.IndexOf("_") + 1;
		string text = maxPlayableCampaignIdForMode.Substring(num2, maxPlayableCampaignIdForMode.Length - num2);
		_bottomDesc.SetKey("tid_initScreen_campaign_bottom_desc", true, text, num.ToString());
	}

	private void LoadTextures()
	{
		_topCard.SetupCardTexture("card_campaign_small", "card_coming_soon");
		LoadBottomTexture();
	}

	public void ActionCampaign()
	{
		TutorialManager.Instance.ThrowEvent();
		NodemapScenesController.Instance.OpenMode(typeGame);
	}

	public void ActionContinue()
	{
		TutorialManager.Instance.ThrowEvent();
		NodeMapHelper.ContinuingCampaign = true;
		NodeMapHelper.OverrideCurrentLevel = _overrideLevelId;
		SharedDataDragon.Instance.GoToCampaignData = true;
		GameData.Instance.GameMode = GAMEMODE.EPISODE;
		string maxPlayableCampaignIdForMode = UserState.Instance.GetMaxPlayableCampaignIdForMode(GAMEMODE.EPISODE);
		GameData.Instance.CurrentEpisodeId = maxPlayableCampaignIdForMode;
		NodemapScenesController.Instance.OpenCampaign(GAMEMODE.EPISODE, maxPlayableCampaignIdForMode);
	}

	private void LoadBottomTexture()
	{
		if (_cardBottom.mainTexture == null)
		{
			_bottomCard.SetupCardTexture("card_continue_node", "card_coming_soon");
		}
	}
}
