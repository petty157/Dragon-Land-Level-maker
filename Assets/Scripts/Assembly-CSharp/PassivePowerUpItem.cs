using System;

public class PassivePowerUpItem : PowerUpItem
{
	private float _elapsedDuration;

	private float _extraDuration;

	public float RemainingTimeSeconds
	{
		get
		{
			return Math.Max(base.Duration + _extraDuration - _elapsedDuration, 0f);
		}
	}

	public virtual bool DoesWearOut
	{
		get
		{
			return true;
		}
	}

	public bool DoesGrantInmunity { get; protected set; }

	public float JumpMultiplier { get; protected set; }

	public float SpeedMultiplier { get; set; }

	public PassivePowerUpItem(ItemData itemData)
		: base(itemData)
	{
		SpeedMultiplier = base.ItemDataRef.ExtraData.GetValueOrDefault("speed_mult").ToFloat(1f);
		JumpMultiplier = base.ItemDataRef.ExtraData.GetValueOrDefault("jump_mult").ToFloat(1f);
		DoesGrantInmunity = false;
	}

	public override void Init()
	{
		base.Init();
		_elapsedDuration = 0f;
	}

	public override void Update(float deltaTime)
	{
		_elapsedDuration += deltaTime;
		if (_elapsedDuration >= base.Duration + _extraDuration && DoesWearOut)
		{
			MarkAsWornOut();
		}
	}

	public void AddExtraTime(float time)
	{
		_extraDuration = time;
	}
}
