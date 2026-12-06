using DarkTonic.MasterAudio;
using UnityEngine;

public class ToggleSettingsButton : MonoBehaviour
{
	public bool isAudioSounds = true;

	private string _backgroundActive = "bg-toggle-on";

	private string _backgroundDisabled = "bg-toggle-off";

	private bool _isActive;

	public GameObject StartPoint;

	public GameObject EndPoint;

	public UISprite buttonToggle;

	public UILabel label;

	public UISprite BackgroundSprite;

	private void Awake()
	{
		if (isAudioSounds)
		{
			int isActive;
			if (PersistentAudioSettings.MixerVolume.HasValue)
			{
				float? mixerVolume = PersistentAudioSettings.MixerVolume;
				isActive = ((mixerVolume.HasValue && mixerVolume.Value > 0f) ? 1 : 0);
			}
			else
			{
				isActive = 1;
			}
			_isActive = (byte)isActive != 0;
		}
		else
		{
			int isActive2;
			if (PersistentAudioSettings.MusicVolume.HasValue)
			{
				float? musicVolume = PersistentAudioSettings.MusicVolume;
				isActive2 = ((musicVolume.HasValue && musicVolume.Value > 0f) ? 1 : 0);
			}
			else
			{
				isActive2 = 1;
			}
			_isActive = (byte)isActive2 != 0;
		}
		refreshState();
	}

	private void updateAudio()
	{
		if (isAudioSounds)
		{
			PersistentAudioSettings.MixerVolume = ((!_isActive) ? 0f : 1f);
		}
		else
		{
			PersistentAudioSettings.MusicVolume = ((!_isActive) ? 0f : 1f);
		}
	}

	public void onclick()
	{
		_isActive = !_isActive;
		updateAudio();
		refreshState();
	}

	private void refreshState()
	{
		label.alignment = (_isActive ? NGUIText.Alignment.Left : NGUIText.Alignment.Right);
		label.SetText((!_isActive) ? "OFF" : "ON");
		if (BackgroundSprite != null)
		{
			BackgroundSprite.spriteName = ((!_isActive) ? _backgroundDisabled : _backgroundActive);
		}
		buttonToggle.transform.localPosition = ((!_isActive) ? StartPoint.transform.localPosition : EndPoint.transform.localPosition);
	}
}
