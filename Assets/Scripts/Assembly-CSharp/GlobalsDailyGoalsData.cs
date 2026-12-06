public class GlobalsDailyGoalsData
{
	public string Key { get; private set; }

	public string Value { get; private set; }

	public ResourceData Resource { get; private set; }

	public int AsInt
	{
		get
		{
			return int.Parse(Value);
		}
	}

	public GlobalsDailyGoalsData(string name, string value)
	{
		Key = name;
		Value = value;
		Resource = null;
	}

	public GlobalsDailyGoalsData(string name, ResourceData resource)
	{
		Key = name;
		Value = string.Empty;
		Resource = resource;
	}
}
