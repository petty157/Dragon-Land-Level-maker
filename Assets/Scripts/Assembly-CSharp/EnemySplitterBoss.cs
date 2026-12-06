using UnityEngine;

public class EnemySplitterBoss : IEnemy
{
	public IEnemy BigDaddyPrefab;

	public IEnemy MediumDaddyPrefab;

	public IEnemy SmallDaddyPrefab;

	private IEnemy _bigDaddy;

	private IEnemy _mediumDaddy_1;

	private IEnemy _mediumDaddy_2;

	private IEnemy _smallDaddy_1_1;

	private IEnemy _smallDaddy_1_2;

	private IEnemy _smallDaddy_2_1;

	private IEnemy _smallDaddy_2_2;

	protected override void Awake()
	{
		_behaviorController = GetComponent<BehaviorController>();
	}

	protected override void Start()
	{
		base.Start();
		_bigDaddy = Object.Instantiate(BigDaddyPrefab, base.transform.position, base.transform.rotation) as IEnemy;
		_mediumDaddy_1 = Object.Instantiate(MediumDaddyPrefab, base.transform.position + base.transform.right * 3f, base.transform.rotation) as IEnemy;
		_mediumDaddy_2 = Object.Instantiate(MediumDaddyPrefab, base.transform.position - base.transform.right * 3f, base.transform.rotation) as IEnemy;
		_smallDaddy_1_1 = Object.Instantiate(SmallDaddyPrefab, base.transform.position + base.transform.right * 3f, base.transform.rotation) as IEnemy;
		_smallDaddy_1_2 = Object.Instantiate(SmallDaddyPrefab, base.transform.position - base.transform.right * 3f, base.transform.rotation) as IEnemy;
		_smallDaddy_2_1 = Object.Instantiate(SmallDaddyPrefab, base.transform.position + base.transform.right * 3f, base.transform.rotation) as IEnemy;
		_smallDaddy_2_2 = Object.Instantiate(SmallDaddyPrefab, base.transform.position - base.transform.right * 3f, base.transform.rotation) as IEnemy;
		_bigDaddy.name = BigDaddyPrefab.name;
		_mediumDaddy_1.name = MediumDaddyPrefab.name;
		_mediumDaddy_2.name = MediumDaddyPrefab.name;
		_smallDaddy_1_1.name = SmallDaddyPrefab.name;
		_smallDaddy_1_2.name = SmallDaddyPrefab.name;
		_smallDaddy_2_1.name = SmallDaddyPrefab.name;
		_smallDaddy_2_2.name = SmallDaddyPrefab.name;
		MaxHP = _bigDaddy.HP + _mediumDaddy_1.HP + _mediumDaddy_2.HP + _smallDaddy_1_1.HP + _smallDaddy_1_2.HP + _smallDaddy_2_1.HP + _smallDaddy_2_2.HP;
		HP = MaxHP;
		_bigDaddy.EventDeath += BigDaddyDies;
		_mediumDaddy_1.EventDeath += MediumDaddyOneDies;
		_mediumDaddy_2.EventDeath += MediumDaddyTwoDies;
		_bigDaddy.gameObject.SetActive(true);
		_mediumDaddy_1.gameObject.SetActive(false);
		_mediumDaddy_2.gameObject.SetActive(false);
		_smallDaddy_1_1.gameObject.SetActive(false);
		_smallDaddy_1_2.gameObject.SetActive(false);
		_smallDaddy_2_1.gameObject.SetActive(false);
		_smallDaddy_2_2.gameObject.SetActive(false);
		_bigDaddy.GetComponent<AngryWalkerJumperSplitterBehavior>().HorizontalPlaneY = base.transform.position.y;
		_mediumDaddy_1.GetComponent<AngryWalkerJumperSplitterBehavior>().HorizontalPlaneY = base.transform.position.y;
		_mediumDaddy_2.GetComponent<AngryWalkerJumperSplitterBehavior>().HorizontalPlaneY = base.transform.position.y;
		_smallDaddy_1_1.GetComponent<AngryWalkerJumperSplitterBehavior>().HorizontalPlaneY = base.transform.position.y;
		_smallDaddy_1_2.GetComponent<AngryWalkerJumperSplitterBehavior>().HorizontalPlaneY = base.transform.position.y;
		_smallDaddy_2_1.GetComponent<AngryWalkerJumperSplitterBehavior>().HorizontalPlaneY = base.transform.position.y;
		_smallDaddy_2_2.GetComponent<AngryWalkerJumperSplitterBehavior>().HorizontalPlaneY = base.transform.position.y;
	}

	protected override void OnEnable()
	{
		base.OnEnable();
	}

	protected override void OnDisable()
	{
		base.OnDisable();
	}

	protected override void Update()
	{
		base.Update();
		int num = 0;
		if ((bool)_bigDaddy)
		{
			num += _bigDaddy.HP;
		}
		if ((bool)_mediumDaddy_1)
		{
			num += _mediumDaddy_1.HP;
		}
		if ((bool)_mediumDaddy_2)
		{
			num += _mediumDaddy_2.HP;
		}
		if ((bool)_smallDaddy_1_1)
		{
			num += _smallDaddy_1_1.HP;
		}
		if ((bool)_smallDaddy_1_2)
		{
			num += _smallDaddy_1_2.HP;
		}
		if ((bool)_smallDaddy_2_1)
		{
			num += _smallDaddy_2_1.HP;
		}
		if ((bool)_smallDaddy_2_2)
		{
			num += _smallDaddy_2_2.HP;
		}
		HP = num;
		if (HP <= 0 && !_dead)
		{
			_killer = IGameController.IGCInstance.PlayerControllerProxyRef;
			if (_killer != null)
			{
				_killer.GetDragon().GetComponent<DragonCollisionController>().EnemyKilled(base.gameObject, Hit.PHYSIC, 0, GetEnemyType());
			}
			_dead = true;
			Death();
		}
	}

	protected override void Death()
	{
		base.Death();
		StartCoroutine(WaitAndRewardAndDestroy(3f));
	}

	public void ActivateBigDaddy()
	{
		_bigDaddy.SetAngry(IGameController.IGCInstance.PlayerControllerProxyRef);
		MaxHP = _bigDaddy.HP + _mediumDaddy_1.HP + _mediumDaddy_2.HP + _smallDaddy_1_1.HP + _smallDaddy_1_2.HP + _smallDaddy_2_1.HP + _smallDaddy_2_2.HP;
	}

	private void BigDaddyDies(object sender, HitInfo args)
	{
		_bigDaddy.EventDeath -= BigDaddyDies;
		_mediumDaddy_1.transform.position = PhysicsHelper.GetGroundCollision(_bigDaddy.transform.position);
		_mediumDaddy_2.transform.position = PhysicsHelper.GetGroundCollision(_bigDaddy.transform.position);
		_mediumDaddy_1.gameObject.SetActive(true);
		_mediumDaddy_2.gameObject.SetActive(true);
		_mediumDaddy_1.SetAngry(IGameController.IGCInstance.PlayerControllerProxyRef);
		_mediumDaddy_2.SetAngry(IGameController.IGCInstance.PlayerControllerProxyRef);
	}

	private void MediumDaddyOneDies(object sender, HitInfo args)
	{
		_mediumDaddy_1.EventDeath -= MediumDaddyOneDies;
		_smallDaddy_1_1.transform.position = PhysicsHelper.GetGroundCollision(_mediumDaddy_1.transform.position);
		_smallDaddy_1_2.transform.position = PhysicsHelper.GetGroundCollision(_mediumDaddy_1.transform.position);
		_smallDaddy_1_1.gameObject.SetActive(true);
		_smallDaddy_1_2.gameObject.SetActive(true);
		_smallDaddy_1_1.SetAngry(IGameController.IGCInstance.PlayerControllerProxyRef);
		_smallDaddy_1_2.SetAngry(IGameController.IGCInstance.PlayerControllerProxyRef);
	}

	private void MediumDaddyTwoDies(object sender, HitInfo args)
	{
		_mediumDaddy_2.EventDeath -= MediumDaddyTwoDies;
		_smallDaddy_2_1.transform.position = PhysicsHelper.GetGroundCollision(_mediumDaddy_2.transform.position);
		_smallDaddy_2_2.transform.position = PhysicsHelper.GetGroundCollision(_mediumDaddy_2.transform.position);
		_smallDaddy_2_1.gameObject.SetActive(true);
		_smallDaddy_2_2.gameObject.SetActive(true);
		_smallDaddy_2_1.SetAngry(IGameController.IGCInstance.PlayerControllerProxyRef);
		_smallDaddy_2_2.SetAngry(IGameController.IGCInstance.PlayerControllerProxyRef);
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.green;
		Gizmos.DrawSphere(base.transform.position, 0.5f);
	}
}
