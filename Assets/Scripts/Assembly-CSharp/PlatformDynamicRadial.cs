using System;
using UnityEngine;

public class PlatformDynamicRadial : Platform
{
	public bool UpOrForward;

	public float Radius;

	public float StartDegrees;

	public float Speed = 1f;

	private Vector3 _center;

	private void Start()
	{
		PlatformDynamicRadialParameters componentInParent = base.transform.GetComponentInParent<PlatformDynamicRadialParameters>();
		if ((bool)componentInParent)
		{
			HaveTriggerAsigned = componentInParent.HaveTriggerAsigned;
			time = componentInParent.time;
			parentPath = componentInParent.ParentPath;
			PlayerCanPositioned = componentInParent.PlayerCanPositioned;
			UpOrForward = componentInParent.UpOrForward;
			Radius = componentInParent.Radius;
			StartDegrees = componentInParent.StartDegrees;
			Speed = componentInParent.Speed;
		}
		_center = base.transform.position;
		OnEnablePlatform();
	}

	private void OnEnable()
	{
		OnEnablePlatform();
	}

	private void FixedUpdate()
	{
		UpdateTime();
		OnMovementPlatform();
	}

	protected override void OnEnablePlatform()
	{
		base.OnEnablePlatform();
		_canMove = true;
	}

	protected override Vector3 GetMoveNewPosition(int pathIndex, float DeltaStartTime)
	{
		Vector3 center = _center;
		if (UpOrForward)
		{
			center += base.transform.right * Mathf.Sin(_fixedDeltaTime * Speed + StartDegrees * ((float)Math.PI / 180f)) * Radius;
			return center + base.transform.forward * Mathf.Cos(_fixedDeltaTime * Speed + StartDegrees * ((float)Math.PI / 180f)) * Radius;
		}
		center += base.transform.right * Mathf.Sin(_fixedDeltaTime * Speed + StartDegrees * ((float)Math.PI / 180f)) * Radius;
		return center + base.transform.up * Mathf.Cos(_fixedDeltaTime * Speed + StartDegrees * ((float)Math.PI / 180f)) * Radius;
	}

	private void OnDrawGizmosSelected()
	{
		for (int i = 0; i < 360; i += 10)
		{
			float f = (float)i * ((float)Math.PI / 180f);
			Vector3 position = base.transform.position;
			if (UpOrForward)
			{
				position += base.transform.right * Mathf.Sin(f) * Radius;
				position += base.transform.forward * Mathf.Cos(f) * Radius;
			}
			else
			{
				position += base.transform.right * Mathf.Sin(f) * Radius;
				position += base.transform.up * Mathf.Cos(f) * Radius;
			}
			Gizmos.DrawSphere(position, 0.2f);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			OnTriggerEnterPlatform(true, other);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			OnTriggerEnterPlatform(false, other);
		}
	}
}
