using DarkTonic.MasterAudio;
using UnityEngine;

public class ButtonSoundOnClick : MonoBehaviour
{
	public enum ButtonSound
	{
		UIDefaultButton = 0,
		UIMapButton = 1,
		UICloseButton = 2,
		UIShopButton = 3,
		UIPauseButton = 4,
		UISlideButton = 5,
		UIUpgrade = 6,
		UIPlay = 7
	}

	public ButtonSound Sound;

	private void OnClick()
	{
		MasterAudio.PlaySoundAndForget(Sound.ToString());
	}
}
