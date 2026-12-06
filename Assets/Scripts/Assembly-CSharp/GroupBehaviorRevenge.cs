public class GroupBehaviorRevenge : GroupBehavior
{
	public override void Start()
	{
		base.Start();
		for (int i = 0; i < _group.Length; i++)
		{
			_group[i].EventDeath += EnemyDead;
		}
	}

	private void EnemyDead(object sender, HitInfo args)
	{
		if (_triggered)
		{
			return;
		}
		for (int i = 0; i < _group.Length; i++)
		{
			if (_group[i] != null)
			{
				_group[i].EventDeath -= EnemyDead;
				_group[i].Blind = false;
				_group[i].SetAngry(IGameController.IGCInstance.PlayerControllerProxyRef);
				_triggered = true;
			}
		}
	}
}
