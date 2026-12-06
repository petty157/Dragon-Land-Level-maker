using System.Collections.Generic;
using SocialPoint.Base;

namespace SocialPoint.Login
{
	public delegate void LoginUsersDelegate(List<User> users, Error err);
}
