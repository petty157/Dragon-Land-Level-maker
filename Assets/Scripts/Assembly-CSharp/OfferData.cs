public class OfferData
{
	public enum TransactionType
	{
		REVIVE = 0,
		EVOLVE = 1,
		EVOLVE_CLOSE = 2,
		BOOST_STATS = 3,
		BOOST_STATS_CLOSE = 4,
		LIVES_POPUP = 5,
		ENERGY_POPUP = 6,
		ITEMS = 7,
		DRAGON = 8,
		SKIN = 9,
		EPISODE_BUY = 10,
		EPISODE_BUY_CLOSE = 11,
		LEVEL_UP = 12,
		IAP_GEMS = 13,
		IAP_GOLD = 14,
		EVOLVE_SPEED_UP = 15,
		OTHER = 16
	}

	public bool JSONActivated { get; private set; }

	public bool ShowOfferShop { get; private set; }

	public bool ShowOfferLobby { get; private set; }

	public bool ActiveRevive { get; private set; }

	public bool ActiveEvolve { get; private set; }

	public bool ActiveEvolveClose { get; private set; }

	public bool ActiveBoostStats { get; private set; }

	public bool ActiveBoostStatsClose { get; private set; }

	public bool ActiveBuyLivesPopup { get; private set; }

	public bool ActiveBuyEnergyPopup { get; private set; }

	public bool ActiveBuyItems { get; private set; }

	public bool ActiveBuyDragon { get; private set; }

	public bool ActiveBuySkin { get; private set; }

	public bool ActiveBuyEpisode { get; private set; }

	public bool ActiveBuyEpisodeClose { get; private set; }

	public bool OnlyForNonPayers { get; private set; }

	public int IDPackOffered { get; private set; }

	public int DiscountNumber { get; private set; }

	public int OfferDuration { get; private set; }

	public int OfferCooldown { get; private set; }

	public int UnlockNode { get; private set; }

	public int UnlockSession { get; private set; }

	public string OfferID { get; private set; }

	public string OfferImageName { get; private set; }

	public OfferData(bool jsonActivated, bool offerShop, bool offerLobby, bool activeRevive, bool activeEvolve, bool activeEvolveClose, bool activeBoostStats, bool activeBoostStatsClose, bool activeBuyLives, bool activeBuyEnergy, bool activeBuyItems, bool activeBuyDragon, bool activeBuySkin, bool activeBuyEpisode, bool activeBuyEpisodeClose, bool onlyPayers, int idPackOffered, int discountNumber, int offerDuration, int offerCooldown, int unlockNode, int unlockSession, string offerID, string offerImageName)
	{
		JSONActivated = jsonActivated;
		ShowOfferShop = offerShop;
		ShowOfferLobby = offerLobby;
		ActiveRevive = activeRevive;
		ActiveEvolve = activeEvolve;
		ActiveEvolveClose = activeEvolveClose;
		ActiveBoostStats = activeBoostStats;
		ActiveBoostStatsClose = activeBoostStatsClose;
		ActiveBuyLivesPopup = activeBuyLives;
		ActiveBuyItems = activeBuyItems;
		ActiveBuyDragon = activeBuyDragon;
		ActiveBuySkin = activeBuySkin;
		ActiveBuyEpisode = activeBuyEpisode;
		ActiveBuyEpisodeClose = activeBuyEpisodeClose;
		OnlyForNonPayers = onlyPayers;
		IDPackOffered = idPackOffered;
		DiscountNumber = discountNumber;
		OfferDuration = offerDuration;
		OfferCooldown = offerCooldown;
		UnlockNode = unlockNode;
		UnlockSession = unlockSession;
		OfferID = offerID;
		OfferImageName = offerImageName;
	}

	public bool CheckIfCanActivate(TransactionType type)
	{
		switch (type)
		{
		case TransactionType.BOOST_STATS:
			return ActiveBoostStats;
		case TransactionType.BOOST_STATS_CLOSE:
			return ActiveBoostStatsClose;
		case TransactionType.DRAGON:
			return ActiveBuyDragon;
		case TransactionType.EPISODE_BUY:
			return ActiveBuyEpisode;
		case TransactionType.EPISODE_BUY_CLOSE:
			return ActiveBuyEpisodeClose;
		case TransactionType.EVOLVE_SPEED_UP:
			return ActiveEvolve;
		case TransactionType.ITEMS:
			return ActiveBuyItems;
		case TransactionType.LIVES_POPUP:
			return ActiveBuyLivesPopup;
		case TransactionType.ENERGY_POPUP:
			return ActiveBuyEnergyPopup;
		case TransactionType.REVIVE:
			return ActiveRevive;
		case TransactionType.SKIN:
			return ActiveBuySkin;
		default:
			return false;
		}
	}
}
