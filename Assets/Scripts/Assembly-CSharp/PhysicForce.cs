using System;
using UnityEngine;

[Serializable]
public class PhysicForce
{
	public Vector3 Force;

	public float AirDrag;

	public float GroundDrag;

	public PhysicForce()
	{
		Force = Vector3.zero;
		AirDrag = 1f;
		GroundDrag = 10f;
	}

	public PhysicForce(Vector3 force, float airDrag, float groundDrag)
	{
		Force = force;
		AirDrag = airDrag;
		GroundDrag = groundDrag;
	}

	public PhysicForce(PhysicForce pf)
	{
		Force = new Vector3(pf.Force.x, pf.Force.y, pf.Force.z);
		AirDrag = pf.AirDrag;
		GroundDrag = pf.GroundDrag;
	}
}
