using System;
using System.Collections.Generic;
using SocialPoint.Attributes;
using SocialPoint.Utils;

namespace SocialPoint.Login
{
	public class LoginGenericData
	{
		private const string AttrKeyTimestamp = "ts";

		private const string AttrKeyAssetsUrl = "assets_url";

		private const string AttrKeyStoreUrl = "store";

		private const string AttrKeyUpgradeSuggested = "suggested_upgrade";

		private const string AttrKeyUpgradeForced = "forced_upgrade";

		private const string AttrKeyWelcomeBackBase = "welcome_back";

		private const string AttrKeyWelcomeBackLastConnection = "last_date_connected";

		private const string AttrKeyWelcomeBackRewards = "last_date_connected";

		private const string AttrKeyWelcomeBackRewardsList = "rewards";

		public const string AttrKeyUserImportance = "user_importance";

		public const string AttrKeyRewardProgress = "rewards_progress";

		public const string AttrKeyClaimed = "claimed";

		public TimeSpan DeltaTime;

		public string AssetsUrl;

		public string StoreUrl;

		public string Maintenance;

		public LoginUpgradeData Upgrade;

		public string UserImportance;

		public string LastConnection;

		public List<ResourceData> WelcomeBackRewards;

		public readonly int ClaimedFriends;

		public DateTime CurrentTime
		{
			get
			{
				return DateTime.Now + DeltaTime;
			}
		}

		public long CurrentTimestamp
		{
			get
			{
				return TimeUtils.GetTimestamp(CurrentTime);
			}
		}

		[Obsolete("Use Upgrade.Type")]
		public bool ForcedUpgradeRequired
		{
			get
			{
				return Upgrade.Type == UpgradeType.Forced;
			}
		}

		public LoginGenericData(Attr data)
		{
			AttrDic asDic = data.AsDic;
			DateTime dateTime = TimeUtils.GetDateTime(asDic.Get("ts").AsValue.ToLong());
			DeltaTime = dateTime - DateTime.UtcNow;
			AssetsUrl = asDic.Get("assets_url").AsValue.ToString();
			StoreUrl = asDic.GetValue("store").ToString();
			if (asDic.ContainsKey("forced_upgrade"))
			{
				Upgrade = new LoginUpgradeData(UpgradeType.Forced, asDic.Get("forced_upgrade"));
			}
			else if (asDic.ContainsKey("suggested_upgrade"))
			{
				Upgrade = new LoginUpgradeData(UpgradeType.Suggested, asDic.Get("suggested_upgrade"));
			}
			else
			{
				Upgrade = new LoginUpgradeData(UpgradeType.None);
			}
			if (asDic.ContainsKey("user_importance"))
			{
				UserImportance = asDic.GetValue("user_importance").ToString();
			}
			if (asDic.ContainsKey("rewards_progress"))
			{
				AttrDic asDic2 = asDic.Get("rewards_progress").AsDic;
				if (asDic2.ContainsKey("claimed"))
				{
					ClaimedFriends = asDic2.Get("claimed").AsValue.ToInt();
				}
			}
			WelcomeBackRewards = new List<ResourceData>();
			if (!asDic.ContainsKey("welcome_back"))
			{
				return;
			}
			AttrDic asDic3 = asDic.Get("welcome_back").AsDic;
			if (asDic3.ContainsKey("last_date_connected"))
			{
				LastConnection = asDic3.GetValue("last_date_connected").ToString();
			}
			if (asDic3.ContainsKey("rewards"))
			{
				AttrList asList = asDic3.Get("rewards").AsList;
				for (int i = 0; i < asList.Count; i++)
				{
					ResourceData item = new ResourceData(asList[i].AsDic);
					WelcomeBackRewards.Add(item);
				}
			}
		}
	}
}
