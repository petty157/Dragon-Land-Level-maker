using System;
using DarkTonic.MasterAudio;
using UnityEngine;

public class ButtonAction : MonoBehaviour
{
	public Renderer ground;

	public Action CallbackAction;

	private Material _renderMaterial;

	private void Start()
	{
		if (ground != null && ground.material != null)
		{
			_renderMaterial = ground.material;
			ReleaseButton();
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if ((other.CompareTag("Player") || other.CompareTag("Enemy")) && CallbackAction != null)
		{
			CallbackAction();
		}
	}

	public void PressButton()
	{
		MasterAudio.PlaySoundAndForget("GPEButtonSpikes");
		if (_renderMaterial != null)
		{
			_renderMaterial.mainTextureOffset = Vector2.right * 0.25f;
		}
	}

	public void ReleaseButton()
	{
		if (_renderMaterial != null)
		{
			_renderMaterial.mainTextureOffset = Vector2.zero;
		}
	}
}
