using System;
using DarkTonic.MasterAudio;
using UnityEngine;

public class RewardCellContainer : MonoBehaviour
{
	public GameObject DummyPoint;

	public UILabel Label;

	private GameObject _rewardGO;

	private ResourceData _reward;

	private Action _callback;

	public void Init(ResourceData reward, float timeToMove, Color32 textColor, Vector3 scale3D, string useSound, bool onlyRotate = false, Action callback = null)
	{
		_reward = reward;
		_callback = callback;
		Label.color = textColor;
		Label.SetKey("tid_gacha_reward_name", false, GameResourcesManager.GetResourceNotLocalized(_reward), PrototypeHelper.FormatValueWithPoints(GemCurrencyMult.DisplayValue(_reward)));
		DummyPoint.transform.localPosition = 150f * Vector3.back;
		string gachaPrefab = GameResourcesManager.GetGachaPrefab(_reward.TypeResource, _reward.Type);
		GameObject prefab = LoadGachaPrefab(gachaPrefab);
		if (prefab == null)
		{
			// Avoid NGUITools.AddChild → Instantiate(null), which stalls GivingRewardWait.
			DL_GachaAuditLog.OnResourceLoad(gachaPrefab ?? "(null)", false);
			TriggerCallback();
			return;
		}
		DL_GachaAuditLog.OnResourceLoad(gachaPrefab, true);
		_rewardGO = NGUITools.AddChild(DummyPoint, prefab);
		if (_rewardGO != null)
		{
			_rewardGO.transform.ChangeLayerAndChildrens(DummyPoint.layer);
			if (reward.TypeResource == GameResourcesManager.ResourceType.BOOSTER)
			{
				_rewardGO.transform.localScale = scale3D * 0.9f;
			}
			else
			{
				_rewardGO.transform.localScale = scale3D;
			}
			if (timeToMove > 0f)
			{
				GiftAppearEffect giftAppearEffect = _rewardGO.AddComponent<GiftAppearEffect>();
				giftAppearEffect.EffectTime = timeToMove;
				giftAppearEffect.OnFinishAction = delegate
				{
					TriggerCallback();
				};
			}
			if (onlyRotate)
			{
				OnlyRorateReward();
			}
			if (!string.IsNullOrEmpty(useSound))
			{
				MasterAudio.PlaySoundAndForget(useSound);
			}
		}
		else
		{
			TriggerCallback();
		}
	}

	public void DoubleReward()
	{
		Animate3DReward();
		InstantiateParticlesExplosion();
		InstantiateDoubledText();
		IncrementRewardLabel();
	}

	private void Animate3DReward()
	{
		TweenScale component = DummyPoint.GetComponent<TweenScale>();
		if (component != null)
		{
			component.enabled = true;
			component.PlayForward();
		}
	}

	private void OnlyRorateReward()
	{
		TweenPosition component = DummyPoint.GetComponent<TweenPosition>();
		if (component != null)
		{
			component.enabled = true;
			component.PlayForward();
		}
		TweenRotation component2 = DummyPoint.GetComponent<TweenRotation>();
		if (component2 != null)
		{
			component2.enabled = true;
			component2.PlayForward();
		}
	}

	private void InstantiateParticlesExplosion()
	{
		GameObject gameObject = NGUITools.AddChild(DummyPoint, Resources.Load("PFX_giftbox_appears") as GameObject);
		gameObject.transform.ChangeLayerAndChildrens(DummyPoint.layer);
		gameObject.transform.localRotation = Quaternion.LookRotation(Vector3.up);
		gameObject.transform.localPosition = 150f * Vector3.back;
		gameObject.transform.localScale = new Vector3(100f, 100f, 100f);
		UnityEngine.Object.Destroy(gameObject, 2f);
		MasterAudio.PlaySoundAndForget("EFGatchaPrize");
	}

	private void InstantiateDoubledText()
	{
		GameObject gameObject = NGUITools.AddChild(Label.gameObject, Resources.Load("PanelFeedDoubleReward") as GameObject);
		gameObject.transform.ChangeLayerAndChildrens(DLUIController.GUILayer5);
		gameObject.transform.localScale = new Vector3(3f, 3f, 3f);
		gameObject.transform.GetComponentInChildren<UILabel>().SetKey("tid_gacha_double_reward_multiplier");
	}

	private void IncrementRewardLabel()
	{
		CountController component = Label.gameObject.GetComponent<CountController>();
		if (component != null)
		{
			component.timeToCount = 0.6f;
			component.Init(GemCurrencyMult.DisplayValue(_reward), GemCurrencyMult.DisplayValue(_reward) * 2, "tid_gacha_reward_name", _reward, null);
		}
	}

	private static GameObject LoadGachaPrefab(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return null;
		}
		GameObject prefab = Resources.Load(path) as GameObject;
		if (prefab != null)
		{
			return prefab;
		}
		// Disk layout under Resources is often lowercase; APK path uses Gameplay/...
		string lower = path.ToLowerInvariant();
		if (lower != path)
		{
			prefab = Resources.Load(lower) as GameObject;
			if (prefab != null)
			{
				return prefab;
			}
		}
		int slash = path.LastIndexOf('/');
		if (slash >= 0 && slash < path.Length - 1)
		{
			string bare = path.Substring(slash + 1);
			prefab = Resources.Load(bare) as GameObject;
			if (prefab != null)
			{
				return prefab;
			}
			prefab = Resources.Load("gameplay/spawners/collectables/" + bare) as GameObject;
			if (prefab != null)
			{
				return prefab;
			}
			prefab = Resources.Load("Gameplay/Spawners/Collectables/" + bare) as GameObject;
		}
		return prefab;
	}

	private void TriggerCallback()
	{
		if (_callback != null)
		{
			_callback();
		}
	}

	private void OnDestroy()
	{
		_callback = null;
		if (_rewardGO != null)
		{
			UnityEngine.Object.Destroy(_rewardGO);
		}
	}
}
