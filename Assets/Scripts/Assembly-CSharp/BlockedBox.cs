using UnityEngine;

public class BlockedBox : Box
{
	public Vector3 vectorOffsetRebount = Vector3.one;

	protected override void OnHit()
	{
		Init();
		iTween.ShakePosition(base.transform.parent.gameObject, iTween.Hash("amount", vectorOffsetRebount, "time", timeRebount, "isLocal", true, "oncomplete", "ResetHit", "oncompletetarget", base.gameObject));
		_hit = true;
	}

	private void ResetHit()
	{
		_hit = false;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && !_hit)
		{
			OnHit();
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			other.GetComponent<DragonCharacterController>().DragonMovementController.ImpactForceHeight(0f, true);
		}
	}
}
