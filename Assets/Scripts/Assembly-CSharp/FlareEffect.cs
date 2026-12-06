using UnityEngine;

public class FlareEffect : MonoBehaviour
{
	private UISprite FlareTex;

	private bool _flareActive;

	private float _flareCounter;

	private float kFlareFadeTime = 0.2f;

	private void Start()
	{
		FlareTex = GetComponent<UISprite>();
		FlareTex.alpha = 0f;
	}

	private void Update()
	{
		if (_flareActive)
		{
			FlareTex.alpha = Mathf.Lerp(1f, 0f, _flareCounter / kFlareFadeTime);
			_flareCounter += Time.deltaTime;
			if (_flareCounter > kFlareFadeTime)
			{
				_flareActive = false;
			}
		}
	}

	public void Flare()
	{
		_flareActive = true;
		_flareCounter = 0f;
	}
}
