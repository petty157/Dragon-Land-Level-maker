using System.Collections;
using SocialPoint.Utils;
using UnityEngine;

public class TutorialScreenPositionMentor : MonoBehaviour
{
	private const float kPunchScale = -0.1f;

	public UIWidget positionLeftMentor;

	public UIWidget positionRightMentor;

	public UIWidget positionCenterMentor;

	public UIWidget positionTextMentorLeft;

	public UIWidget positionTextMentorRight;

	public UISprite PicoLeft;

	public UISprite PicoRight;

	public UIWidget containerDragon;

	public UIWidget containerTextDragon;

	public void ReloadPositions(TutorialStepData step)
	{
		switch (step.TypePositionMentor)
		{
		case TutorialStepData.ETypePositionMentor.LEFT:
			PicoRight.gameObject.SetActive(false);
			PicoLeft.gameObject.SetActive(true);
			SetPositionContainer(positionLeftMentor, positionTextMentorRight);
			break;
		case TutorialStepData.ETypePositionMentor.CENTER:
			PicoRight.gameObject.SetActive(false);
			PicoRight.gameObject.SetActive(true);
			SetPositionContainer(positionCenterMentor, positionTextMentorLeft);
			break;
		case TutorialStepData.ETypePositionMentor.RIGHT:
			PicoRight.gameObject.SetActive(true);
			PicoLeft.gameObject.SetActive(false);
			SetPositionContainer(positionRightMentor, positionTextMentorLeft);
			break;
		}
		UIRoot root = GetRoot(base.transform);
		Vector3 vector = step.OffsetPositionMentor.x * (float)root.manualWidth * Vector3.right + step.OffsetPositionMentor.y * (float)root.manualHeight * Vector3.up;
		containerDragon.transform.localPosition += vector;
		iTween.PunchScale(containerDragon.gameObject, iTween.Hash("amount", new Vector3(-0.1f, -0.1f, 0f), "time", 1f, "ignoretimescale", true));
		containerTextDragon.gameObject.SetActive(false);
		StartCoroutine(ScaleText());
	}

	public UIRoot GetRoot(Transform t)
	{
		UIRoot component = t.GetComponent<UIRoot>();
		if ((bool)component)
		{
			return component;
		}
		return GetRoot(t.parent);
	}

	private IEnumerator ScaleText()
	{
		yield return StartCoroutine(CoroutineUtils.WaitForRealSeconds(0.2f));
		containerTextDragon.gameObject.SetActive(true);
		iTween.PunchScale(containerTextDragon.gameObject, iTween.Hash("amount", new Vector3(-0.1f, -0.1f, 0f), "time", 0.8f, "ignoretimescale", true));
	}

	private void SetPositionContainer(UIWidget positionContainerDragon, UIWidget positionContainerTextDragon)
	{
		containerDragon.transform.position = positionContainerDragon.transform.position;
		containerTextDragon.transform.position = positionContainerTextDragon.transform.position;
	}
}
