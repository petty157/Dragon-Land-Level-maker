namespace SocialPoint.Login
{
	public enum ErrorType
	{
		LoginMaxRetries = 0,
		ForceUpgrade = 1,
		Login = 2,
		UserParse = 3,
		LinkLogin = 4,
		Link = 5,
		LinkParse = 6,
		Friends = 7,
		InvalidSession = 8,
		InvalidLinkData = 9,
		InvalidPrivilegeToken = 10,
		AlreadyLinked = 11,
		LinkConfirm = 12,
		LinkConfirmParse = 13,
		Connection = 14,
		AppRequest = 15,
		ReceiveAppRequests = 16,
		UsersParse = 17,
		Users = 18,
		MaintenanceMode = 19,
		InvalidProviderToken = 20,
		InvalidSecurityToken = 21
	}
}
