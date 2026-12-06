using UnityEngine;

public class AnimatorTriggerEvent : MonoBehaviour
{
	public string TriggerName;

	private void Update()
	{
		Animator componentInChildren = GetComponentInChildren<Animator>();
		if ((bool)componentInChildren)
		{
			componentInChildren.SetTrigger(TriggerName);
			Object.Destroy(this);
		}
	}
}
