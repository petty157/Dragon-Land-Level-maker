using UnityEngine;

public class ArrowActivator : MonoBehaviour
{
	public GameObject ParentObject;

	private GameObject _arrow;

	private bool _activated;

	private void OnTriggerEnter(Collider other)
	{
		if (!_activated && other.gameObject.tag == "Player")
		{
			if (ParentObject == null)
			{
				Debug.LogError("Don't exist ParentObject in ArrowActivator!!!");
				return;
			}
			_activated = true;
			_arrow = Object.Instantiate(Resources.Load("Arrow")) as GameObject;
			_arrow.transform.position = ParentObject.transform.position + Vector3.up * 2f;
			TutorialArrow component = _arrow.GetComponent<TutorialArrow>();
			component.Highlight();
		}
	}
}
