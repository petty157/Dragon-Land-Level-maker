using SocialPoint.Attributes;

public class GameModeUserState
{
	private const string GameModeStatusAttrKey = "Status";

	private const string GameModeStatusChangedAttrKey = "StatusChanged";

	public CompleteType CompleteStatus { get; private set; }

	public bool StatusChanged { get; private set; }

	public bool IsLocked
	{
		get
		{
			return CompleteStatus.Equals(CompleteType.Locked);
		}
	}

	public bool IsUnlocked
	{
		get
		{
			return CompleteStatus.Equals(CompleteType.Unlocked);
		}
	}

	public bool IsComplete
	{
		get
		{
			return CompleteStatus.Equals(CompleteType.Complete);
		}
	}

	public GameModeUserState()
	{
		CompleteStatus = CompleteType.Locked;
		StatusChanged = false;
	}

	public GameModeUserState(AttrDic node)
	{
		CompleteStatus = (CompleteType)node["Status"].AsValue.ToInt();
		StatusChanged = node["StatusChanged"].AsValue.ToBool();
	}

	public Attr Serialize()
	{
		AttrDic attrDic = new AttrDic();
		attrDic.SetValue("Status", (int)CompleteStatus);
		attrDic.SetValue("StatusChanged", StatusChanged);
		return attrDic;
	}

	public bool Unlock()
	{
		if (CompleteStatus.Equals(CompleteType.Locked))
		{
			CompleteStatus = CompleteType.Unlocked;
			StatusChanged = true;
			return true;
		}
		return false;
	}

	public void ProcessStatusChanged()
	{
		StatusChanged = false;
	}
}
