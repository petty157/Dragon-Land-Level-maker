using System.Collections;
using SocialPoint.Utils;
using UnityEngine;

public class HttpConnectionManagerTimer : MonoBehaviour
{
	public void LoginAfter(float seconds)
	{
		StartCoroutine(WaitAndLogin(seconds));
	}

	private IEnumerator WaitAndLogin(float seconds)
	{
		yield return StartCoroutine(CoroutineUtils.WaitForRealSeconds(seconds));
		if (!HttpConnectionManager.Instance.IsLoggedIn)
		{
			HttpConnectionManager.Instance.Login();
		}
	}
}
