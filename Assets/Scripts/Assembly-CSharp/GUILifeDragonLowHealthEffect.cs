using UnityEngine;

public class GUILifeDragonLowHealthEffect : MonoBehaviour
{
	private const float TimeBetweenEffect = 1.5f;

	private const float EffectTime = 0.5f;

	private const float ScaleFactor = 1.3f;

	public UISprite HelathBarFrame;

	public UISprite HeathBarSprite;

	public UISprite DragonFrame;

	private float _hsbHGreen;

	private float _hsbHRed;

	private float _timeCounter;

	private void Start()
	{
		_hsbHGreen = HSBColor.FromColor(Color.green).h;
		_hsbHRed = HSBColor.FromColor(Color.red).h;
	}

	private void OnEnable()
	{
		_timeCounter = 0f;
	}

	private void OnDisable()
	{
		if (HelathBarFrame != null)
		{
			HelathBarFrame.transform.localScale = Vector3.one;
		}
		if (HeathBarSprite != null)
		{
			HeathBarSprite.color = Color.green;
		}
		if (DragonFrame != null)
		{
			DragonFrame.transform.localScale = Vector3.one;
			DragonFrame.color = Color.white;
		}
	}

	private void Update()
	{
		_timeCounter += Time.deltaTime;
		if (_timeCounter > 1.5f)
		{
			_timeCounter -= 1.5f;
		}
		if (_timeCounter < 0.5f)
		{
			float num = 0f;
			Color white = Color.white;
			float num2 = 1f;
			if (_timeCounter < 0.25f)
			{
				float t = _timeCounter / 0.25f;
				num = Mathf.Lerp(_hsbHGreen, _hsbHRed, t);
				white = Color.Lerp(Color.white, Color.red, t);
				num2 = Mathf.Lerp(1f, 1.3f, t);
			}
			else
			{
				float t2 = (_timeCounter - 0.25f) / 0.25f;
				num = Mathf.Lerp(_hsbHRed, _hsbHGreen, t2);
				white = Color.Lerp(Color.red, Color.white, t2);
				num2 = Mathf.Lerp(1.3f, 1f, t2);
			}
			HelathBarFrame.transform.localScale = Vector3.one * num2;
			DragonFrame.transform.localScale = Vector3.one * num2;
			HeathBarSprite.color = new HSBColor(num, 1f, 1f).ToColor();
			DragonFrame.color = white;
		}
		else
		{
			HelathBarFrame.transform.localScale = Vector3.one;
			DragonFrame.transform.localScale = Vector3.one;
			HeathBarSprite.color = Color.green;
			DragonFrame.color = Color.white;
		}
	}
}
