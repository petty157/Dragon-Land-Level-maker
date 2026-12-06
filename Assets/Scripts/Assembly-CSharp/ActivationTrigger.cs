using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivationTrigger : MonoBehaviour
{
	[Serializable]
	public class ActivationItemTrigger
	{
		public ActivationItem objectActivate;

		public float delayActivation;
	}

	private bool _firstEnter = true;

	public List<ActivationItemTrigger> ActivationItems;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && _firstEnter)
		{
			_firstEnter = false;
			for (int i = 0; i < ActivationItems.Count; i++)
			{
				StartCoroutine(OnActivation(ActivationItems[i].delayActivation, ActivationItems[i].objectActivate));
			}
		}
	}

	private IEnumerator OnActivation(float time, ActivationItem objectActivate)
	{
		yield return new WaitForSeconds(time);
		objectActivate.Activation = true;
	}
}
