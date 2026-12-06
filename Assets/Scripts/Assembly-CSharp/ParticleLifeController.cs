using System.Collections;
using UnityEngine;

public class ParticleLifeController : MonoBehaviour
{
	private const float kScaleMin = 0.8f;

	private const float kScaleMax = 1.2f;

	private const float kTimeMin = 0f;

	private const float kTimeMax = 0.3f;

	private const float kMoveMin = 0.6f;

	private const float kMoveMax = 1.4f;

	private const float kScaleFactor = 2f;

	private float timePreparation = 0.3f;

	private float timeMove = 0.3f;

	private Vector3 initPos;

	private Vector3 endPos;

	private EventDelegate ed;

	private bool dragonStadiumType;

	private float timeMin;

	private float timeMax;

	private float moveMin;

	private float moveMax;

	private float _rotationFactor = 1f;

	private float _scaleFactor = 1f;

	private bool _rotating;

	public void Init(Vector3 basePos, Vector3 anEndPos, float aTimeReach, float aTimePrep, float aTimeMove)
	{
		endPos = anEndPos;
		timePreparation = aTimePrep;
		timeMove = aTimeMove;
		ed = new EventDelegate(delegate
		{
			OnReachPos();
		});
		TweenPosition tweenPosition = TweenPosition.Begin(base.gameObject, aTimeReach, base.transform.localPosition + basePos);
		tweenPosition.AddOnFinished(ed);
	}

	private void OnReachPos()
	{
		TweenPosition component = base.gameObject.GetComponent<TweenPosition>();
		if (component != null)
		{
			component.RemoveOnFinished(ed);
		}
		StartCoroutine(WaitAndMove());
	}

	private IEnumerator WaitAndMove()
	{
		yield return new WaitForSeconds(timePreparation);
		TweenPosition twp = TweenPosition.Begin(base.gameObject, timeMove, endPos);
		ed = new EventDelegate(delegate
		{
			OnReachEnd();
		});
		twp.AddOnFinished(ed);
	}

	private void OnReachEnd()
	{
		StartCoroutine(WaitAndKill());
	}

	private IEnumerator WaitAndKill()
	{
		yield return new WaitForSeconds(0.15f);
		NGUITools.Destroy(base.gameObject);
	}

	public void InitDragonStadiumType(Vector3 basePos, Vector3 anEndPos, float aTimeReach, float aTimePrep, float aTimeMove, bool rotating)
	{
		endPos = anEndPos;
		timePreparation = aTimePrep;
		timeMove = aTimeMove;
		initPos = basePos;
		dragonStadiumType = true;
		_rotating = rotating;
		timeMin = aTimePrep - 0.3f;
		timeMax = aTimePrep + 0.3f;
		moveMin = aTimeMove - 0.3f;
		moveMax = aTimeMove - 0.3f;
		SetStateAppear();
	}

	private void InitRotation()
	{
		if (_rotating)
		{
			base.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, Random.Range(0, 360)));
			_rotationFactor = Random.Range(0.5f, 2f);
			_rotationFactor *= ((!(Random.value > 0.5f)) ? 1 : (-1));
		}
	}

	private void SetStateAppear()
	{
		InitRotation();
		base.transform.position = base.transform.position + initPos;
		base.transform.localScale = Vector3.zero;
		iTween.ScaleTo(base.gameObject, iTween.Hash("scale", Vector3.one * Random.Range(2f / _scaleFactor * 0.8f, 2f / _scaleFactor * 1.2f), "time", Random.Range(timeMin, timeMax), "easetype", iTween.EaseType.easeInOutSine, "oncomplete", "SetMoving"));
	}

	private void SetMoving()
	{
		float num = Random.Range(moveMin, moveMax);
		iTween.MoveTo(base.gameObject, iTween.Hash("islocal", false, "position", endPos, "time", num, "easetype", iTween.EaseType.easeInOutSine, "oncomplete", "Destroy"));
		iTween.ScaleTo(base.gameObject, iTween.Hash("scale", Vector3.one * Random.Range(0.8f, 1.2f), "time", num, "easetype", iTween.EaseType.easeInOutSine));
	}

	private void Destroy()
	{
		Object.Destroy(base.gameObject);
	}

	private void Update()
	{
		if (dragonStadiumType && _rotating)
		{
			base.transform.Rotate(new Vector3(0f, 0f, Time.deltaTime * 270f * _rotationFactor));
		}
	}
}
