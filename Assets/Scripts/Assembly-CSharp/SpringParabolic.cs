using System;
using DarkTonic.MasterAudio;
using UnityEngine;

public class SpringParabolic : MonoBehaviour
{
	public SpringParabolicParams _params;

	private void OnTriggerEnter(Collider other)
	{
		DragonCharacterController component = other.GetComponent<DragonCharacterController>();
		if ((bool)component)
		{
			ParabolicMovement parabolicMovement = component.gameObject.AddComponent<ParabolicMovement>();
			parabolicMovement.StartMovement(_params);
			base.transform.parent.GetComponent<Animator>().SetTrigger("trampoline");
			MasterAudio.PlaySound3DAtVector3AndForget("GPElementSpring", base.transform.position);
		}
	}

	private void OnDrawGizmos()
	{
		if (_params != null && _params.Dest != null)
		{
			int num = 50;
			Gizmos.color = Color.black;
			Vector3 vector = base.transform.position;
			for (int i = 1; i <= num; i++)
			{
				Vector3 vector2 = Vector3.Lerp(base.transform.position, _params.Dest.transform.position, (float)i / (float)num);
				vector2.y += Mathf.Sin((float)Math.PI * ((float)i / (float)num)) * _params.Height;
				Gizmos.DrawLine(vector, vector2);
				vector = vector2;
			}
		}
	}
}
