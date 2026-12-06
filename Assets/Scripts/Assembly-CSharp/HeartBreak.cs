using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class HeartBreak : MonoBehaviour
{
	private const float kFlareFadeOutTime = 0.2f;

	private Dictionary<UITexture, Vector3> _heartPieces;

	public UITexture HeartFlare;

	private float _fadeOutFlare = 5f;

	private void Start()
	{
		_heartPieces = new Dictionary<UITexture, Vector3>();
		foreach (Transform item in base.transform)
		{
			if (item.name.Contains("Piece") && (bool)item.GetComponent<UITexture>())
			{
				UITexture component = item.GetComponent<UITexture>();
				_heartPieces[component] = item.localPosition;
				component.alpha = 0f;
			}
		}
		HeartFlare.alpha = 0f;
	}

	private void Update()
	{
		if (_fadeOutFlare < 0.2f)
		{
			_fadeOutFlare += Time.fixedDeltaTime;
			HeartFlare.alpha = 1f - _fadeOutFlare / 0.2f;
		}
	}

	public IEnumerator BreakHeartIn(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		BreakHeart();
	}

	public void BreakHeart()
	{
		MasterAudio.PlaySoundAndForget("LVLHeartBreak");
		RestoreInitialPositions();
		foreach (Transform item in base.transform)
		{
			if (item.name.Contains("Piece") && (bool)item.GetComponent<UITexture>())
			{
				UITexture component = item.GetComponent<UITexture>();
				component.alpha = 1f;
				component.GetComponent<HeartBrakePiece>().Break();
			}
		}
		HeartFlare.alpha = 1f;
		_fadeOutFlare = 0f;
	}

	private void RestoreInitialPositions()
	{
		foreach (Transform item in base.transform)
		{
			if (item.name.Contains("Piece") && (bool)item.GetComponent<UITexture>())
			{
				item.localPosition = _heartPieces[item.GetComponent<UITexture>()];
			}
		}
	}
}
