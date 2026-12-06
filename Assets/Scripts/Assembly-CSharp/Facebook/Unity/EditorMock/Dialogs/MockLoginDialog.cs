using System;
using System.Collections.Generic;
using Facebook.MiniJSON;
using UnityEngine;

namespace Facebook.Unity.Editor.Dialogs
{
	/// <summary>
	/// PC restore stub — no Facebook Graph API (ambiguous FB.API overloads in ripped SDK).
	/// </summary>
	internal class MockLoginDialog : EditorFacebookMockDialog
	{
		private string accessTokenField = string.Empty;

		protected override string DialogTitle
		{
			get { return "Mock Login Dialog"; }
		}

		protected override void DoGui()
		{
			GUILayout.BeginHorizontal();
			GUILayout.Label("User Access Token:");
			accessTokenField = GUILayout.TextField(accessTokenField, GUI.skin.textArea, GUILayout.MinWidth(400f));
			GUILayout.EndHorizontal();
		}

		protected override void SendSuccessResult()
		{
			string token = string.IsNullOrEmpty(accessTokenField) ? "pc_editor_mock_token" : accessTokenField;
			List<string> granted = new List<string> { "public_profile" };
			List<string> declined = new List<string>();
			AccessToken newToken = new AccessToken(token, "pc_editor_user", DateTime.Now.AddDays(60.0), granted, DateTime.Now);
			IDictionary<string, object> dictionary2 = (IDictionary<string, object>)Json.Deserialize(newToken.ToJson());
			dictionary2["granted_permissions"] = granted;
			dictionary2["declined_permissions"] = declined;
			if (!string.IsNullOrEmpty(base.CallbackID))
				dictionary2["callback_id"] = base.CallbackID;
			if (base.Callback != null)
				base.Callback(Json.Serialize(dictionary2));
		}
	}
}

