using System;
using UnityEngine;

public class RoamRandomPos : EventArgs
{
	public Vector3 Position { get; set; }

	public RoamRandomPos(Vector3 pos)
	{
		Position = pos;
	}
}
