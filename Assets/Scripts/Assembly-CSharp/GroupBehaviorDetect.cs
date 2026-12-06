public class GroupBehaviorDetect : GroupBehavior
{
	public override void Start()
	{
		base.Start();
	}

	public override void Update()
	{
		if (_triggered)
		{
			return;
		}
		for (int i = 0; i < _group.Length; i++)
		{
			if (_group[i]._behaviorController.GetBehaviorState() == BehaviorController.BehaviorState.Active)
			{
				PropagateStateAngry();
				break;
			}
		}
	}
}
