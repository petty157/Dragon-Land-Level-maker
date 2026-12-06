using UnityEngine;

public class BreakableBlock : MonoBehaviour
{
	protected bool _broken;

	protected Collider _collider;

	private BreakableWall _breakableWall;

	private void Start()
	{
		_collider = GetComponent<Collider>();
		if ((bool)base.transform.parent)
		{
			_breakableWall = base.transform.parent.GetComponent<BreakableWall>();
		}
		if ((bool)IGameController.IGCInstance)
		{
			IGameController.IGCInstance.AddBreakableBlock(this);
		}
	}

	private void OnEnable()
	{
		if ((bool)IGameController.IGCInstance)
		{
			IGameController.IGCInstance.AddBreakableBlock(this);
		}
	}

	private void OnDisable()
	{
		if ((bool)IGameController.IGCInstance)
		{
			IGameController.IGCInstance.RemoveBreakableBlock(this);
		}
	}

	public virtual void Break()
	{
		if (!_broken)
		{
			_broken = true;
			if (_breakableWall != null)
			{
				_breakableWall.BlockBreaks(this);
			}
			Object.Destroy(GetComponent<Renderer>());
			Object.Destroy(_collider);
			Object.Destroy(Object.Instantiate(Resources.Load("PFX breakable box"), base.transform.position, Quaternion.LookRotation(Vector3.up)), 5f);
			Object.Destroy(base.gameObject, 2f);
		}
	}
}
