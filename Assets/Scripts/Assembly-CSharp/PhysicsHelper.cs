using UnityEngine;

public class PhysicsHelper
{
	public const string CharacterControllerHitLayer = "CharacterControllerHit";

	private const float kCollisionFrontDistance = 2f;

	private const float kRayCastHalfSize = 0.25f;

	private const float kRayCastSize = 0.5f;

	private const float kRayCastThreshold = 0.08f;

	private const float kMaxRayDistance = 50f;

	private const float RaycastGroundLength = 1f;

	public static int GetDefaultCollisionLayer()
	{
		int num = 0;
		num |= 1 << LayerMask.NameToLayer("Player");
		num |= 1 << LayerMask.NameToLayer("Enemy");
		num |= 1 << LayerMask.NameToLayer("Triggers");
		num |= 1 << LayerMask.NameToLayer("Obstacles");
		num |= 1 << LayerMask.NameToLayer("Projectile");
		num |= 1 << LayerMask.NameToLayer("PlayerTrigger");
		return ~num;
	}

	public static int GetDefaultGroundCollision()
	{
		int num = 0;
		num |= 1 << LayerMask.NameToLayer("Ground");
		num |= 1 << LayerMask.NameToLayer("Tree");
		return num | (1 << LayerMask.NameToLayer("Wall"));
	}

	public static int GetDefaultGroundAndPlatformCollision()
	{
		int num = 0;
		num |= 1 << LayerMask.NameToLayer("Ground");
		num |= 1 << LayerMask.NameToLayer("Tree");
		num |= 1 << LayerMask.NameToLayer("Wall");
		return num | (1 << LayerMask.NameToLayer("Platform"));
	}

	public static int GetTerrainCollision()
	{
		int num = 0;
		num |= 1 << LayerMask.NameToLayer("Ground");
		num |= 1 << LayerMask.NameToLayer("Tree");
		return num | (1 << LayerMask.NameToLayer("Wall"));
	}

	public static int GetWaterCollision()
	{
		int num = 0;
		return num | (1 << LayerMask.NameToLayer("Triggers"));
	}

	public static int GetTriggerCollision()
	{
		int num = 0;
		num |= 1 << LayerMask.NameToLayer("Triggers");
		return num | (1 << LayerMask.NameToLayer("PlayerTrigger"));
	}

	public static int GetDefaultPlatformCollision()
	{
		int num = 0;
		return num | (1 << LayerMask.NameToLayer("Platform"));
	}

	public static Vector3 GetGroundCollision(Vector3 pos)
	{
		RaycastHit hitInfo;
		if (Physics.Raycast(pos + Vector3.up * 0.25f, Vector3.down, out hitInfo, 30f, GetDefaultGroundCollision()))
		{
			return hitInfo.point;
		}
		return pos;
	}

	public static bool IsGroundCollision(Vector3 pos, float offset)
	{
		RaycastHit hitInfo;
		if (Physics.Raycast(pos + Vector3.up * 0.25f, Vector3.down, out hitInfo, offset, GetDefaultGroundCollision()))
		{
			return true;
		}
		return false;
	}

	public static Vector3 GetGroundCollision(Vector3 pos, Vector3 forward)
	{
		RaycastHit hitInfo;
		if (Physics.Raycast(pos + Vector3.up * 0.25f, forward, out hitInfo, 30f, GetDefaultGroundCollision()))
		{
			return hitInfo.point;
		}
		return pos;
	}

	public static Vector3 GetGroundCollision(Vector3 pos, float height, float offsetHeight = 0.25f)
	{
		RaycastHit hitInfo;
		if (Physics.Raycast(pos + Vector3.up * offsetHeight, Vector3.down, out hitInfo, height, GetDefaultGroundCollision()))
		{
			return hitInfo.point;
		}
		return pos;
	}

	public static bool IsAnyCollisionForward(Transform transform)
	{
		int defaultCollisionLayer = GetDefaultCollisionLayer();
		return Physics.Raycast(transform.position + Vector3.up * 0.5f, transform.forward, 2f, defaultCollisionLayer);
	}

	public static bool IsTriggerExplosion()
	{
		return true;
	}

	public static bool IsCollisionGround(Transform transform, out RaycastHit hit)
	{
		Debug.DrawRay(transform.position + transform.up * 0.25f, -transform.up * 0.5f, Color.green);
		return Physics.Raycast(transform.position + transform.up * 0.25f, -transform.up, out hit, 0.5f, GetDefaultCollisionLayer());
	}

	public static bool IsCollisionTerrain(Transform transform, out RaycastHit hit, float distance)
	{
		Debug.DrawRay(transform.position + transform.up * 0.25f, -transform.up * 0.5f, Color.green);
		return Physics.Raycast(transform.position + transform.up * 0.25f, -transform.up, out hit, distance, GetTerrainCollision());
	}

	public static bool IsCollisionWater(Transform transform, out RaycastHit hit, float distance)
	{
		Debug.DrawRay(transform.position + transform.up * 0.25f, -transform.up * 0.5f, Color.green);
		return Physics.Raycast(transform.position + transform.up * 0.25f, -transform.up, out hit, distance, GetWaterCollision());
	}

	public static bool IsCollisionTerrain(Transform transform, ref Vector3 hitPoint, float distance)
	{
		RaycastHit hit;
		if (IsCollisionTerrain(transform, out hit, distance))
		{
			hitPoint = hit.point;
			return true;
		}
		return false;
	}

	public static bool IsCollisionTerrain(Transform transform, float threshold = 0f)
	{
		float num = 0.8f;
		RaycastHit hit;
		if (transform.up.y >= num && IsCollisionTerrain(transform, out hit, 0.5f))
		{
			Vector3 vector = hit.point - transform.position;
			return !hit.collider.isTrigger && vector.sqrMagnitude < 0.09f + threshold;
		}
		return false;
	}

	public static bool IsCollisionWater(Transform transform, float threshold = 0f)
	{
		float num = 0.8f;
		RaycastHit hit;
		if (transform.up.y >= num && IsCollisionWater(transform, out hit, 0.5f))
		{
			Vector3 vector = hit.point - transform.position;
			return hit.collider.isTrigger && hit.collider.name.Contains("Water") && vector.sqrMagnitude < 0.09f + threshold;
		}
		return false;
	}

	public static bool IsCollisionGround(Transform transform, float threshold = 0f)
	{
		RaycastHit hit;
		if (IsCollisionGround(transform, out hit))
		{
			Vector3 vector = hit.point - transform.position;
			return !hit.collider.isTrigger && vector.sqrMagnitude < 0.09f + threshold;
		}
		return false;
	}

	public static bool IsCollisionGroundBomb(Transform transform, float threshold = 0f)
	{
		RaycastHit hit;
		if (IsCollisionGround(transform, out hit) && hit.collider.transform.forward.y > 0f)
		{
			Vector3 vector = hit.point - transform.position;
			return !hit.collider.isTrigger && vector.sqrMagnitude < 0.09f + threshold;
		}
		return false;
	}

	public static bool IsCollisionTrapGround(Transform transform)
	{
		RaycastHit hitInfo;
		bool flag = Physics.Raycast(transform.position + Vector3.up * 0.25f, Vector3.down, out hitInfo, 5f, GetCollisionTrapGround());
		return !flag || (flag && hitInfo.transform.gameObject.tag != "Traps");
	}

	public static int GetCollisionTrapGround()
	{
		int num = 0;
		num |= 1 << LayerMask.NameToLayer("Default");
		num |= 1 << LayerMask.NameToLayer("Ground");
		num |= 1 << LayerMask.NameToLayer("Projectile");
		num |= 1 << LayerMask.NameToLayer("Obstacles");
		return ~num;
	}

	public static bool GetClickAndGoHit(Ray clickRay, out RaycastHit hit)
	{
		int num = 0;
		num |= LayerMask.NameToLayer("Trigger");
		return Physics.Raycast(clickRay, out hit, 50f, ~num);
	}

	public static bool IsProjectileCollisioning(Collider other)
	{
		return other.CompareTag("Enemy") || other.CompareTag("Boxes") || other.gameObject.layer == LayerMask.NameToLayer("Wall");
	}

	public static bool IsProjectileFireballCollisioning(Collider other)
	{
		return other.gameObject.layer == LayerMask.NameToLayer("Ground");
	}

	public static bool IsProjectileImpacted(Vector3 forward, Transform transform, out RaycastHit hit)
	{
		return Physics.Raycast(transform.position - forward.normalized * 1.5f, forward.normalized, out hit, 10f);
	}

	public static bool ImpactBomb(Collider other)
	{
		return !other.isTrigger || other.CompareTag("Enemy") || other.CompareTag("Boxes");
	}

	public static bool GetCheckFreeWayCamera(GameObject Player, Vector3 desiredPosition, out RaycastHit hit)
	{
		DragonCharacterController component = Player.GetComponent<DragonCharacterController>();
		Vector3 direction = desiredPosition - component.center;
		int defaultCollisionLayer = GetDefaultCollisionLayer();
		return Physics.Raycast(component.center, direction, out hit, Vector3.Distance(component.center, desiredPosition), defaultCollisionLayer);
	}

	public static bool IsBlockedEnemy(Transform transform)
	{
		int layerMask = 1 << LayerMask.NameToLayer("Enemy");
		RaycastHit hitInfo;
		return Physics.SphereCast(transform.position, 2.5f, transform.forward, out hitInfo, 2.5f, layerMask) && transform.gameObject != hitInfo.collider.gameObject;
	}

	public static bool HaveTurnAroundBoss(Transform transform, float offset = 0.5f)
	{
		RaycastHit hitInfo;
		if (!Physics.Raycast(transform.position + transform.forward * offset + Vector3.up * 0.4f, -Vector3.up, out hitInfo, 1f, GetDefaultGroundCollision()))
		{
			return true;
		}
		return false;
	}

	public static bool HaveTurnAroundByWall(Transform transform, float offset = 0.5f)
	{
		RaycastHit hitInfo;
		if (Physics.Raycast(transform.position + Vector3.up * offset + transform.forward * 0.25f, transform.forward, out hitInfo, offset, GetDefaultGroundCollision()) && !hitInfo.collider.isTrigger)
		{
			return true;
		}
		return false;
	}

	public static bool HaveTurnAround(Transform transform, bool canFall, float offset = 0.5f)
	{
		RaycastHit hitInfo;
		if ((!Physics.Raycast(transform.position + transform.forward * offset + Vector3.up * 0.1f, -Vector3.up, out hitInfo, 0.3f) || hitInfo.collider.isTrigger) && !canFall)
		{
			return true;
		}
		RaycastHit hitInfo2;
		if (Physics.Raycast(transform.position + Vector3.up * offset + transform.forward * 0.25f, transform.forward, out hitInfo2, 0.3f) && !hitInfo2.collider.isTrigger && !hitInfo2.collider.tag.Contains("Player"))
		{
			return true;
		}
		return false;
	}

	public static bool HaveFail(Transform transform)
	{
		RaycastHit hitInfo;
		if (!Physics.Raycast(transform.position + Vector3.up * 0.05f, -Vector3.up, out hitInfo, 0.3f, GetDefaultGroundCollision()))
		{
			return true;
		}
		return false;
	}

	public static Vector3 DectectVolumeCamera(Vector3 position, Vector3 forward)
	{
		Vector3 result = Vector3.zero;
		int triggerCollision = GetTriggerCollision();
		RaycastHit[] array = Physics.RaycastAll(position, forward, 20f, triggerCollision);
		float num = 1000f;
		for (int i = 0; i < array.Length; i++)
		{
			if ((bool)array[i].collider.GetComponent<CameraFollowOnVolume>())
			{
				float num2 = Vector3.Distance(position, array[i].point);
				if (num2 < num)
				{
					num = num2;
					result = array[i].point;
				}
			}
		}
		return result;
	}

	public static Vector3 DectectVolumeRestoreCamera(Vector3 position, Vector3 forward)
	{
		Vector3 result = Vector3.zero;
		int triggerCollision = GetTriggerCollision();
		RaycastHit[] array = Physics.RaycastAll(position, forward, 20f, triggerCollision);
		float num = 1000f;
		for (int i = 0; i < array.Length; i++)
		{
			if ((bool)array[i].collider.GetComponent<CameraRestoreParametersForwardCamera>())
			{
				float num2 = Vector3.Distance(position, array[i].point);
				if (num2 < num)
				{
					num = num2;
					result = array[i].point;
				}
			}
		}
		return result;
	}

	public static bool DetectShadowPosition(Transform transform, out RaycastHit hit)
	{
		int layerMask = (1 << LayerMask.NameToLayer("Ground")) | (1 << LayerMask.NameToLayer("Platform"));
		return Physics.Raycast(transform.position + Vector3.up * 0.5f, Vector3.down, out hit, 30f, layerMask);
	}

	public static bool DectectGroundPosition(Transform transform, ref Vector3 position)
	{
		int layermask = (1 << LayerMask.NameToLayer("Ground")) | (1 << LayerMask.NameToLayer("Platform"));
		RaycastHit[] array = Physics.RaycastAll(transform.position, Vector3.down, 30f, layermask);
		float num = 1000f;
		for (int i = 0; i < array.Length; i++)
		{
			float num2 = Vector3.Distance(transform.position, array[i].point);
			if (num2 < num)
			{
				num = num2;
				position = array[i].point;
			}
		}
		return array.Length > 0;
	}

	public static bool CanApplyGravityForce(Transform transform)
	{
		return Physics.Raycast(transform.position, Vector3.down, 1f, GetDefaultGroundCollision());
	}

	public static bool IsCollisionInPlatform(Transform transform, float offsetRay, ref Vector3 hitPos)
	{
		RaycastHit hitInfo;
		bool flag = Physics.Raycast(transform.position + Vector3.up * offsetRay, Vector3.down, out hitInfo, offsetRay + 0.25f, GetDefaultPlatformCollision());
		if (flag)
		{
			hitPos = hitInfo.point;
		}
		return flag;
	}
}
