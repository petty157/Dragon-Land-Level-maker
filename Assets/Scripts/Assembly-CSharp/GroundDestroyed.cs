using UnityEngine;

public class GroundDestroyed
{
	private bool _isDestroyed;

	private GameObject _ground;

	public bool IsDestroyed
	{
		get
		{
			return _isDestroyed;
		}
		set
		{
			_isDestroyed = value;
		}
	}

	public GroundDestroyed(GameObject ground)
	{
		_ground = ground;
	}

	public bool IsSameGameObject(GameObject ground)
	{
		return _ground == ground;
	}
}
