using System;
using UnityEngine;

public class EnemyMob : MonoBehaviour
{
	public DetectAction BehaviourDetectAction;

	[SerializeField]
	private AngryWalkerBehavior[] _enemyList;

	private bool _isMobFollowing;

	public event EventHandler<OnMobActionStart> EventMobActionStart;

	public event EventHandler<OnMobActionEnd> EventMobActionEnd;

	private void Start()
	{
		_enemyList = GetComponentsInChildren<AngryWalkerBehavior>(true);
	}

	private void LateUpdate()
	{
		if (!_isMobFollowing)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < _enemyList.Length; i++)
		{
			if (_enemyList[i] != null)
			{
				num2++;
				if (!_enemyList[i].IsFollowing)
				{
					num++;
				}
			}
		}
		if (num > 0 && num >= num2)
		{
			_isMobFollowing = false;
			this.EventMobActionEnd(this, new OnMobActionEnd());
		}
	}

	public void ChangeMobState(BehaviorController.BehaviorState state, ProxyPlayer _dragon)
	{
		_isMobFollowing = true;
		this.EventMobActionStart(this, new OnMobActionStart(state, _dragon));
	}

	public void OnValidate()
	{
	}
}
