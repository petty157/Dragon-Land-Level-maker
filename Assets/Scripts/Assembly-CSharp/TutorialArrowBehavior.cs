using System.Collections;
using UnityEngine;

public class TutorialArrowBehavior : MonoBehaviour
{
	public enum AnimType
	{
		Scale = 0,
		MoveLeft = 1,
		MoveRight = 2
	}

	public float Interval = 0.5f;

	public float AnimDuration = 0.2f;

	public bool pointJumpButton;

	public bool DoubleAnim;

	private Vector3 _initialPosition;

	public AnimType Animation;

	private void Start()
	{
		if (ScreenResolution.Instance.IsMobile)
		{
			base.transform.localScale = Vector3.one * 2f;
		}
		if (pointJumpButton)
		{
			if (ScreenResolution.Instance.IsMobile)
			{
				base.transform.localPosition = new Vector3(650f, -432f, 0f);
			}
			else if (ScreenResolution.Instance.IsTabletMini)
			{
				base.transform.localPosition = new Vector3(738f, -545f, 0f);
			}
			else
			{
				base.transform.localPosition = new Vector3(738f, -542f, 0f);
			}
		}
		_initialPosition = base.transform.position;
		switch (Animation)
		{
		case AnimType.Scale:
			StartCoroutine(StartAnimationScale());
			break;
		case AnimType.MoveLeft:
			StartCoroutine(StartAnimationMoveLeft());
			break;
		case AnimType.MoveRight:
			if (DoubleAnim)
			{
				StartCoroutine(StartAnimationMoveRightDouble());
			}
			else
			{
				StartCoroutine(StartAnimationMoveRight());
			}
			break;
		}
	}

	private IEnumerator StartAnimationScale()
	{
		yield return new WaitForSeconds(Interval);
		iTween.ScaleBy(base.gameObject, Vector3.one * 1.5f, AnimDuration / 2f);
		yield return new WaitForSeconds(AnimDuration / 2f);
		iTween.ScaleTo(base.gameObject, Vector3.one, AnimDuration / 2f);
		StartCoroutine(StartAnimationScale());
	}

	private IEnumerator StartAnimationMoveLeft()
	{
		yield return new WaitForSeconds(Interval);
		iTween.MoveBy(base.gameObject, base.transform.right * 0.2f, AnimDuration / 2f);
		yield return new WaitForSeconds(AnimDuration / 2f);
		iTween.MoveTo(base.gameObject, _initialPosition, AnimDuration / 2f);
		StartCoroutine(StartAnimationMoveLeft());
	}

	private IEnumerator StartAnimationMoveRight()
	{
		yield return new WaitForSeconds(Interval);
		iTween.MoveBy(base.gameObject, -base.transform.right * 0.2f, AnimDuration / 2f);
		yield return new WaitForSeconds(AnimDuration / 2f);
		iTween.MoveTo(base.gameObject, _initialPosition, AnimDuration / 2f);
		StartCoroutine(StartAnimationMoveRight());
	}

	private IEnumerator StartAnimationMoveRightDouble()
	{
		yield return new WaitForSeconds(Interval);
		iTween.MoveBy(base.gameObject, -base.transform.right * 0.2f, AnimDuration / 2f);
		yield return new WaitForSeconds(AnimDuration / 2f);
		iTween.MoveTo(base.gameObject, _initialPosition, AnimDuration / 2f);
		yield return new WaitForSeconds(AnimDuration / 2f);
		iTween.MoveBy(base.gameObject, -base.transform.right * 0.2f, AnimDuration / 2f);
		yield return new WaitForSeconds(AnimDuration / 2f);
		iTween.MoveTo(base.gameObject, _initialPosition, AnimDuration / 2f);
		StartCoroutine(StartAnimationMoveRightDouble());
	}
}
