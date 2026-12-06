using System.Collections.Generic;
using UnityEngine;

public class GoToPointBehavior : EnemyBehavior
{
	public GameObject PathToGo;

	public float Speed;

	public EnemyBehavior NextActiveBehavior;

	public List<EventDelegate> OnArriveDestination;

	private int _currentDest;

	private void Start()
	{
		NextActiveBehavior.enabled = false;
	}

	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		_currentDest = 0;
	}

	public override float GetSpeed()
	{
		return Speed;
	}

	public override bool ShouldPlaySurpriseAnimation()
	{
		return false;
	}

	private void FixedUpdate()
	{
		Vector3 position = PathToGo.transform.GetChild(_currentDest).transform.position;
		_movement = (position - base.transform.position).normalized * Speed;
		GetComponent<Rigidbody>().MovePosition(Vector3.MoveTowards(base.transform.position, position, Speed * Time.deltaTime));
		if (Vector3.Distance(base.transform.position, position) < 0.2f)
		{
			_currentDest++;
		}
		if (_currentDest >= PathToGo.transform.childCount)
		{
			EventDelegate.Execute(OnArriveDestination);
			_behaviorController.ActiveBehavior = NextActiveBehavior;
			Object.Destroy(this);
			_behaviorController.SetBehavior(BehaviorController.BehaviorState.Passive);
		}
	}
}
