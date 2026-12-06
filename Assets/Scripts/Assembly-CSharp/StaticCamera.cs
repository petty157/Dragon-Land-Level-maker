using UnityEngine;

public class StaticCamera : CameraDragonLand
{
	public void ConfigureParameters(Transform dummy)
	{
		base.transform.rotation = dummy.rotation;
		base.transform.position = dummy.position;
	}
}
