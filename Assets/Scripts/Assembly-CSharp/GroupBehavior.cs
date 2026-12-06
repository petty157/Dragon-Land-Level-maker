using UnityEngine;

public class GroupBehavior : MonoBehaviour
{
	public bool BlindEnemies;

	protected IEnemy[] _group;

	protected bool _triggered;

	public virtual void Start()
	{
		_group = GetComponentsInChildren<IEnemy>();
		if (BlindEnemies)
		{
			for (int i = 0; i < _group.Length; i++)
			{
				_group[i].Blind = true;
			}
		}
	}

	public virtual void Update()
	{
	}

	public void PropagateStateAngry()
	{
		if (!_triggered)
		{
			_triggered = true;
			for (int i = 0; i < _group.Length; i++)
			{
				_group[i].Blind = false;
				_group[i].SetAngry(IGameController.IGCInstance.PlayerControllerProxyRef);
			}
		}
	}
}
