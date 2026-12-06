using UnityEngine;

public class AnimatedSpriteRotateDegrees : MonoBehaviour
{
	private float TimePerFrame = 0.05f;

	private float DegreesToRotate = 22.5f;

	private float _frameTime;

	private bool _animationStarted;

	private UIWidget _animatedSprite;

	private void OnEnable()
	{
		_animatedSprite = GetComponent<UIWidget>();
		_frameTime = 0f;
		if (_animatedSprite != null)
		{
			_animationStarted = true;
		}
	}

	private void Update()
	{
		if (_animationStarted)
		{
			_frameTime += Time.deltaTime;
			if (_frameTime > TimePerFrame)
			{
				_animatedSprite.transform.Rotate(Vector3.forward, 0f - DegreesToRotate);
				_frameTime = 0f;
			}
		}
	}
}
