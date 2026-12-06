using System.Collections;
using UnityEngine;

public class DestroyAndEnable : MonoBehaviour
{
	private bool _firstEnter = true;

	public GameObject ObjectToDestroy;

	public GameObject ObjectToEnable;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && _firstEnter)
		{
			_firstEnter = false;
			Object.Destroy(ObjectToDestroy);
			StartCoroutine(OnEnableTutorial());
		}
	}

	private IEnumerator OnEnableTutorial()
	{
		yield return null;
		ObjectToEnable.gameObject.SetActive(true);
	}
}
