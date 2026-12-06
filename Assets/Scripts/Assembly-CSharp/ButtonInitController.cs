using UnityEngine;

public class ButtonInitController : MonoBehaviour
{
	public GameObject buttonEnabled;

	public GameObject buttonLocked;

	public void Reload(bool enabled)
	{
		UpdateButton(enabled);
	}

	private void UpdateButton(bool enabled)
	{
		GetComponent<Collider>().enabled = enabled;
		if (!enabled)
		{
			buttonLocked.SetActive(true);
			buttonEnabled.SetActive(false);
		}
		else
		{
			buttonLocked.SetActive(false);
			buttonEnabled.SetActive(true);
		}
	}
}
