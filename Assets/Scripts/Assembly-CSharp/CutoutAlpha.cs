using System.Collections;
using UnityEngine;

public class CutoutAlpha : MonoBehaviour
{
	private bool _cuttingOut;

	private float _alphaCutoff = 1f;

	private float _cooldownCounter;

	private float _cooldownTime;

	public FlareEffect Flare;

	public Texture FlameTex;

	public Texture FireballTex;

	private void Start()
	{
		Disappear();
	}

	private void Update()
	{
		if (_cuttingOut)
		{
			_cooldownCounter += Time.deltaTime;
			_alphaCutoff = Mathf.Lerp(1f, 0f, _cooldownCounter / _cooldownTime);
			GetComponent<UITexture>().drawCall.dynamicMaterial.SetFloat("_Cutoff", _alphaCutoff);
			if (_cooldownCounter > _cooldownTime)
			{
				_cuttingOut = false;
				Flare.Flare();
				Disappear();
			}
		}
	}

	public void SetShotFlames()
	{
		GetComponent<UITexture>().mainTexture = FlameTex;
	}

	public void SetShotFireball()
	{
		GetComponent<UITexture>().mainTexture = FireballTex;
	}

	public void StartCooldown(float seconds)
	{
		base.gameObject.SetActive(true);
		_cooldownTime = seconds;
		_cooldownCounter = 0f;
		_cuttingOut = true;
	}

	public void Disappear()
	{
		base.gameObject.SetActive(false);
	}

	private IEnumerator DisappearAfter(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		Disappear();
	}
}
