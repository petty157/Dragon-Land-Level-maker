using System.Collections;
using UnityEngine;

public class SplashScreenController : MonoBehaviour
{
	public GameObject whiteSplash;

	public GameObject splashDL;

	private void EnableStartScene()
	{
		splashDL.SetActive(true);
		StartCoroutine(OnDisableSplash());
	}

	private void Start()
	{
		EnableStartScene();
	}

	private IEnumerator OnDisableSplash()
	{
		yield return null;
		if (whiteSplash != null)
		{
			whiteSplash.SetActive(false);
		}
		// APK loads Resources "logo". Live build uses ResolutionScene Spine LogoAnimation instead;
		// the logo prefab is not present in this restore — skip rather than NRE.
		Object logo = Resources.Load("logo");
		if (logo != null)
		{
			Object.Instantiate(logo, Vector3.zero, Quaternion.identity);
		}
	}
}
