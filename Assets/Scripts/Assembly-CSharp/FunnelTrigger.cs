using UnityEngine;

public class FunnelTrigger : MonoBehaviour
{
	private bool _trackingForwardAndBackward;

	private string _id;

	private void Start()
	{
		_id = base.gameObject.name;
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.tag == "Player")
		{
			Vector3 positionByFunner = base.transform.InverseTransformPoint(other.transform.position);
			if (_trackingForwardAndBackward)
			{
				CheckForwardAndBackward(positionByFunner);
			}
			else
			{
				CheckForward(positionByFunner);
			}
		}
	}

	private void CheckForward(Vector3 positionByFunner)
	{
		if (positionByFunner.z > 0f)
		{
			base.transform.GetComponentInParent<FunnelController>().CheckUpdateFunner(_id);
		}
	}

	private void CheckForwardAndBackward(Vector3 positionByFunner)
	{
		base.transform.GetComponentInParent<FunnelController>().CheckUpdateFunnerForwardAndBackward(base.gameObject, positionByFunner.z > 0f);
	}
}
