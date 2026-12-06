using DarkTonic.MasterAudio;
using UnityEngine;

public class NetworkGUIPlayerLobby : MonoBehaviour
{
	public MatchMakingDragonLook lookDirection;

	public MatchMakingBuildTeamScreen teamScreen;

	public UISprite dragonRulet;

	public UILabel PlayerName;

	public GameObject DragonContainer;

	public GameObject LoadingSprite;

	public GameObject badge;

	public UISprite LevelSprite;

	public UILabel LevelLabel;

	public UILabel PlayerName2;

	public UISprite PlayerShadow;

	private GameObject Dragon;

	private GameObject SpawnParticle;

	public PhotonPlayer Player { get; private set; }

	public void OnEnable()
	{
		SetWaiting();
	}

	public void SetWaiting()
	{
		if (Dragon != null || Player == null)
		{
			PlayerName.gameObject.SetActive(true);
			PlayerName2.gameObject.SetActive(false);
			badge.SetActive(false);
			dragonRulet.gameObject.SetActive(teamScreen == MatchMakingBuildTeamScreen.QUICK);
			if (teamScreen == MatchMakingBuildTeamScreen.QUICK)
			{
				PlayerName.SetKey("tid_mp_waiting_players");
			}
			else
			{
				PlayerName.SetKey("tid_mp_waiting");
			}
			Player = null;
			if (Dragon != null)
			{
				Object.Destroy(Dragon);
			}
			if (LevelSprite != null)
			{
				LevelSprite.gameObject.SetActive(false);
			}
			Dragon = null;
		}
	}

	public void SetDragon(int dragonId, int skinId, string botName, int dragonLevel, PhotonPlayer player)
	{
		if (Dragon != null)
		{
			return;
		}
		PlayerName.gameObject.SetActive(false);
		PlayerName2.gameObject.SetActive(true);
		badge.SetActive(true);
		dragonRulet.gameObject.SetActive(false);
		PlayerName2.color = Color.white;
		if (player == PhotonNetwork.player)
		{
			PlayerName2.SetText(HttpConnectionManager.Instance.GetUserName());
			PlayerName2.color = Color.yellow;
		}
		else if (player != null)
		{
			PlayerName2.SetText(player.name);
		}
		else
		{
			PlayerName2.SetText(botName);
		}
		if (LevelSprite != null)
		{
			LevelSprite.gameObject.SetActive(true);
		}
		if (LevelLabel != null)
		{
			LevelLabel.SetText(dragonLevel.ToString());
		}
		SpawnParticle = Object.Instantiate(Resources.Load("PFX_CartoonSpawn_small")) as GameObject;
		SpawnParticle.transform.parent = DragonContainer.transform;
		SpawnParticle.transform.localPosition = Vector3.zero;
		SpawnParticle.transform.localScale = Vector3.one;
		SpawnParticle.transform.ChangeLayerAndChildrens((teamScreen != MatchMakingBuildTeamScreen.QUICK) ? DLUIController.GUILayer2 : LayerMask.NameToLayer("UI"));
		Object.Destroy(SpawnParticle, 5f);
		DragonPrefabReferenceHelper.SetupDragonAndSkin(ref dragonId, ref skinId);
		Dragon = Object.Instantiate(Resources.Load(GameData.Instance.GetDragonById(dragonId).PrefabGUIName)) as GameObject;
		Dragon.transform.parent = DragonContainer.transform;
		Dragon.transform.localPosition = Vector3.zero;
		Dragon.transform.localRotation = Quaternion.Euler(Vector3.up * ((lookDirection != MatchMakingDragonLook.Left) ? (-121f) : 121f));
		Dragon.transform.localScale = Vector3.one * 100f;
		Dragon.transform.ChangeLayerAndChildrens((teamScreen != MatchMakingBuildTeamScreen.QUICK) ? DLUIController.GUILayer2 : LayerMask.NameToLayer("UI"));
		if (PlayerShadow != null)
		{
			PlayerShadow.gameObject.SetActive(true);
		}
		SkinEffect component = Dragon.GetComponent<SkinEffect>();
		if (component != null)
		{
			component.LoadDefaultShader = true;
			component.ApplySkin(dragonId, skinId);
			if (LoadingSprite != null && !component.IsAssetLoaded)
			{
				LoadingSprite.SetActive(true);
				component.AssetLoadedEvent += SkinLoaded;
			}
		}
		MasterAudio.PlaySoundAndForget("UIMatchmakingDragonAppear");
		Player = player;
	}

	private void SkinLoaded()
	{
		if (LoadingSprite != null)
		{
			LoadingSprite.SetActive(false);
		}
	}

	private void OnDisable()
	{
		Object.Destroy(SpawnParticle);
	}
}
