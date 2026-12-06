using UnityEngine;

public class RowItemPosition : RowElementPosition
{
	[HideInInspector]
	public Box _box;

	public override void Init(StackableEnemy stackableEnemy, ElementValues follow, ElementValues current, ElementValues next, bool followBaseOrientation)
	{
		_box = current._gameObject.GetComponentInChildren<Box>();
		base.Init(stackableEnemy, follow, current, next, followBaseOrientation);
	}

	public override void SetFirstValues()
	{
		if (_box != null)
		{
			_box.EnableCanMoveOver(true);
		}
		base.SetFirstValues();
	}

	public override void SetMiddleValues()
	{
		if (_box != null)
		{
			_box.EnableCanMoveOver(true);
		}
		base.SetMiddleValues();
	}

	public override void SetLastValues()
	{
		if (_box != null)
		{
			_box.EnableCanMoveOver(true);
		}
		base.SetMiddleValues();
	}
}
