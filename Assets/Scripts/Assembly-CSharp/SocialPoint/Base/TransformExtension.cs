using System;
using System.Linq;
using UnityEngine;

namespace SocialPoint.Base
{
	public static class TransformExtension
	{
		private static float kRadianToAngle = 180f / (float)Math.PI;

		public static void RotateYToDir(this Transform transform, Vector3 dir, float stepSize)
		{
			float yAngleToDir = transform.GetYAngleToDir(dir.normalized);
			transform.RotateY(yAngleToDir * stepSize);
		}

		public static void RotateYToPoint(this Transform transform, Vector3 point, float stepSize)
		{
			float yAngleToDir = transform.GetYAngleToDir((point - transform.position).normalized);
			transform.RotateY(yAngleToDir * stepSize);
		}

		public static void RotateY(this Transform transform, float deltaAngle)
		{
			Quaternion quaternion = Quaternion.AngleAxis(deltaAngle, new Vector3(0f, 1f, 0f));
			Quaternion rotation = transform.rotation * quaternion;
			transform.rotation = rotation;
		}

		public static float GetYAngleToPoint(this Transform transform, Vector3 point)
		{
			return transform.GetYAngleToDir((point - transform.position).normalized);
		}

		public static float GetYAngleToDir(this Transform transform, Vector3 dir)
		{
			dir.Normalize();
			float x = Vector3.Dot(dir, transform.forward.normalized);
			float y = Vector3.Dot(dir, transform.right.normalized);
			float num = Mathf.Atan2(y, x);
			return kRadianToAngle * num;
		}

		public static void ResetLocalTransform(this Transform transform)
		{
			transform.localScale = Vector3.one;
			transform.localEulerAngles = Vector3.zero;
			transform.localPosition = Vector3.zero;
		}

		public static Transform GetChildRecursive(this Transform trans, string name)
		{
			Component[] componentsInChildren = trans.GetComponentsInChildren(typeof(Transform), true);
			for (int i = 0; i < componentsInChildren.Count(); i++)
			{
				Transform transform = componentsInChildren[i] as Transform;
				if (transform.name == name)
				{
					return transform;
				}
			}
			return null;
		}

		public static bool IsPrefab(this Transform This)
		{
			GameObject gameObject = new GameObject();
			try
			{
				gameObject.transform.parent = This.parent;
				int siblingIndex = This.GetSiblingIndex();
				This.SetSiblingIndex(int.MaxValue);
				if (This.GetSiblingIndex() == 0)
				{
					return true;
				}
				This.SetSiblingIndex(siblingIndex);
				return false;
			}
			finally
			{
				UnityEngine.Object.DestroyImmediate(gameObject);
			}
		}
	}
}
