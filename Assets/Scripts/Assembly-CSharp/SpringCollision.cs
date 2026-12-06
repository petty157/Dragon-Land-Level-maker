using System;
using UnityEngine;

public class SpringCollision : MonoBehaviour
{
	private Action<Collider> _callback;

	public void SetCallback(Action<Collider> callback)
	{
		_callback = callback;
	}

	private void OnTriggerEnter(Collider other)
	{
		if ((other.tag.Contains("Player") || other.tag == "Enemy") && _callback != null)
		{
			_callback(other);
		}
	}
}
