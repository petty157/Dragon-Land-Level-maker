using UnityEngine;

public class MoveObjectToPoint : MonoBehaviour
{
	private const float kTimeMovementArrow = 0.45f;

	private const float kDelayMovementArrow = 0f;

	public Vector3 offsetLocalPosition = Vector3.zero;

	public GameObject elementToPoint;

	private Vector3 _startPosition = Vector3.zero;

	private Vector3 _endPosition = Vector3.zero;

	private void Start()
	{
		RestartPosition();
		iTween.MoveTo(base.gameObject, iTween.Hash("position", _startPosition + _endPosition, "time", 0.45f, "easetype", iTween.EaseType.easeOutCubic, "oncomplete", "OnRestart", "oncompletetarget", base.gameObject));
	}

	private void RestartPosition()
	{
		float z = base.transform.position.z;
		base.transform.position = elementToPoint.transform.position;
		UIRoot uIRoot = PrototypeHelper.GetUIRoot(base.transform);
		base.transform.localPosition += Vector3.right * offsetLocalPosition.x * uIRoot.manualWidth + Vector3.up * offsetLocalPosition.y * uIRoot.manualHeight;
		Vector3 position = base.transform.position;
		position.z = z;
		base.transform.position = position;
		_startPosition = base.transform.position;
		_endPosition = Vector3.up * 0.025f + Vector3.right * 0.05f;
	}

	private void OnRestart()
	{
		iTween.MoveTo(base.gameObject, iTween.Hash("position", _startPosition, "time", 0.45f, "easetype", iTween.EaseType.linear, "oncomplete", "OnStart", "oncompletetarget", base.gameObject));
	}

	private void OnStart()
	{
		RestartPosition();
		iTween.MoveTo(base.gameObject, iTween.Hash("position", _startPosition + _endPosition, "time", 0.45f, "delay", 0f, "easetype", iTween.EaseType.easeOutCubic, "oncomplete", "OnRestart", "oncompletetarget", base.gameObject));
	}
}
