using System.Collections.Generic;
using SocialPoint.Base;
using SocialPoint.Utils;
using UnityEngine;
using UnityEngine.SocialPlatforms;
using UnityEngine.SocialPlatforms.GameCenter;

namespace SocialPoint.Social
{
	public class UnityGameCenter : IGameCenter
	{
		public enum States
		{
			LoggedIn = 0,
			LoggingIn = 1,
			LoggedOut = 2,
			Error = 3
		}

		private static readonly string PhotosCacheFolder = "GameCenter";

		private GameCenterUser _user;

		private States _state;

		private List<GameCenterUser> _friends;

		private string _loginSessionUID;

		public override GameCenterUser User
		{
			get
			{
				return _user;
			}
		}

		public Dictionary<string, double> Achievements { get; private set; }

		public bool ShowLoginWindow { get; private set; }

		public bool PlayerVerification { get; private set; }

		public States State
		{
			get
			{
				return _state;
			}
			private set
			{
				if (_state != value)
				{
					_state = value;
					NotifyStateChanged();
				}
			}
		}

		public override List<GameCenterUser> Friends
		{
			get
			{
				return _friends;
			}
		}

		public override bool IsConnected
		{
			get
			{
				return State == States.LoggedIn;
			}
		}

		public override bool IsConnecting
		{
			get
			{
				return State == States.LoggingIn;
			}
		}

		public override bool HasError
		{
			get
			{
				return State == States.Error;
			}
		}

		public UnityGameCenter(bool playerVerification = true)
		{
			_friends = new List<GameCenterUser>();
			_user = new GameCenterUser(string.Empty, string.Empty, string.Empty);
			ShowLoginWindow = false;
			State = States.LoggedOut;
			PlayerVerification = playerVerification;
		}

		private void LoginFinish(Error err, ErrorDelegate cbk = null)
		{
			if (!Error.IsNullOrEmpty(err))
			{
				State = States.Error;
			}
			else
			{
				State = States.LoggedIn;
			}
			if (cbk != null)
			{
				cbk(err);
			}
			TrackLoginEndEvent(GetLoginSessionUID(), State.ToString());
			ClearLoginSessionUID();
		}

		private void LoginLoadPlayerData(ErrorDelegate cbk = null)
		{
			if (!UnityEngine.Social.Active.localUser.authenticated)
			{
				_friends.Clear();
				_user = new GameCenterUser(string.Empty, string.Empty, string.Empty);
				State = States.LoggedOut;
				if (cbk != null)
				{
					cbk(new Error("Could not login."));
				}
				return;
			}
			GameCenterUser gameCenterUser = new GameCenterUser(UnityEngine.Social.Active.localUser.id, UnityEngine.Social.Active.localUser.userName, UnityEngine.Social.Active.localUser.userName, UnityEngine.Social.Active.localUser.underage ? GameCenterUser.AgeGroup.Underage : GameCenterUser.AgeGroup.Adult);
			if (_user != gameCenterUser)
			{
				State = States.LoggingIn;
			}
			_user = gameCenterUser;
			if (cbk != null)
			{
				cbk(null);
			}
		}

		private void LoginDownloadFriends(ErrorDelegate cbk, bool initial = true)
		{
			if ((UnityEngine.Social.Active.localUser.friends == null || UnityEngine.Social.Active.localUser.friends.Length == 0) && initial)
			{
				UnityEngine.Social.Active.localUser.LoadFriends(delegate(bool success)
				{
					if (success)
					{
						LoginDownloadFriends(cbk, false);
					}
					else if (cbk != null)
					{
						cbk(new Error("Could not load friends."));
					}
				});
				return;
			}
			if (UnityEngine.Social.Active.localUser.friends.Length > 0)
			{
				Friends.Clear();
				for (int num = 0; num < UnityEngine.Social.Active.localUser.friends.Length; num++)
				{
					if (UnityEngine.Social.Active.localUser.friends[num] != null && UnityEngine.Social.Active.localUser.friends[num] is IUserProfile)
					{
						IUserProfile userProfile = UnityEngine.Social.Active.localUser.friends[num];
						Friends.Add(new GameCenterUser(userProfile.id, userProfile.userName, userProfile.userName));
					}
				}
			}
			if (cbk != null)
			{
				cbk(null);
			}
		}

		private void DoUpdateAchievement(GameCenterAchievement achi, GameCenterAchievementDelegate cbk = null)
		{
			GKAchievementReporter.ReportAchievement(achi.Id, 100f, true);
		}

		private void DownloadAchievements(ErrorDelegate cbk)
		{
			if (Achievements != null)
			{
				if (cbk != null)
				{
					cbk(null);
				}
				return;
			}
			UnityEngine.Social.LoadAchievements(delegate(IAchievement[] achievements)
			{
				if (achievements != null)
				{
					Achievements = new Dictionary<string, double>();
					for (int i = 0; i < achievements.Length; i++)
					{
						if (achievements[i] != null && achievements[i] is IAchievement)
						{
							IAchievement achievement = achievements[i];
							Achievements.Add(achievement.id, achievement.percentCompleted);
						}
					}
					Debug.Log("Got " + achievements.Length + " achievement instances");
					string text = "My achievements:\n";
					foreach (IAchievement achievement2 in achievements)
					{
						string text2 = text;
						text = string.Concat(text2, "\t", achievement2.id, " ", achievement2.percentCompleted, " ", achievement2.completed, " ", achievement2.lastReportedDate, "\n");
					}
					Debug.Log(text);
				}
				else
				{
					Debug.Log("No achievements returned");
				}
				if (cbk != null)
				{
					Error err = null;
					if (Achievements == null)
					{
						err = new Error("Could not download achievements.");
					}
					cbk(err);
				}
			});
		}

		public override void Login(ErrorDelegate cbk)
		{
			UnityEngine.Social.Active = new GameCenterPlatform();
			if (State != States.LoggedOut && State != States.Error)
			{
				if (cbk != null)
				{
					Error error = null;
					error = ((State != States.LoggingIn) ? new Error("Invalid game center state.") : new Error("Currently logging in."));
					cbk(error);
				}
				return;
			}
			CreateLoginSessionUID();
			TrackLoginStartEvent(GetLoginSessionUID());
			State = States.LoggingIn;
			UnityEngine.Social.Active.localUser.Authenticate(delegate(bool success)
			{
				if (success)
				{
					LoginLoadPlayerData(delegate(Error err)
					{
						if (!Error.IsNullOrEmpty(err))
						{
							LoginFinish(err, cbk);
						}
						else
						{
							LoginDownloadFriends(delegate(Error err2)
							{
								if (!Error.IsNullOrEmpty(err2))
								{
									LoginFinish(err2, cbk);
								}
								else
								{
									DownloadAchievements(delegate(Error err3)
									{
										LoginFinish(err3, cbk);
									});
								}
							});
						}
					});
				}
				else
				{
					LoginFinish(new Error("Could not login"), cbk);
				}
			});
		}

		public override void UpdateScore(GameCenterScore score, GameCenterScoreDelegate cbk = null)
		{
			if (State != States.LoggedIn)
			{
				if (cbk != null)
				{
					cbk(score, new Error("GameCenter is not logged in"));
				}
				return;
			}
			UnityEngine.Social.Active.ReportScore(score.Value, score.Category, delegate(bool success)
			{
				if (cbk != null)
				{
					Error err = null;
					if (!success)
					{
						err = new Error(string.Format("Could not update score in '{0}'.", score.Category));
					}
					cbk(score, err);
				}
			});
		}

		public override void ResetAchievements(ErrorDelegate cbk = null)
		{
			if (State != States.LoggedIn)
			{
				if (cbk != null)
				{
					cbk(new Error("GameCenter is not logged in"));
				}
				return;
			}
			GameCenterPlatform.ResetAllAchievements(delegate(bool success)
			{
				Debug.Log("Hemos reseteado los achievements " + success);
				if (cbk != null)
				{
					Error err = null;
					if (!success)
					{
						err = new Error("Could not reset achievements.");
					}
					cbk(err);
				}
			});
		}

		public override void UpdateAchievement(GameCenterAchievement achi, GameCenterAchievementDelegate cbk = null)
		{
			if (State != States.LoggedIn)
			{
				if (cbk != null)
				{
					cbk(achi, new Error("GameCenter is not logged in"));
				}
				return;
			}
			DownloadAchievements(delegate(Error err)
			{
				if (!Error.IsNullOrEmpty(err))
				{
					if (cbk != null)
					{
						cbk(achi, err);
					}
				}
				else
				{
					DoUpdateAchievement(achi, cbk);
				}
			});
		}

		public override void LoadPhoto(string userId, uint photoSize, GameCenterPhotoDelegate cbk = null)
		{
			if (State != States.LoggedIn)
			{
				if (cbk != null)
				{
					cbk(null, new Error("GameCenter is not logged in"));
				}
				return;
			}
			string tmpFilePath = Application.temporaryCachePath + "/" + PhotosCacheFolder + "/" + userId + "_" + photoSize + ".png";
			UnityEngine.Social.Active.LoadUsers(new string[1] { userId }, delegate(IUserProfile[] users)
			{
				Error error = null;
				if (users == null || users.Length == 0)
				{
					error = new Error(string.Format("User with id {0} not found.", userId));
				}
				else
				{
					IUserProfile userProfile = users[0];
					if (userProfile.image != null)
					{
						Texture2D texture2D = Object.Instantiate(userProfile.image);
						texture2D.Resize((int)photoSize, (int)photoSize);
						error = ImageUtils.SaveTextureToFile(texture2D, tmpFilePath);
					}
					else
					{
						tmpFilePath = null;
						error = new Error(string.Format("User with id {0} does not have an image.", userId));
					}
				}
				if (cbk != null)
				{
					cbk(tmpFilePath, error);
				}
			});
		}

		private void CreateLoginSessionUID()
		{
			_loginSessionUID = SocialEventTracker.CreateLoginSessionUID();
		}

		private void ClearLoginSessionUID()
		{
			_loginSessionUID = string.Empty;
		}

		private string GetLoginSessionUID()
		{
			return _loginSessionUID;
		}
	}
}
