using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DebugSnapShotPanel : IDebugPanel
{
	private DebugSnapShotObjectPanel _snapShotTextures;

	private DebugSnapShotObjectPanel _snapShotMeshes;

	private DebugSnapShotObjectPanel _snapShotAudioClip;

	private DebugSnapShotObjectPanel _snapShotAnimationClip;

	private DebugSnapShotObjectPanel _snapShotShader;

	private DebugSnapShotObjectPanel _snapShotAnimator;

	private DebugSnapShotObjectPanel _snapShotAnimaton;

	private List<DebugButtonInfo> _buttons;

	public DebugSnapShotPanel(AdminPanel rootPanel, IDebugPanel parentPanel)
		: base(rootPanel, parentPanel)
	{
	}

	public override void Start()
	{
		_buttons = new List<DebugButtonInfo>();
		_buttons.Add(new DebugButtonInfo("Unload asset", Color.white, UnloadAsset));
		_buttons.Add(new DebugButtonInfo("SnapShot Texture", Color.white, SnapShot));
		_buttons.Add(new DebugButtonInfo("SnapShot Meshes", Color.white, SnapShot, 1));
		_buttons.Add(new DebugButtonInfo("SnapShot Audio clip", Color.white, SnapShot, 2));
		_buttons.Add(new DebugButtonInfo("SnapShot Animation clip", Color.white, SnapShot, 3));
		_buttons.Add(new DebugButtonInfo("SnapShot Shaders", Color.white, SnapShot, 4));
		_buttons.Add(new DebugButtonInfo("SnapShot Animator", Color.white, SnapShot, 5));
		_buttons.Add(new DebugButtonInfo("RSnapshot Animation", Color.white, SnapShot, 6));
	}

	public override void OnEnable()
	{
	}

	public override void OnDestroy()
	{
		if (_snapShotTextures != null)
		{
			_snapShotTextures.OnDestroy();
			_snapShotTextures = null;
		}
		if (_snapShotMeshes != null)
		{
			_snapShotMeshes.OnDestroy();
			_snapShotMeshes = null;
		}
		if (_snapShotAudioClip != null)
		{
			_snapShotAudioClip.OnDestroy();
			_snapShotAudioClip = null;
		}
		if (_snapShotAnimationClip != null)
		{
			_snapShotAnimationClip.OnDestroy();
			_snapShotAnimationClip = null;
		}
		if (_snapShotShader != null)
		{
			_snapShotShader.OnDestroy();
			_snapShotShader = null;
		}
		if (_snapShotAnimator != null)
		{
			_snapShotAnimator.OnDestroy();
		}
		if (_snapShotAnimaton != null)
		{
			_snapShotAnimaton.OnDestroy();
			_snapShotAnimaton = null;
		}
	}

	public override void OnDisable()
	{
		if (_snapShotTextures != null)
		{
			_snapShotTextures.OnDestroy();
			_snapShotTextures = null;
		}
		if (_snapShotMeshes != null)
		{
			_snapShotMeshes.OnDestroy();
			_snapShotMeshes = null;
		}
		if (_snapShotAudioClip != null)
		{
			_snapShotAudioClip.OnDestroy();
			_snapShotAudioClip = null;
		}
		if (_snapShotAnimationClip != null)
		{
			_snapShotAnimationClip.OnDestroy();
			_snapShotAnimationClip = null;
		}
		if (_snapShotShader != null)
		{
			_snapShotShader.OnDestroy();
			_snapShotShader = null;
		}
		if (_snapShotAnimator != null)
		{
			_snapShotAnimator.OnDestroy();
		}
		if (_snapShotAnimaton != null)
		{
			_snapShotAnimaton.OnDestroy();
			_snapShotAnimaton = null;
		}
	}

	public override void Update()
	{
	}

	public override void OnGUI()
	{
		IDebugPanel.OnGUIButtonList(_buttons, _rootPanel, _parentPanel);
	}

	private void UnloadAsset(DebugButtonInfo buttonInfo)
	{
		DownloadManager.Instance.UnloadHierarchy(SceneManager.GetActiveScene().name + ".assetBundle");
	}

	private void SnapShot(DebugButtonInfo buttonInfo)
	{
		switch (buttonInfo.IntParam)
		{
		case 0:
			_snapShotTextures = new DebugSnapShotObjectPanel(_rootPanel, this, typeof(Texture));
			_snapShotTextures.Start();
			_rootPanel.SetCurrentPanel(_snapShotTextures);
			break;
		case 1:
			_snapShotMeshes = new DebugSnapShotObjectPanel(_rootPanel, this, typeof(Mesh));
			_snapShotMeshes.Start();
			_rootPanel.SetCurrentPanel(_snapShotMeshes);
			break;
		case 2:
			_snapShotAudioClip = new DebugSnapShotObjectPanel(_rootPanel, this, typeof(AudioClip));
			_snapShotAudioClip.Start();
			_rootPanel.SetCurrentPanel(_snapShotAudioClip);
			break;
		case 3:
			_snapShotAnimationClip = new DebugSnapShotObjectPanel(_rootPanel, this, typeof(AnimationClip));
			_snapShotAnimationClip.Start();
			_rootPanel.SetCurrentPanel(_snapShotAnimationClip);
			break;
		case 4:
			_snapShotShader = new DebugSnapShotObjectPanel(_rootPanel, this, typeof(Shader));
			_snapShotShader.Start();
			_rootPanel.SetCurrentPanel(_snapShotShader);
			break;
		case 5:
			_snapShotAnimator = new DebugSnapShotObjectPanel(_rootPanel, this, typeof(Animator));
			_snapShotAnimator.Start();
			_rootPanel.SetCurrentPanel(_snapShotAnimator);
			break;
		case 6:
			_snapShotAnimaton = new DebugSnapShotObjectPanel(_rootPanel, this, typeof(Animation));
			_snapShotAnimaton.Start();
			_rootPanel.SetCurrentPanel(_snapShotAnimaton);
			break;
		}
	}
}
