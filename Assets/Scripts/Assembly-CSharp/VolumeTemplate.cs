using UnityEngine;

public class VolumeTemplate : ItemTemplate
{
	public float fSeparation;

	private GameObject goParent;

	private Transform goEnd;

	private void initValues()
	{
		goEnd = base.transform.Find("End");
	}

	private void OnDrawGizmos()
	{
		if (goEnd == null)
		{
			initValues();
		}
		Gizmos.color = Color.green;
		Gizmos.DrawSphere(base.transform.position, 0.5f);
		Gizmos.color = Color.red;
		Gizmos.DrawSphere(goEnd.position, 0.5f);
		Gizmos.color = Color.yellow;
		Vector3 center = (base.transform.position + goEnd.position) / 2f;
		Vector3 size = new Vector3(Mathf.Abs(goEnd.position.x - base.transform.position.x), Mathf.Abs(goEnd.position.y - base.transform.position.y), Mathf.Abs(goEnd.position.z - base.transform.position.z));
		Gizmos.DrawWireCube(center, size);
		PlaceElements(base.PlaceGizmo);
	}

	public void BuildObject()
	{
		if (goItem != null)
		{
			goParent = new GameObject("Volume of items");
			goParent.transform.position = base.transform.position;
			PlaceElements(base.PlaceItem);
		}
	}

	private void PlaceElements(PlaceElement fPlaceElement)
	{
		Vector3 vector = new Vector3(Mathf.Min(goEnd.position.x, base.transform.position.x), Mathf.Min(goEnd.position.y, base.transform.position.y), Mathf.Min(goEnd.position.z, base.transform.position.z));
		Vector3 vector2 = new Vector3(Mathf.Max(goEnd.position.x, base.transform.position.x), Mathf.Max(goEnd.position.y, base.transform.position.y), Mathf.Max(goEnd.position.z, base.transform.position.z));
		int num = 1000;
		int num2 = 0;
		if (!(fSeparation > 0f))
		{
			return;
		}
		Vector3 v = default(Vector3);
		v.x = vector.x;
		while (v.x <= vector2.x)
		{
			v.y = vector.y;
			while (v.y <= vector2.y)
			{
				v.z = vector.z;
				while (v.z <= vector2.z)
				{
					fPlaceElement(goParent, v);
					num2++;
					if (num2 > num)
					{
						Debug.Log("Broken, too many");
						break;
					}
					v.z += fSeparation;
				}
				v.y += fSeparation;
			}
			v.x += fSeparation;
		}
	}
}
