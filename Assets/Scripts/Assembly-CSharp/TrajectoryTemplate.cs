using UnityEngine;

public class TrajectoryTemplate : ItemTemplate
{
	public float fSeparation;

	private GameObject goParent;

	private Transform goBegin;

	private Transform goEnd;

	private void initValues()
	{
		goBegin = base.transform.Find("Begin");
		goEnd = base.transform.Find("End");
	}

	private void OnDrawGizmos()
	{
		if (goBegin == null || goEnd == null)
		{
			initValues();
		}
		Gizmos.color = Color.green;
		Gizmos.DrawSphere(goBegin.position, 0.5f);
		Gizmos.color = Color.red;
		Gizmos.DrawSphere(goEnd.position, 0.5f);
		Gizmos.color = Color.yellow;
		Gizmos.DrawLine(goBegin.position, goEnd.position);
		PlaceElements(base.PlaceGizmo);
	}

	public void BuildObject()
	{
		if (goItem != null)
		{
			goParent = new GameObject("Line of items");
			goParent.transform.position = goBegin.position;
			PlaceElements(base.PlaceItem);
		}
	}

	private void PlaceElements(PlaceElement fPlaceElement)
	{
		Vector3 position = goBegin.position;
		Vector3 vector = new Vector3(goEnd.position.x - goBegin.position.x, goEnd.position.y - goBegin.position.y, goEnd.position.z - goBegin.position.z);
		vector.Normalize();
		int num = 200;
		int num2 = 0;
		if (!(fSeparation > 0f))
		{
			return;
		}
		do
		{
			if ((vector.x > 0f && position.x > goEnd.position.x) || (vector.x < 0f && position.x < goEnd.position.x) || (vector.y > 0f && position.y > goEnd.position.y) || (vector.y < 0f && position.y < goEnd.position.y) || (vector.z > 0f && position.z > goEnd.position.z) || (vector.z < 0f && position.z < goEnd.position.z))
			{
				return;
			}
			fPlaceElement(goParent, position);
			position.Set(position.x + fSeparation * vector.x, position.y + fSeparation * vector.y, position.z + fSeparation * vector.z);
			num2++;
		}
		while (num2 <= num);
		Debug.Log("Broken, too many");
	}
}
