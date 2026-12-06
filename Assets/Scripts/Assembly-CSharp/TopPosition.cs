using UnityEngine;

public class TopPosition : MonoBehaviour
{
	public float FrontOffset;

	public float BackOffset;

	public float TopOffset;

	public float BottomOffset;

	public bool showGizmos = true;

	public Vector3 GetTopPosition()
	{
		return base.transform.position + base.transform.forward * FrontOffset * 0.5f + base.transform.up * TopOffset + base.transform.forward * BackOffset * 0.5f;
	}

	public Vector3 GetBottomPosition()
	{
		return base.transform.position + base.transform.forward * FrontOffset * 0.5f + base.transform.up * BottomOffset + base.transform.forward * BackOffset * 0.5f;
	}

	public Vector3 GetFrontPosition()
	{
		return base.transform.position + base.transform.up * TopOffset * 0.5f + base.transform.up * BottomOffset * 0.5f + base.transform.forward * FrontOffset;
	}

	public Vector3 GetBackPosition()
	{
		return base.transform.position + base.transform.up * TopOffset * 0.5f + base.transform.up * BottomOffset * 0.5f + base.transform.forward * BackOffset;
	}

	public Vector3 GetMiddlePosition()
	{
		return base.transform.position + base.transform.up * TopOffset * 0.5f + base.transform.up * BottomOffset * 0.5f + base.transform.forward * FrontOffset * 0.5f + base.transform.forward * BackOffset * 0.5f;
	}

	public Vector3 GetFrontOffset()
	{
		return base.transform.position - GetBottomPosition();
	}

	public Vector3 GetBottomOffset()
	{
		return base.transform.position - GetFrontPosition();
	}

	private void OnDrawGizmos()
	{
		if (showGizmos)
		{
			Gizmos.color = new Color(1f, 0f, 0f, 0.5f);
			Gizmos.DrawSphere(GetTopPosition(), 0.15f);
			Gizmos.color = new Color(0f, 0f, 1f, 0.5f);
			Gizmos.DrawSphere(GetBottomPosition(), 0.15f);
			Gizmos.color = new Color(0f, 1f, 0f, 0.5f);
			Gizmos.DrawSphere(GetFrontPosition(), 0.15f);
			Gizmos.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
			Gizmos.DrawSphere(GetBackPosition(), 0.15f);
			Gizmos.color = new Color(0f, 0.5f, 0.5f, 1f);
			Gizmos.DrawSphere(GetMiddlePosition(), 0.15f);
		}
	}
}
