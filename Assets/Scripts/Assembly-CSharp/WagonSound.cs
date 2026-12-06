using DarkTonic.MasterAudio;
using UnityEngine;

[RequireComponent(typeof(PlatformDynamic))]
public class WagonSound : MonoBehaviour
{
	private PlatformDynamic _platform;

	private PlaySoundResult _psr;

	private bool _started;

	private void Start()
	{
		_platform = GetComponent<PlatformDynamic>();
	}

	private void Update()
	{
		if (!_started && _platform.GetCurrentIndexPath() > 0)
		{
			MasterAudio.PlaySoundAndForget("GPWagonStart");
			_psr = MasterAudio.PlaySound("GPWagonLoop");
			_started = true;
		}
		else if (_started && _platform.GetCurrentIndexPath() >= 2)
		{
			if (_psr != null)
			{
				_psr.ActingVariation.Stop();
				_psr = null;
			}
			Object.Destroy(this);
		}
	}
}
