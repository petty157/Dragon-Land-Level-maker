using UnityEngine;

[RequireComponent(typeof(UITexture))]
[RequireComponent(typeof(SphereCollider))]
public class CircleButtonExtended : MonoBehaviour
{
	public GameObject Background;

	public float ButtonRadius;

	private bool _pressed;

	private float _sphereColliderRadius;

	private Color _baseColor = Color.white;

	private Color _colorTune = Color.white;

	private void Awake()
	{
		_sphereColliderRadius = GetComponent<SphereCollider>().radius;
	}

	public void OnButtonInteraction(bool isDown)
	{
		if (!_pressed && isDown)
		{
			FeedbackButtonPressed();
			ButtonTouchDown();
		}
		else if (_pressed && !isDown)
		{
			FeedbackButtonReleased();
		}
		_pressed = isDown;
	}

	public virtual void ButtonTouchDown()
	{
	}

	public bool isPressed()
	{
		return _pressed;
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawSphere(base.transform.position, ButtonRadius);
	}

	public void Enable()
	{
		GetComponent<SphereCollider>().radius = _sphereColliderRadius;
	}

	public void Disable()
	{
		GetComponent<SphereCollider>().radius = 0f;
	}

	public bool IsDisable()
	{
		return GetComponent<SphereCollider>().radius == 0f;
	}

	public void RefreshColor()
	{
		Color colorTune = _colorTune;
		Color backgroundColor = _baseColor * _colorTune;
		ChangeColor(colorTune, backgroundColor);
	}

	public void SetBaseColor(Color baseColor)
	{
		if (_baseColor != baseColor)
		{
			_baseColor = baseColor;
			RefreshColor();
		}
	}

	private void FeedbackButtonPressed()
	{
		_colorTune = new Color(0.5f, 0.5f, 0.5f);
		RefreshColor();
	}

	private void FeedbackButtonReleased()
	{
		_colorTune = Color.white;
		RefreshColor();
	}

	private void ChangeColor(Color iconColor, Color backgroundColor)
	{
		UITexture component = GetComponent<UITexture>();
		if (component != null)
		{
			component.color = iconColor;
		}
		UISprite component2 = GetComponent<UISprite>();
		if (component2 != null)
		{
			component2.color = iconColor;
		}
		if (Background != null)
		{
			Background.GetComponent<UISprite>().color = backgroundColor;
		}
	}

	public Vector3 GetButtonBounds()
	{
		return Background.GetComponent<UISprite>().CalculateBounds().size;
	}
}
