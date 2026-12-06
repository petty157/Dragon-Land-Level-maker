using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class DynamicBoxColumn : DynamicBox
{
	public GameObject WoodenBox;

	public GameObject BlockedBox;

	private void Start()
	{
		WoodenBox.SetActive(true);
		BlockedBox.SetActive(false);
	}

	protected override IEnumerator OnDestroyBox()
	{
		yield return new WaitForSeconds(timeRebount);
		MasterAudio.PlaySoundAndForget("GPElementBoxBreak");
		MasterAudio.PlaySoundAndForget("EFSmoke");
		if (typeDestruction == BoxDestruction.BlockedBox)
		{
			if (BlockedBox != null)
			{
				BlockedBox.SetActive(true);
				Object.Destroy(Object.Instantiate(Resources.Load("Particle Kindling"), base.transform.parent.position, Quaternion.LookRotation(Vector3.up)), 3f);
			}
			if (WoodenBox != null)
			{
				WoodenBox.SetActive(false);
			}
			base.enabled = false;
		}
		else
		{
			if (IsStackEnemy())
			{
				StackableEnemy.DestroyElement(base.transform.parent.gameObject);
			}
			Object.Destroy(Object.Instantiate(Resources.Load("Particle box break"), base.transform.parent.position, Quaternion.LookRotation(Vector3.up)), 3f);
			Object.Destroy(base.transform.parent.gameObject);
		}
	}
}
