using System;
using DarkTonic.MasterAudio;
using UnityEngine;

public class PowerUpController
{
	private DragonCharacterController _dcc;

	private ActivePowerUpItem _currentActivePowerup;

	private PassivePowerUpItem _currentPassivePowerup;

	private NetworkPowerUp _networkPowerUp;

	private LazyComponent<GUIMain> GUIMainRef = new LazyComponent<GUIMain>();

	private LazyComponent<JoystickController> JoystickControllerRef = new LazyComponent<JoystickController>();

	public PassivePowerUpItem CurrentPassivePowerup
	{
		get
		{
			return _currentPassivePowerup;
		}
		private set
		{
			if (HasPassivePowerupEnabled)
			{
				OnPowerupDisabled(new PowerUpDisabledArgs(_currentPassivePowerup));
			}
			_currentPassivePowerup = value;
		}
	}

	public ActivePowerUpItem CurrentActivePowerup
	{
		get
		{
			return _currentActivePowerup;
		}
		private set
		{
			if (HasActivePowerupEnabled)
			{
				OnPowerupDisabled(new PowerUpDisabledArgs(_currentActivePowerup));
			}
			_currentActivePowerup = value;
		}
	}

	public bool HasActivePowerupEnabled
	{
		get
		{
			return CurrentActivePowerup != null;
		}
	}

	public bool HasPassivePowerupEnabled
	{
		get
		{
			return CurrentPassivePowerup != null;
		}
	}

	public float SpeedModifier
	{
		get
		{
			return (CurrentPassivePowerup == null) ? 1f : CurrentPassivePowerup.SpeedMultiplier;
		}
	}

	public float JumpModifier
	{
		get
		{
			return (CurrentPassivePowerup == null) ? 1f : CurrentPassivePowerup.JumpMultiplier;
		}
	}

	public bool IsInvulnerable
	{
		get
		{
			return CurrentPassivePowerup != null && CurrentPassivePowerup.DoesGrantInmunity;
		}
	}

	public bool CanFirePowerup
	{
		get
		{
			return CurrentActivePowerup != null && CurrentActivePowerup.CanUsePowerup;
		}
	}

	public bool HasTurbo
	{
		get
		{
			return SpeedModifier > 1f && !IsInvulnerable;
		}
	}

	public bool HasInfiniteStamina
	{
		get
		{
			return CurrentPassivePowerup != null && CurrentPassivePowerup.ItemType == PowerUpType.STAMINA;
		}
	}

	public bool HasExtraJump
	{
		get
		{
			return CurrentPassivePowerup != null && CurrentPassivePowerup.ItemType == PowerUpType.EXTRA_JUMP;
		}
	}

	private event EventHandler<PowerUpDisabledArgs> PowerupDisabled;

	public void UpdateDragonOwned(DragonCharacterController dcc)
	{
		_dcc = dcc;
	}

	public void PickedUpPowerUp(DragonCharacterController dcc, PowerUpItem powerUp, bool level)
	{
		_dcc = dcc;
		ProcessInmediateItem(powerUp as InmediatePowerUpItem);
		ProcessActiveItem(powerUp as ActivePowerUpItem);
		ProcessPassiveItem(powerUp as PassivePowerUpItem);
		MasterAudio.PlaySoundAndForget("GPPowerUpPicked");
	}

	public bool HasNetworkPowerUp()
	{
		return _networkPowerUp != null;
	}

	public NetworkPowerUp GetNetworkPowerUp()
	{
		return _networkPowerUp;
	}

	public bool UseActivePowerup()
	{
		if (!HasActivePowerupEnabled)
		{
			return false;
		}
		if (CurrentActivePowerup.CanUsePowerup)
		{
			CurrentActivePowerup.UsePowerup();
			JoystickControllerRef.Value.EnableCooldown(CurrentActivePowerup.CoolDownTime);
			return true;
		}
		return false;
	}

	public void NetworlPowerUpPicked(NetworkPowerUp networkPowerUp)
	{
		_networkPowerUp = networkPowerUp;
	}

	public void NetworkPowerUpUsed()
	{
		_networkPowerUp = null;
	}

	public void Update(float deltaTime)
	{
		UpdateActivePowerUp(deltaTime);
		UpdatePassivePowerUp(deltaTime);
		UpdateActivePowerUpGUI();
		UpdatePassivePowerUpGUI();
	}

	public bool DisablePassivePowerUp()
	{
		if (CurrentPassivePowerup != null)
		{
			CurrentPassivePowerup = null;
			if (_dcc == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon() && GameController.instance != null && GameController.instance.GuiMain != null)
			{
				Fade fade = GameController.instance.GuiMain.InfoBooster[1].gameObject.AddComponent<Fade>();
				GameController.instance.GuiMain.InfoBooster[1].gameObject.SetActive(true);
				fade.TimeWait = 0f;
				fade.TimeBeforeFade = 0f;
			}
			return true;
		}
		return false;
	}

	public void DisableActivePowerUp()
	{
		CurrentActivePowerup = null;
		if (_dcc == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon() && GameController.instance != null && GameController.instance.GuiMain != null)
		{
			Fade fade = GameController.instance.GuiMain.InfoBooster[0].gameObject.AddComponent<Fade>();
			GameController.instance.GuiMain.InfoBooster[0].gameObject.SetActive(true);
			fade.TimeWait = 0f;
			fade.TimeBeforeFade = 0f;
		}
	}

	private void UpdateActivePowerUp(float deltaTime)
	{
		if (HasActivePowerupEnabled)
		{
			CurrentActivePowerup.Update(deltaTime);
			if (CurrentActivePowerup.IsWornOut)
			{
				DisableActivePowerUp();
			}
		}
	}

	private void UpdatePassivePowerUp(float deltaTime)
	{
		if (HasPassivePowerupEnabled && !TutorialManager.Instance.IsTutorialActive())
		{
			CurrentPassivePowerup.Update(deltaTime);
			if (CurrentPassivePowerup.IsWornOut)
			{
				DisablePassivePowerUp();
			}
		}
		UpdatePassivePowerUpGUI();
	}

	private void UpdateActivePowerUpGUI()
	{
		if (!(GUIMainRef.Value == null) && _dcc == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon() && HasActivePowerupEnabled && JoystickControllerRef.Value != null && JoystickControllerRef.Value.FireButton != null && ((AttackButton)JoystickControllerRef.Value.FireButton).numUses.parent != null)
		{
			UpdateLabelWithUses(((AttackButton)JoystickControllerRef.Value.FireButton).numUses.parent.GetComponent<UIWidget>(), CurrentActivePowerup.RemainingUses);
		}
	}

	private void UpdatePassivePowerUpGUI()
	{
		if (GUIMainRef.Value == null)
		{
			return;
		}
		if (HasPassivePowerupEnabled && MultiplayerGameController.instance == null && _dcc == IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon())
		{
			if (GameController.instance != null && GameController.instance.GuiMain != null)
			{
				GameController.instance.GuiMain.SetPassivePowerupUIEnabled(true);
				SetActiveContainerTexture(GameController.instance.GuiMain.PassivePowerupContainer, CurrentPassivePowerup);
				UpdateLabelWithDuration(GameController.instance.GuiMain.PassivePowerupContainer, CurrentPassivePowerup.RemainingTimeSeconds);
			}
		}
		else
		{
			GUIMainRef.Value.SetPassivePowerupUIEnabled(false);
		}
	}

	private void ProcessInmediateItem(InmediatePowerUpItem item)
	{
		if (item != null)
		{
			item.ApplyPowerUp();
		}
	}

	private void ProcessActiveItem(ActivePowerUpItem newPowerup)
	{
		if (newPowerup != null && (!HasActivePowerupEnabled || newPowerup.Priority <= CurrentActivePowerup.Priority || !NetworkGameController.instance))
		{
			CurrentActivePowerup = newPowerup;
			CurrentActivePowerup.Init();
		}
	}

	private void ProcessPassiveItem(PassivePowerUpItem newPowerup)
	{
		if (newPowerup != null && (!HasPassivePowerupEnabled || newPowerup.Priority <= CurrentPassivePowerup.Priority || !NetworkGameController.instance))
		{
			CurrentPassivePowerup = newPowerup;
			CurrentPassivePowerup.Init();
		}
	}

	private void UpdateLabelWithDuration(UIWidget container, float remainingTime)
	{
		UILabel component = container.transform.Find("TextLabel").GetComponent<UILabel>();
		component.SetText(string.Format("{0}s", (int)Mathf.Max(remainingTime, 0f)));
		if (remainingTime <= 5f)
		{
			component.alpha = Mathf.Abs(Mathf.Sin(Time.time * 5f));
			container.transform.localScale = Vector3.Lerp(Vector3.one * 0.8f, Vector3.one * 1.4f, Mathf.Abs(Mathf.Sin(Time.time * 5f)));
		}
		else
		{
			container.transform.localScale = Vector2.one;
			component.alpha = 1f;
		}
	}

	private void UpdateLabelWithUses(UIWidget container, float uses)
	{
		if (!(container == null))
		{
			Transform transform = container.transform.Find("TextLabel");
			if (transform != null)
			{
				transform.GetComponent<UILabel>().SetKey("tid_powerup_uses", false, ((int)Mathf.Max(uses, 0f)).ToString());
			}
		}
	}

	private void UpdateLabelWithRemainingUses(UIWidget container, int currentUses, int maxUses)
	{
		UILabel component = container.transform.Find("TextLabel").GetComponent<UILabel>();
		component.SetKey("tid_powerup_remaining_uses", false, currentUses.ToString(), maxUses.ToString());
		if (currentUses <= 1)
		{
			component.alpha = Mathf.Abs(Mathf.Sin(Time.time * 5f));
			container.transform.localScale = Vector3.Lerp(Vector3.one * 0.8f, Vector3.one * 1.4f, Mathf.Abs(Mathf.Sin(Time.time * 5f)));
		}
	}

	public void SetActiveContainerTexture(UIWidget container, PowerUpItem item)
	{
		container.transform.Find("PowerUpSprite").GetComponent<UITexture>().mainTexture = Resources.Load(GameResourcesManager.GetBoosterIconResourceByType(item.ItemType)) as Texture2D;
	}

	public void OnPowerupDisabled(PowerUpDisabledArgs args)
	{
		if (this.PowerupDisabled != null)
		{
			this.PowerupDisabled(this, args);
		}
	}
}
