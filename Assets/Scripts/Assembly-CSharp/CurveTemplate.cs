using UnityEngine;

public class CurveTemplate : ItemTemplate
{
	public int iNumObjects;

	private GameObject goParent;

	private Transform goBegin;

	private Transform goBeginDirection;

	private Transform goEnd;

	private Transform goEndDirection;

	private void initValues()
	{
		goBegin = base.transform.Find("Begin");
		goBeginDirection = goBegin.Find("Direction");
		goEnd = base.transform.Find("End");
		goEndDirection = goEnd.Find("Direction");
	}

	private void OnDrawGizmos()
	{
		if (goBegin == null || goEnd == null || goBeginDirection == null || goEndDirection == null)
		{
			initValues();
		}
		Gizmos.color = Color.green;
		Gizmos.DrawSphere(goBegin.position, 0.5f);
		Gizmos.DrawSphere(goBeginDirection.position, 0.25f);
		Gizmos.color = Color.red;
		Gizmos.DrawSphere(goEnd.position, 0.5f);
		Gizmos.DrawSphere(goEndDirection.position, 0.25f);
		Gizmos.color = Color.yellow;
		DrawCurve();
		PlaceElements(base.PlaceGizmo);
	}

	public void BuildObject()
	{
		if (goItem != null)
		{
			goParent = new GameObject("Curve of items");
			goParent.transform.position = goBegin.position;
			PlaceElements(base.PlaceItem);
		}
	}

	private void PlaceElements(PlaceElement fPlaceElement)
	{
		Vector3 position = goBegin.position;
		if (iNumObjects > 0)
		{
			float num = 0f;
			float num2 = 1f / (float)(iNumObjects - 1);
			for (int i = 0; i < iNumObjects; i++)
			{
				position = EvalBezier(goBegin.position, goBeginDirection.position, goEndDirection.position, goEnd.position, num);
				fPlaceElement(goParent, position);
				num += num2;
			}
		}
	}

	private void DrawCurve()
	{
		Vector3 vector = goBegin.position;
		for (float num = 0.05f; num < 1f; num += 0.05f)
		{
			Vector3 vector2 = EvalBezier(goBegin.position, goBeginDirection.position, goEndDirection.position, goEnd.position, num);
			Gizmos.DrawLine(vector, vector2);
			vector = vector2;
		}
		Gizmos.DrawLine(vector, goEnd.position);
	}

	private Vector3 EvalBezier(Vector3 v0, Vector3 v1, Vector3 v2, Vector3 v3, float t)
	{
		float num = Mathf.Pow(1f - t, 3f);
		float num2 = Mathf.Pow(1f - t, 2f);
		float num3 = Mathf.Pow(t, 2f);
		float num4 = Mathf.Pow(t, 3f);
		if (t < 0f)
		{
			t = 0f;
		}
		else if (t > 1f)
		{
			t = 1f;
		}
		return new Vector3(num * v0.x + 3f * num2 * t * v1.x + 3f * (1f - t) * num3 * v2.x + num4 * v3.x, num * v0.y + 3f * num2 * t * v1.y + 3f * (1f - t) * num3 * v2.y + num4 * v3.y, num * v0.z + 3f * num2 * t * v1.z + 3f * (1f - t) * num3 * v2.z + num4 * v3.z);
	}
}
