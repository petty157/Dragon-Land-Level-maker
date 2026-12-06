using UnityEngine;

public class HeartBrakePiece : MonoBehaviour
{
	public Vector2 BreakDirection;

	private float AnimationTime = 1f;

	private bool _fadeOut;

	private float _fadeCounter;

	private UITexture _tex;

	private void Start()
	{
		BreakDirection.Normalize();
		_tex = GetComponent<UITexture>();
	}

	private void Update()
	{
		if (_fadeOut && _fadeCounter < AnimationTime)
		{
			_tex.alpha = 1f - _fadeCounter / AnimationTime;
			_fadeCounter += Time.fixedDeltaTime;
		}
		else
		{
			_tex.alpha = 0f;
		}
	}

	public void Break()
	{
		Vector3 vector = BreakDirection * 0.3f;
		vector.z = 0f;
		iTween.MoveBy(base.gameObject, iTween.Hash("amount", vector, "time", AnimationTime, "easetype", "easeOutQuad"));
		_fadeCounter = 0f;
		_fadeOut = true;
	}
}
