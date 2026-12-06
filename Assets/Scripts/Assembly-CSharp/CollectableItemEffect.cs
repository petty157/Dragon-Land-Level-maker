using System;
using UnityEngine;

public class CollectableItemEffect : MonoBehaviour
{
	public delegate Vector3 OnCalculateDestPosition();

	private OnCalculateDestPosition _getDestPosition;

	private OnFinishAction _finishAction;

	public Camera Cam;

	public float ForwardCam = 19f;

	public float TimeToPlaceUI = 1.5f;

	public float RotationSpeed = 60f;

	private float XSizeHalved;

	private float YSizeHalved;

	private float fieldOfViewVertical;

	private float fieldOfViewHorizontal;

	private float _placeUICounter;

	private bool _finishAnimation;

	private void Start()
	{
		if (Cam == null)
		{
			Cam = Camera.main;
		}
		if (GUIMain.Instance.ItemsGenericVisualContainer != null)
		{
			GUIMain.Instance.ItemsGenericVisualContainer.CheckDestroyGameObject();
		}
		fieldOfViewVertical = Cam.fieldOfView * ((float)Math.PI / 180f);
		YSizeHalved = ForwardCam * Mathf.Tan(fieldOfViewVertical * 0.5f);
		fieldOfViewHorizontal = 2f * Mathf.Atan(Mathf.Tan(fieldOfViewVertical * 0.5f) * Cam.aspect);
		XSizeHalved = ForwardCam * Mathf.Tan(fieldOfViewHorizontal * 0.5f);
	}

	private void Update()
	{
		if (_finishAnimation)
		{
			return;
		}
		_placeUICounter += Time.deltaTime;
		Vector3 b = CalculateDestPosition(_getDestPosition());
		base.transform.position = Vector3.Lerp(base.transform.position, b, _placeUICounter / TimeToPlaceUI * (_placeUICounter / TimeToPlaceUI));
		float num = Mathf.Lerp(RotationSpeed * 100f, RotationSpeed, _placeUICounter / TimeToPlaceUI);
		base.transform.Rotate(Vector3.up, num * Time.deltaTime, Space.World);
		if (_placeUICounter > TimeToPlaceUI + 0.1f)
		{
			_finishAnimation = true;
			if (_finishAction != null)
			{
				_finishAction();
			}
		}
	}

	public void SetFinishAction(OnFinishAction onFinishAction)
	{
		_finishAction = onFinishAction;
	}

	public void SetPositionAction(OnCalculateDestPosition OnDestPosition)
	{
		_getDestPosition = OnDestPosition;
	}

	private Vector3 CalculateDestPosition(Vector3 viewportPos)
	{
		float num = (viewportPos.x - 0.5f) * XSizeHalved * 2f;
		float num2 = (viewportPos.y - 0.5f) * YSizeHalved * 2f;
		return Cam.transform.position + Cam.transform.forward * ForwardCam + Cam.transform.right * num + Cam.transform.up * num2;
	}
}
