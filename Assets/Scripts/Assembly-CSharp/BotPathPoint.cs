using UnityEngine;

public class BotPathPoint : MonoBehaviour
{
	public enum BotAction
	{
		NONE = 0,
		JUMP = 1,
		DOUBLE_JUMP = 2,
		GLIDE = 3,
		JUMP_GLIDE = 4,
		DOUBLE_JUMP_GLIDE = 5
	}

	public float Radius = 0.3f;

	public bool TheFirst;

	public BotPathPoint NextPoint;

	public bool CollisionUp;

	public bool CollisionDown;

	public BotAction PathBotAction;

	public UnsafeMapElement UnsafeElement;

	public bool DissapearDragon;

	public bool CanThowCoins;

	private void OnDrawGizmos()
	{
		switch (PathBotAction)
		{
		case BotAction.JUMP:
			Gizmos.color = Color.black;
			break;
		case BotAction.DOUBLE_JUMP:
			Gizmos.color = Color.blue;
			break;
		case BotAction.GLIDE:
			Gizmos.color = Color.white;
			break;
		case BotAction.JUMP_GLIDE:
			Gizmos.color = Color.gray;
			break;
		case BotAction.DOUBLE_JUMP_GLIDE:
			Gizmos.color = Color.Lerp(Color.blue, Color.white, 0.5f);
			break;
		default:
			Gizmos.color = Color.green;
			break;
		}
		Gizmos.DrawSphere(base.transform.position, Radius);
		if ((bool)NextPoint)
		{
			Gizmos.color = Color.red;
			Gizmos.DrawLine(base.transform.position, NextPoint.transform.position);
		}
		if (CollisionUp)
		{
			Gizmos.DrawLine(base.transform.position + base.transform.forward * Radius, base.transform.position + base.transform.forward * Radius + Vector3.up * 100f);
			Gizmos.DrawLine(base.transform.position - base.transform.forward * Radius, base.transform.position - base.transform.forward * Radius + Vector3.up * 100f);
			Gizmos.DrawLine(base.transform.position + base.transform.right * Radius, base.transform.position + base.transform.right * Radius + Vector3.up * 100f);
			Gizmos.DrawLine(base.transform.position - base.transform.right * Radius, base.transform.position - base.transform.right * Radius + Vector3.up * 100f);
		}
		if (CollisionDown)
		{
			Gizmos.DrawLine(base.transform.position + base.transform.forward * Radius, base.transform.position + base.transform.forward * Radius - Vector3.up * 100f);
			Gizmos.DrawLine(base.transform.position - base.transform.forward * Radius, base.transform.position - base.transform.forward * Radius - Vector3.up * 100f);
			Gizmos.DrawLine(base.transform.position + base.transform.right * Radius, base.transform.position + base.transform.right * Radius - Vector3.up * 100f);
			Gizmos.DrawLine(base.transform.position - base.transform.right * Radius, base.transform.position - base.transform.right * Radius - Vector3.up * 100f);
		}
	}
}
