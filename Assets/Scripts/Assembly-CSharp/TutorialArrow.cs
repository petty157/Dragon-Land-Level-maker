using System.Collections;
using UnityEngine;

public class TutorialArrow : MonoBehaviour
{
	public GameObject movingGameObject;

	public static TutorialArrow Instance;

	private int _highlightingIndex;

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		if (movingGameObject == null)
		{
			movingGameObject = base.gameObject;
		}
	}

	private void LateUpdate()
	{
		base.transform.LookAt(Camera.main.transform, Vector3.up);
	}

	public void Highlight()
	{
		StartCoroutine(HighlightRoutine(0.5f));
	}

	private IEnumerator HighlightRoutine(float delay)
	{
		int index = ++_highlightingIndex;
		yield return new WaitForSeconds(delay);
		if (index == _highlightingIndex)
		{
			iTween.Stop(movingGameObject);
			iTween.MoveBy(movingGameObject, iTween.Hash("amount", Vector3.forward, "time", 0.3f, "easetype", "easeOutQuad"));
			iTween.MoveBy(movingGameObject, iTween.Hash("amount", -Vector3.forward, "time", 0.3f, "delay", 0.3f, "easetype", "easeInQuad"));
			StartCoroutine(HighlightRoutine(0.65f));
		}
	}
}
