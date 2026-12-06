using UnityEngine;

[RequireComponent(typeof(UISprite))]
public class UIFlare : MonoBehaviour
{
	private UISprite _sprite;

	private float _disappearRatio = 0.1f;

	private bool _first;

	private void Start()
	{
		_sprite = GetComponent<UISprite>();
		_sprite.enabled = false;
		_sprite.alpha = 0f;
	}

	public void Show(float disappearRatio)
	{
		base.gameObject.SetActive(true);
		_disappearRatio = disappearRatio;
		_first = true;
		_sprite.enabled = true;
		_sprite.alpha = 1f;
	}

	private void Update()
	{
		if (_sprite.alpha > 0f)
		{
			if (_first)
			{
				_first = false;
			}
			else
			{
				_sprite.alpha = Mathf.Max(0f, _sprite.alpha - _disappearRatio);
			}
		}
	}
}
