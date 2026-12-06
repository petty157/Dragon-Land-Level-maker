using UnityEngine;

public class ActivationBaseItem : MonoBehaviour
{
	protected bool _isEnabled;

	public virtual void ActivateItem()
	{
		_isEnabled = true;
	}

	public virtual void DeactivateItem()
	{
		_isEnabled = false;
	}
}
