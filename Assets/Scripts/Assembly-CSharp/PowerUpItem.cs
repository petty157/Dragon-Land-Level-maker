using System;

public abstract class PowerUpItem : BaseItem
{
	public ItemUserState ItemStateRef
	{
		get
		{
			return UserState.Instance.GetOrCreateUserStateById(base.ItemDataRef.Id);
		}
	}

	public bool IsWornOut { get; protected set; }

	public virtual int Priority
	{
		get
		{
			return base.ItemDataRef.Priority;
		}
	}

	public override int Amount
	{
		get
		{
			return ItemStateRef.Count;
		}
	}

	public float Duration { get; protected set; }

	public PowerUpItem(ItemData itemData)
		: base(itemData)
	{
		Duration = Math.Max(base.ItemDataRef.ExtraData.GetValueOrDefault("duration_secs").ToFloat(0f), 1f);
	}

	public virtual void Init()
	{
		IsWornOut = false;
	}

	public abstract void Update(float deltaTime);

	public virtual void MarkAsWornOut()
	{
		IsWornOut = true;
	}
}
