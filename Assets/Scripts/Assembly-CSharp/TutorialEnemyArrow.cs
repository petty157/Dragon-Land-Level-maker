using System.Collections;
using UnityEngine;

public class TutorialEnemyArrow : MonoBehaviour
{
	public static TutorialEnemyArrow Instance;

	private Vector3 _baseScale;

	private int _highlightingIndex;

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		_baseScale = base.transform.localScale;
		base.transform.localScale = Vector3.zero;
	}

	public void Highlight()
	{
		base.transform.localScale = _baseScale;
		StartCoroutine(HighlightRoutine(0.5f));
	}

	private IEnumerator HighlightRoutine(float delay)
	{
		int index = ++_highlightingIndex;
		yield return new WaitForSeconds(delay);
		if (index == _highlightingIndex)
		{
			iTween.Stop(base.gameObject);
			iTween.MoveBy(base.gameObject, iTween.Hash("amount", Vector3.forward, "time", 0.3f, "easetype", "easeOutQuad"));
			iTween.MoveBy(base.gameObject, iTween.Hash("amount", -Vector3.forward, "time", 0.3f, "delay", 0.3f, "easetype", "easeInQuad"));
			StartCoroutine(HighlightRoutine(0.65f));
		}
	}
}
