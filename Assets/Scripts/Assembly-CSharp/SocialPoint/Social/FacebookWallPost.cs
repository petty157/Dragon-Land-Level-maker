using System;
using System.Collections.Generic;
using SocialPoint.Attributes;

namespace SocialPoint.Social
{
	public class FacebookWallPost : FacebookRequest
	{
		public string To { get; set; }

		public Uri Picture { get; set; }

		public Uri Link { get; set; }

		public string Name { get; set; }

		public string Caption { get; set; }

		public string Message { get; set; }

		public string Description { get; set; }

		public string PostId { get; set; }

		public List<FacebookWallPostAction> Actions { get; private set; }

		public FacebookWallPost(string name = "", string message = "")
		{
			Actions = new List<FacebookWallPostAction>();
			Name = name;
			Message = message;
		}

		public void AddAction(string name, string link)
		{
			Actions.Add(new FacebookWallPostAction(name, link));
		}

		public string GetActionsJson()
		{
			if (Actions.Count == 0)
			{
				return string.Empty;
			}
			AttrList attrList = new AttrList();
			for (int i = 0; i < Actions.Count; i++)
			{
				FacebookWallPostAction facebookWallPostAction = Actions[i];
				AttrDic attrDic = new AttrDic();
				attrDic.Set("name", new AttrString(facebookWallPostAction.Name));
				attrDic.Set("link", new AttrString(facebookWallPostAction.Link));
				attrList.Add(attrDic);
			}
			return attrList.ToString();
		}
	}
}
