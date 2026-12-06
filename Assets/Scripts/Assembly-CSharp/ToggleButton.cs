using DarkTonic.MasterAudio;
using UnityEngine;

public class ToggleButton : MonoBehaviour
{
	public bool isAudioSounds = true;

	private string _backgroundActive = "bg-switch-enable";

	private string _backgroundDisabled = "bg-switch-disable";

	private bool _isActive;

	public GameObject StartPoint;

	public GameObject EndPoint;

	public UISprite buttonToggle;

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
		if (!_isActive)
		{
			base.transform.GetComponentInChildren<UISprite>().spriteName = _backgroundDisabled;
			buttonToggle.transform.position = EndPoint.transform.position;
		}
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
		base.transform.GetComponentInChildren<UISprite>().spriteName = ((!_isActive) ? _backgroundDisabled : _backgroundActive);
		Vector3 localPosition = ((!_isActive) ? EndPoint.transform.localPosition : StartPoint.transform.localPosition);
		buttonToggle.transform.localPosition = localPosition;
		updateAudio();
	}
}
