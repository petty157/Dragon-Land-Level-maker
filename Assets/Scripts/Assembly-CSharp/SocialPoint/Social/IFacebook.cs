using System.Collections.Generic;
using System.Linq;
using SocialPoint.Base;

namespace SocialPoint.Social
{
	public abstract class IFacebook
	{
		public static readonly int ErrorLoginNeedsUI = 100;

		public static readonly int ErrorDialogCancelled = 101;

		public static readonly int ErrorDialogButtonCancelled = 4201;

		public uint UserPhotoSize = 100u;

		public abstract bool IsConnected { get; }

		public abstract bool IsConnecting { get; }

		public abstract bool HasError { get; }

		public abstract string AppId { set; }

		public abstract FacebookUser User { get; }

		public abstract List<FacebookUser> Friends { get; }

		public abstract List<string> LoginPermissions { get; }

		public event FacebookStateChangeDelegate StateChangeEvent;

		public event TrackEventDelegate TrackEvent;

		protected void NotifyStateChanged()
		{
			if (this.StateChangeEvent != null)
			{
				this.StateChangeEvent();
			}
		}

		protected void TrackLoginStartEvent(string uid)
		{
			SocialEventTracker.TrackLoginStartEvent(uid, "fb", this.TrackEvent);
		}

		protected void TrackLoginEndEvent(string uid, string result)
		{
			SocialEventTracker.TrackLoginEndEvent(uid, result, "fb", this.TrackEvent);
		}

		protected void DoPostOnWall(FacebookWallPost post, Error err, FacebookWallPostDelegate cbk)
		{
			if (!Error.IsNullOrEmpty(err))
			{
				PostOnWallFinish(post, err, cbk);
				return;
			}
			FacebookGraphQuery facebookGraphQuery = new FacebookGraphQuery(post.To + "/feed", FacebookGraphQuery.MethodType.POST);
			facebookGraphQuery.AddParam("picture", post.Picture.AbsoluteUri);
			facebookGraphQuery.AddParam("link", post.Link.AbsoluteUri);
			facebookGraphQuery.AddParam("name", post.Name);
			facebookGraphQuery.AddParam("caption", post.Caption);
			facebookGraphQuery.AddParam("message", post.Message);
			facebookGraphQuery.AddParam("description", post.Description);
			facebookGraphQuery.AddParam("actions", post.GetActionsJson());
			QueryGraph(facebookGraphQuery, delegate(FacebookGraphQuery query, Error err2)
			{
				PostOnWallGraphQueryFinish(query, post, err2, cbk);
			});
		}

		protected void PostOnWallGraphQueryFinish(FacebookGraphQuery query, FacebookWallPost post, Error err, FacebookWallPostDelegate cbk)
		{
			post.PostId = query.Params.GetValue("post_id").ToString();
			PostOnWallFinish(post, err, cbk);
		}

		protected void PostOnWallFinish(FacebookWallPost post, Error err, FacebookWallPostDelegate cbk)
		{
			if (cbk != null)
			{
				cbk(post, err);
			}
		}

		public string GetFriendsIds(FacebookFriendFilterDelegate includeFriend = null)
		{
			string[] value = (from user in Friends
				where includeFriend == null || includeFriend(user)
				select user.UserId).ToArray();
			return string.Join(",", value);
		}

		public abstract void SendAppRequest(FacebookAppRequest req, FacebookAppRequestDelegate cbk = null);

		public void PostOnWall(FacebookWallPost post, FacebookWallPostDelegate cbk = null)
		{
			AskForPermission("publish_actions", delegate(List<string> perms, Error err)
			{
				DoPostOnWall(post, err, cbk);
			});
		}

		public abstract void GetLoginFriendsInfo(string path, ErrorDelegate cbk);

		public abstract void PostOnWallWithDialog(FacebookWallPost pub, FacebookWallPostDelegate cbk = null);

		public abstract void QueryGraph(FacebookGraphQuery req, FacebookGraphQueryDelegate cbk);

		public abstract void Login(ErrorDelegate cbk, bool withUi = true);

		public abstract void Logout(ErrorDelegate cbk);

		public abstract void LoadPhoto(string userId, FacebookPhotoDelegate cbk);

		public void AskForPermission(string permission, FacebookPermissionsDelegate cbk = null)
		{
			AskForPermissions(new List<string> { permission }, cbk);
		}

		public abstract void AskForPermissions(List<string> permissions, FacebookPermissionsDelegate cbk = null);

		public virtual bool CancelPending()
		{
			return false;
		}
	}
}
