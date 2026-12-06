using UnityEngine;

public class TriggerEnableMessage : MonoBehaviour
{
	public string TidTextTrigger;

	private bool _enabled;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && GUIManager.instance != null && TidTextTrigger != string.Empty)
		{
			_enabled = true;
			GUIManager.instance.ShowInfoMessage(true, TidTextTrigger, Color.white);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player") && GUIManager.instance != null)
		{
			_enabled = false;
			GUIManager.instance.ShowInfoMessage(false, TidTextTrigger, Color.white);
		}
	}

	private void OnDisable()
	{
		if (GUIManager.instance != null && _enabled)
		{
			_enabled = false;
			GUIManager.instance.ShowInfoMessage(false, TidTextTrigger, Color.white);
		}
	}
}
