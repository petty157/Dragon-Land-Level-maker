using DarkTonic.MasterAudio;
using UnityEngine;

public class FinalCoin : MonoBehaviour
{
	public bool shouldRaise;

	public bool applyShadow = true;

	public bool shadowToParent;

	public float distanceToHeight = 10f;

	private float destY;

	private float _deltaParticle = -1f;

	private float _maxDeltaParticle = 1f;

	private bool _firstEnter = true;

	private GameObject _shadow;

	public GameObject RenderableObject;

	private void Start()
	{
		if (shouldRaise)
		{
			destY = base.transform.position.y + 2f;
		}
		else
		{
			destY = base.transform.position.y;
		}
		if (applyShadow)
		{
			Shadow shadow = base.gameObject.AddComponent<Shadow>();
			Material shadowMat = Resources.Load<Material>("shadowCoin");
			if (shadowMat != null)
			{
				shadow.shadowMaterial = Object.Instantiate(shadowMat) as Material;
			}
			shadow.AttachToParent = true;
			shadow.Scale = 0.5f;
			shadow.attachObject = base.transform.Find("Cylinder").gameObject;
			shadow.OnReload();
			shadow.RotateShadow(90f);
		}
	}

	private void Update()
	{
		if (Input.GetKeyUp(KeyCode.L))
		{
			IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position = base.transform.position + Vector3.up * 10f;
		}
		if (_deltaParticle >= 0f)
		{
			_deltaParticle += Time.deltaTime;
			if (_deltaParticle >= _maxDeltaParticle)
			{
				_deltaParticle = -1f;
				Object.Destroy(base.gameObject, 1f);
			}
		}
		else if (base.transform.position.y < destY)
		{
			base.transform.position = base.transform.position + Vector3.forward * Time.deltaTime;
		}
		UpdateShadow();
	}

	private void UpdateShadow()
	{
		if ((bool)_shadow)
		{
			Vector3 position = base.transform.position;
			position.y = _shadow.transform.position.y;
			_shadow.transform.position = position;
			Vector3 eulerAngles = RenderableObject.transform.rotation.eulerAngles;
			eulerAngles.x = _shadow.transform.rotation.eulerAngles.x;
			eulerAngles.z = _shadow.transform.rotation.eulerAngles.z;
			eulerAngles.y += 90f;
			_shadow.transform.rotation = Quaternion.Euler(eulerAngles);
		}
	}

	private void OnDestroy()
	{
		Shadow component = GetComponent<Shadow>();
		if ((bool)component)
		{
			Object.Destroy(component);
		}
	}

	private bool CanPickUpCoin()
	{
		return CameraController.Instance == null || !CameraController.Instance.IsCameraScroll() || !CameraController.Instance.IsCameraScrollTakingDamage();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!other.CompareTag("Player") || !_firstEnter || !CanPickUpCoin())
		{
			return;
		}
		DragonCharacterController component = other.GetComponent<DragonCharacterController>();
		ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(component);
		if (!(component != null) || component.GetLifePlayer().Dead)
		{
			return;
		}
		component.DragonCollisionController.IsInmune = true;
		if (GameData.Instance.GameMode == GAMEMODE.EPISODE)
		{
			SendFunnelTracker();
		}
		MasterAudio.PlaySoundAndForget("GPBigCoinPicked");
		if (!IGameController.IGCInstance.IsMicroLevel())
		{
			IGameController.IGCInstance.ComboRewards.transform.position = component.transform.position + Vector3.forward * 2.5f + Vector3.up * 0.5f;
			IGameController.IGCInstance.ComboRewards.Coins = 25;
			IGameController.IGCInstance.ComboRewards.ThrowCoins(proxyPlayer);
		}
		_firstEnter = false;
		base.gameObject.SetActive(false);
		GameObject obj = Object.Instantiate(ResourcesEx.Load("SuperCoinSparks"), base.transform.position, Quaternion.identity) as GameObject;
		Object.Destroy(obj, 5f);
		_deltaParticle = 0f;
		if ((bool)_shadow)
		{
			Object.Destroy(_shadow);
			_shadow = null;
		}
		if ((bool)CameraController.Instance && (bool)CameraController.Instance.DummyPointEndAnimation)
		{
			GameController.instance.LevelComplete();
			CameraController.Instance.SetEndCamera(delegate
			{
				IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DisableShadow();
				GameController.instance.ShowEndLevel();
			});
			return;
		}
		CameraOrientativeTrigger component2 = Camera.main.GetComponent<CameraOrientativeTrigger>();
		SplineCamera component3 = Camera.main.GetComponent<SplineCamera>();
		if ((bool)component2 && !component2.enabled && (bool)component3 && component3.enabled)
		{
			component2.enabled = true;
			component3.enabled = false;
		}
		EventController.instance.LevelComplete(proxyPlayer);
		GameController.instance.GameMode.GameWins(4f);
	}

	private void SendFunnelTracker()
	{
		switch (UserState.Instance.EpisodeMaxLevelReached)
		{
		case 1:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventCollectBigCoinLevel1);
			break;
		case 2:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventCollectBigCoinLevel2);
			break;
		case 4:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventCollectCageLevel4);
			break;
		case 21:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventCollectBigCoinEpisode2);
			break;
		case 22:
			EventTrackerHelper.Funnel("GameEvent", EventsIds.EventCollectBigCoinEpisode2Level2);
			break;
		}
	}
}
