using System.Collections.Generic;
using UnityEngine;

public class BreakableWall : MonoBehaviour
{
	private List<BreakableBlock> _blocks;

	private void Start()
	{
		_blocks = new List<BreakableBlock>();
		for (int i = 0; i < base.transform.childCount; i++)
		{
			BreakableBlock component = base.transform.GetChild(i).GetComponent<BreakableBlock>();
			if (component != null)
			{
				_blocks.Add(component);
			}
		}
	}

	public void BlockBreaks(BreakableBlock bb)
	{
		if (!_blocks.Contains(bb))
		{
			return;
		}
		for (int i = 0; i < _blocks.Count; i++)
		{
			if (_blocks[i] != null)
			{
				_blocks[i].Break();
			}
		}
	}
}
