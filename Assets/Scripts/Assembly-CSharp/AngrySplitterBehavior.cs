public class AngrySplitterBehavior : EnemyBehavior
{
	private EnemySplitterBoss _eps;

	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		_eps = GetComponent<EnemySplitterBoss>();
		_eps.ActivateBigDaddy();
		GUIMain.Instance.ActivateBoss(_baseEnemy, "ic-enemy_wolkerfrog");
	}
}
