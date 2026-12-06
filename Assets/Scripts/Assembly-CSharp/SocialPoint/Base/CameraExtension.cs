using System;
using UnityEngine;

namespace SocialPoint.Base
{
	public static class CameraExtension
	{
		private static Plane _groundPlane = new Plane(Vector3.up, Vector3.zero);

		public static Vector3 WorldPosFromScreenPos(this Camera camera, Vector2 screenPos)
		{
			Vector3 result = new Vector3(0f, 0f, 0f);
			Ray ray = camera.ScreenPointToRay(screenPos);
			float enter;
			if (_groundPlane.Raycast(ray, out enter))
			{
				return ray.GetPoint(enter);
			}
			return result;
		}

		public static Vector3 WorldPosFromScreenNormalized(this Camera camera, Vector2 screenPos)
		{
			float fieldOfView = camera.fieldOfView;
			float num = fieldOfView * ((float)Math.PI / 180f);
			float f = num * 0.5f;
			float num2 = Mathf.Tan(f);
			float num3 = (float)Screen.width / (float)Screen.height;
			float num4 = num2 * num3;
			Vector3 direction = camera.transform.forward.normalized + camera.transform.right.normalized * num4 * screenPos.x + camera.transform.up.normalized * num2 * screenPos.y;
			direction.Normalize();
			Vector3 result = new Vector3(0f, 0f, 0f);
			Ray ray = new Ray(camera.transform.position, direction);
			float enter;
			if (_groundPlane.Raycast(ray, out enter))
			{
				return ray.GetPoint(enter);
			}
			return result;
		}
	}
}
