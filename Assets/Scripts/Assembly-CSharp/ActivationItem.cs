public class ActivationItem : UnsafeMapElement
{
	private bool _activation;

	public bool HaveTriggerAsigned;

	public bool Activation
	{
		get
		{
			return _activation;
		}
		set
		{
			_activation = value;
			if (value)
			{
				OnStartAfterActivation();
			}
		}
	}

	protected virtual void OnStartAfterActivation()
	{
	}

	public override bool IsSafe()
	{
		return true;
	}
}
