using UnityEngine;

public class ChangeResolution : MonoBehaviour
{
	public GameObject AnimationGO;

	public AudioSource AudioLogo;

	private void Awake()
	{
		int getScreenResolutionWidth = ScreenResolution.Instance.GetScreenResolutionWidth;
		if (getScreenResolutionWidth == Screen.width)
		{
			RenderData.SetResolutionScreen();
		}
		RenderData.SetTextureQuality();
		RenderData.SetupDistanceFieldVariants();
		DL_GraphicsPrefs.ApplyAll();
		Apk03SettingsRuntime.ApplyBootPrefs();
	}

	private void Start()
	{
		WaitForSecondsUpdate waitForSecondsUpdate = base.gameObject.AddComponent<WaitForSecondsUpdate>();
		waitForSecondsUpdate.MaxTime = 0.1f;
		waitForSecondsUpdate.Callback = AnimateLogo;
	}

	private void AnimateLogo()
	{
		if (AudioLogo != null)
		{
			AudioLogo.Play();
		}
		AnimationGO.gameObject.SetActive(true);
	}
}
