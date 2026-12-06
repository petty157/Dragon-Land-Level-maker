using UnityEngine;

public class AnimatedSprite : MonoBehaviour
{
	public int NumberOfFrames;

	public float TimePerFrame;

	public int FramesPerRow;

	public Vector2 UVSize;

	private int _frameCounter;

	private bool _animationStarted;

	private float _frameTime;

	private void Start()
	{
		StartAnimation();
	}

	private void Update()
	{
		if (_animationStarted)
		{
			_frameTime += Time.deltaTime;
			if (_frameTime > TimePerFrame)
			{
				_frameCounter = (_frameCounter + 1) % NumberOfFrames;
				SetUVForFrame(_frameCounter);
				_frameTime = 0f;
			}
		}
	}

	public void StartAnimation()
	{
		_frameCounter = 0;
		_frameTime = 0f;
		_animationStarted = true;
		SetUVForFrame(0);
	}

	private void SetUVForFrame(int frame)
	{
		int num = _frameCounter % FramesPerRow;
		int num2 = _frameCounter / FramesPerRow;
		Rect uvRect = new Rect((float)num * UVSize.x, 1f - (float)(num2 + 1) * UVSize.y, UVSize.x, UVSize.y);
		GetComponent<UITexture>().uvRect = uvRect;
	}
}
