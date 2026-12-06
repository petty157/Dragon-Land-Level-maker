using UnityEngine;

public class LazyComponent<T> where T : Component
{
	private T _cache;

	public T Value
	{
		get
		{
			if (_cache == null)
			{
				_cache = CreateInstance();
			}
			return _cache;
		}
	}

	protected virtual T CreateInstance()
	{
		return Object.FindObjectOfType<T>();
	}
}
