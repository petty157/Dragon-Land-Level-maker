using DarkTonic.MasterAudio;
using UnityEngine;

public class DragonExperienceCellController : MonoBehaviour
{
	public DragonIconController DragonIcon;

	public LevelBadgeController LevelBadge;

	public FillBarController ExperienceBar;

	public UI3DDragonLoader DragonLoader;

	public UILabel AmountExp;

	private float _initValue;

	private float _endValue;

	private int _dragonId;

	private int _amountTimes;

	private DragonUserState dus;

	public void SetFakeInitInfo(int idDragon = 0)
	{
		if (DragonIcon != null)
		{
			DragonIcon.SetDragon(idDragon);
		}
		if (DragonLoader != null)
		{
			DragonLoader.ReloadDragon(idDragon, 0, "GUILevel8", 140f, 121f, true);
		}
		int num = 3;
		_initValue = 0.36f;
		AmountExp.SetText("540/1.500 XP");
		int num2 = 5;
		_endValue = 0.11764706f;
		_amountTimes = num2 - num;
		ExperienceBar.SetStartSize(_initValue, "GUILevel9");
	}

	public void InitFakeAnimation()
	{
		AmountExp.SetText("200/1.700 XP");
		ExperienceBar.FinishFullBar = GameData.Instance.MaxTierDragonEvolution(_dragonId);
		ExperienceBar.SetSize(_initValue, _endValue, _amountTimes, delegate
		{
			OnEndUpdateExperience();
		}, delegate
		{
			OnLevelReachedAction();
		});
	}

	public int GetDragonId()
	{
		return _dragonId;
	}

	public void SetInitInfo(int dragonId)
	{
		if (DragonIcon != null)
		{
			DragonIcon.SetDragon(dragonId);
		}
		if (DragonLoader != null)
		{
			DragonLoader.ReloadDragon(dragonId, UserState.Instance.GetDragonOwnedById(dragonId).SelectedSkin, "GUILevel8", 140f, 121f, true);
		}
		LevelBadge.SetLevel(dragonId);
		dus = UserState.Instance.GetDragonOwnedById(dragonId);
		int level = dus.Level;
		_initValue = (float)dus.GetCurrentLevelExperience() / (float)dus.GetNextLevelExperience();
		_dragonId = dragonId;
		AmountExp.SetText(PrototypeHelper.FormatValueWithPoints(dus.GetCurrentLevelExperience()) + "/" + PrototypeHelper.FormatValueWithPoints(dus.GetNextLevelExperience()) + " XP");
		EndLevelInfo.Instance.ApplyXpToDragons(dragonId);
		int level2 = dus.Level;
		_endValue = (float)dus.GetCurrentLevelExperience() / (float)dus.GetNextLevelExperience();
		_amountTimes = level2 - level;
		if (dus.MaxLevel)
		{
			AmountExp.SetKey("MaxLives");
			ExperienceBar.SetStartSize(1f, "GUILevel9");
		}
		else
		{
			ExperienceBar.SetStartSize(_initValue, "GUILevel9");
		}
	}

	public void InitAnimation()
	{
		if (dus == null)
		{
			return;
		}
		if (dus.MaxLevel)
		{
			AmountExp.SetKey("MaxLives");
			OnEndUpdateExperience();
			return;
		}
		AmountExp.SetKey("tid_end_level_xp", false, PrototypeHelper.FormatValueWithPoints(dus.GetCurrentLevelExperience()), PrototypeHelper.FormatValueWithPoints(dus.GetNextLevelExperience()));
		ExperienceBar.SetSize(_initValue, _endValue, _amountTimes, delegate
		{
			OnEndUpdateExperience();
		}, delegate
		{
			OnLevelReachedAction();
		});
	}

	private void OnLevelReachedAction()
	{
		if (_amountTimes > 0)
		{
			_amountTimes--;
			LevelBadge.IncrementLevel();
			LevelBadge.Bounce();
		}
		MasterAudio.PlaySoundAndForget("ANDragonLevelUp");
		if (DragonLoader != null)
		{
			GameObject gameObject = DragonLoader.ContainerDragon.transform.GetChild(0).gameObject;
			GameObject gameObject2 = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.DRAGON_LEVEL_UP, gameObject.transform.position + Vector3.up * 0.2f + Vector3.back, Quaternion.identity);
			gameObject2.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel5"));
			Animator componentInChildren = gameObject.GetComponentInChildren<Animator>();
			if (componentInChildren != null)
			{
				componentInChildren.SetTrigger("LevelUp");
			}
		}
	}

	private void OnEndUpdateExperience()
	{
	}
}
