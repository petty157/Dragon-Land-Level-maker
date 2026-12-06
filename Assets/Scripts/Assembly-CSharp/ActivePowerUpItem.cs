using System;

public class ActivePowerUpItem : PowerUpItem
{
	private JoystickController _joystickController;

	private int _numUses;

	private float _remainingCooldown;

	private int _extraHits;

	private JoystickController Joystick
	{
		get
		{
			if (_joystickController == null)
			{
				_joystickController = GameController.instance.JoystickControllerRef;
			}
			return _joystickController;
		}
	}

	public float CoolDownTime { get; private set; }

	public float RemainingUses
	{
		get
		{
			return Math.Max(base.Duration + (float)_extraHits - (float)_numUses, 0f);
		}
	}

	public bool CanUsePowerup
	{
		get
		{
			return !base.IsWornOut && !IsInCooldown;
		}
	}

	public bool IsInCooldown
	{
		get
		{
			return _remainingCooldown > 0f;
		}
	}

	public ActivePowerUpItem(ItemData itemData)
		: base(itemData)
	{
	}

	public override void Init()
	{
		base.Init();
		_numUses = 0;
		_remainingCooldown = 0f;
		Joystick.EnableAttackButton();
		if (base.ItemType == PowerUpType.ATTACK)
		{
			Joystick.SetAttackButtonSpriteName("ic_snatch");
		}
		else if (base.ItemType == PowerUpType.SPECIAL_ATTACK)
		{
			Joystick.SetAttackButtonSpriteName("ic_snatch");
		}
		CoolDownTime = GameData.Instance.GetDragonById(UserState.Instance.CurrentDragonID).SpecialAttackCooldown;
	}

	public void ForceNumUses(int num)
	{
		_numUses = num;
	}

	public int GetNumUses()
	{
		return _numUses;
	}

	public void SetHits(int num)
	{
		base.Duration = num;
	}

	public void AddExtraHits(int num)
	{
		_extraHits = num;
	}

	public void ReloadBaseTime()
	{
		_numUses = 0;
	}

	private void UpdateByNumUses()
	{
		_numUses++;
		if ((float)_numUses == base.Duration + (float)_extraHits)
		{
			MarkAsWornOut();
			Joystick.DisableAttackButton();
		}
	}

	public override void Update(float deltaTime)
	{
		if (_remainingCooldown > 0f)
		{
			_remainingCooldown -= deltaTime;
			if (_remainingCooldown <= 0f && !base.IsWornOut)
			{
				Joystick.EnableAttackButton();
			}
		}
	}

	public void UsePowerup()
	{
		if (!IsInCooldown && !base.IsWornOut)
		{
			UpdateByNumUses();
			_remainingCooldown = CoolDownTime;
			Joystick.EnableCooldown(3f);
		}
	}
}
