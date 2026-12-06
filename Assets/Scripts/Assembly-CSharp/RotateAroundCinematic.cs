using UnityEngine;

public class RotateAroundCinematic : MonoBehaviour
{
	public float Elasticity = 0.3f;

	public Transform Pivot;

	public Transform Orientation;

	public Transform Destination;

	public float HorizontalDeltaIncrement = 0.005f;

	private float _destDistanceToPivot;

	private bool _existCameraScroll;

	private void Start()
	{
		_destDistanceToPivot = Vector3.Distance(PrototypeHelper.HorizontalComponents(Destination.position), PrototypeHelper.HorizontalComponents(Pivot.position));
		_existCameraScroll = Camera.main.GetComponent<CameraRailAutomatic>() != null;
	}

	private bool CanRotateAround()
	{
		return !IGameController.IGCInstance.Is2DLevel && !_existCameraScroll;
	}

	private void FixedUpdate()
	{
		if (Destination == null || Pivot == null || Orientation == null)
		{
			return;
		}
		Vector3 vector = base.transform.position;
		if (((bool)GameController.instance && CanRotateAround()) || (bool)NetworkGameController.instance)
		{
			Vector3 vector2 = Destination.position - Pivot.position;
			vector2.y = 0f;
			Vector3 vector3 = base.transform.position - Pivot.position;
			vector3.y = 0f;
			float num = Vector3.Angle(vector2, vector3);
			if (num > 1f)
			{
				float num2 = ((!(Vector3.Cross(vector3, vector2).y > 0f)) ? (-1f) : 1f);
				float num3 = 1f;
				if (num < 30f)
				{
					num3 = num / 30f;
				}
				vector = RotatePointAround(base.transform.position, Pivot.position, Vector3.up, Mathf.Min(num, Elasticity * 30f * Time.fixedDeltaTime * num3 / 0.1f) * num2);
			}
		}
		Vector3 vector4 = PrototypeHelper.HorizontalComponents(Pivot.position) - PrototypeHelper.HorizontalComponents(vector);
		if (vector4.magnitude > _destDistanceToPivot)
		{
			vector += vector4 * HorizontalDeltaIncrement;
		}
		float y = vector.y;
		float y2 = Destination.position.y;
		vector.y = Mathf.Lerp(y, y2, Elasticity * Time.fixedDeltaTime * 2f);
		base.transform.position = vector;
		if (((bool)GameController.instance && CanRotateAround()) || (bool)NetworkGameController.instance)
		{
			base.transform.LookAt(Pivot.position + Vector3.up * 1.5f);
			return;
		}
		Vector3 normalized = (Pivot.position + Vector3.up * 1.5f - base.transform.position).normalized;
		Quaternion b = Quaternion.LookRotation(normalized);
		base.transform.rotation = Quaternion.Slerp(base.transform.rotation, b, Time.fixedDeltaTime * 1.5f);
	}

	private Vector3 RotatePointAround(Vector3 point, Vector3 center, Vector3 axis, float angle)
	{
		Quaternion quaternion = Quaternion.AngleAxis(angle, axis);
		Vector3 vector = point - center;
		vector = quaternion * vector;
		return center + vector;
	}
}
