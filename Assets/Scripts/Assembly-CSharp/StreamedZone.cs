using System.Collections.Generic;
using UnityEngine;

public class StreamedZone : MonoBehaviour
{
	private Dictionary<StreamTrigger, bool> _ownerState = new Dictionary<StreamTrigger, bool>();

	public static void SetStreamZone(GameObject streamedZone, StreamTrigger owner, bool startActive)
	{
		StreamedZone streamedZone2 = streamedZone.GetComponent<StreamedZone>();
		if (streamedZone2 == null)
		{
			streamedZone2 = streamedZone.AddComponent<StreamedZone>();
		}
		if (!streamedZone2.IsOwnedBy(owner))
		{
			streamedZone2.SetOwner(owner, startActive);
		}
		streamedZone2.UpdateState();
	}

	public static void SetZoneEnabled(GameObject go, StreamTrigger owner, bool enabled)
	{
		StreamedZone component = go.GetComponent<StreamedZone>();
		if (component != null)
		{
			component.SetEnabled(owner, enabled);
			component.UpdateState();
		}
	}

	private bool IsOwnedBy(StreamTrigger streamTrigger)
	{
		foreach (StreamTrigger key in _ownerState.Keys)
		{
			if (key == streamTrigger)
			{
				return true;
			}
		}
		return false;
	}

	private void SetOwner(StreamTrigger streamTrigger, bool startActive)
	{
		_ownerState[streamTrigger] = startActive;
	}

	private void SetEnabled(StreamTrigger owner, bool enabled)
	{
		if (IsOwnedBy(owner))
		{
			_ownerState[owner] = enabled;
		}
	}

	private void UpdateState()
	{
		bool flag = false;
		foreach (bool value in _ownerState.Values)
		{
			flag = flag || value;
		}
		if (base.gameObject.activeSelf && !flag)
		{
			base.gameObject.SetActive(false);
		}
		else if (!base.gameObject.activeSelf && flag)
		{
			base.gameObject.SetActive(true);
		}
	}
}
