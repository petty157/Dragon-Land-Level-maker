using System;
using System.Collections.Generic;
using UnityEngine;

public class SwitchGenericButtonTrigger : MonoBehaviour
{
	private List<GameObject> _charactersInside = new List<GameObject>();

	public Action CalbackEnter { get; set; }

	public Action CallbackRelease { get; set; }

	private void OnTriggerEnter(Collider other)
	{
		if ((other.CompareTag("Player") || other.CompareTag("Enemy")) && !_charactersInside.Contains(other.gameObject))
		{
			if (_charactersInside.Count == 0 && CalbackEnter != null)
			{
				CalbackEnter();
			}
			_charactersInside.Add(other.gameObject);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		ExitButton(other.gameObject);
	}

	private void ExitButton(GameObject other)
	{
		if (_charactersInside.Contains(other.gameObject))
		{
			_charactersInside.Remove(other.gameObject);
			if (_charactersInside.Count == 0 && CallbackRelease != null)
			{
				CallbackRelease();
			}
		}
	}

	public void CheckDeathEnemies(GameObject enemy)
	{
		ExitButton(enemy);
	}
}
