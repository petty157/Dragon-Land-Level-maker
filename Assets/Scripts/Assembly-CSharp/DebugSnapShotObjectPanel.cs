using System;
using UnityEngine;

public class DebugSnapShotObjectPanel : IDebugPanel
{
	private Shader[] _shaders;

	private Texture[] _ts;

	private Mesh[] _mesh;

	private AudioClip[] _audioClip;

	private AnimationClip[] _animationClip;

	private Animator[] _animator;

	private Animation[] _animation;

	private Material[] _materials;

	private UITexture[] _textures;

	private UISprite[] _sprite;

	private ParticleSystem[] _systemParticle;

	private Type _type;

	private int size;

	private bool _loadedSize;

	public DebugSnapShotObjectPanel(AdminPanel rootPanel, IDebugPanel parentPanel, Type type)
		: base(rootPanel, parentPanel)
	{
		_type = type;
	}

	public override void OnEnable()
	{
		if (_type.Equals(typeof(Shader)))
		{
			LoadShaders();
		}
		else if (_type.Equals(typeof(Texture)))
		{
			LoadTexture();
		}
		else if (_type.Equals(typeof(Mesh)))
		{
			LoadMesh();
		}
		else if (_type.Equals(typeof(AudioClip)))
		{
			LoadAudioClip();
		}
		else if (_type.Equals(typeof(AnimationClip)))
		{
			LoadAnimationClip();
		}
		else if (_type.Equals(typeof(Animator)))
		{
			LoadAnimator();
		}
		else if (_type.Equals(typeof(Animation)))
		{
			LoadAnimation();
		}
	}

	private void LoadMesh()
	{
		_mesh = Resources.FindObjectsOfTypeAll(typeof(Mesh)) as Mesh[];
		Array.Sort(_mesh, delegate(Mesh t1, Mesh t2)
		{
			int num = UnityEngine.Profiling.Profiler.GetRuntimeMemorySize(t1);
			int num2 = UnityEngine.Profiling.Profiler.GetRuntimeMemorySize(t2);
			if (num == 0)
			{
				num = t1.vertexCount;
			}
			if (num2 == 0)
			{
				num2 = t2.vertexCount;
			}
			if (num > num2)
			{
				return -1;
			}
			return (num != num2) ? 1 : 0;
		});
	}

	private void LoadAudioClip()
	{
		_audioClip = Resources.FindObjectsOfTypeAll(typeof(AudioClip)) as AudioClip[];
		Array.Sort(_audioClip, delegate(AudioClip t1, AudioClip t2)
		{
			int num = UnityEngine.Profiling.Profiler.GetRuntimeMemorySize(t1);
			int num2 = UnityEngine.Profiling.Profiler.GetRuntimeMemorySize(t2);
			if (num == 0)
			{
				num = (int)t1.length;
			}
			if (num2 == 0)
			{
				num2 = (int)t2.length;
			}
			if (num > num2)
			{
				return -1;
			}
			return (num != num2) ? 1 : 0;
		});
	}

	private void LoadAnimationClip()
	{
		_animationClip = Resources.FindObjectsOfTypeAll(typeof(AnimationClip)) as AnimationClip[];
		Array.Sort(_animationClip, delegate(AnimationClip t1, AnimationClip t2)
		{
			int num = UnityEngine.Profiling.Profiler.GetRuntimeMemorySize(t1);
			int num2 = UnityEngine.Profiling.Profiler.GetRuntimeMemorySize(t2);
			if (num == 0)
			{
				num = (int)t1.length;
			}
			if (num2 == 0)
			{
				num2 = (int)t2.length;
			}
			if (num > num2)
			{
				return -1;
			}
			return (num != num2) ? 1 : 0;
		});
	}

	private void LoadShaders()
	{
		_shaders = Resources.FindObjectsOfTypeAll(typeof(Shader)) as Shader[];
		_materials = UnityEngine.Object.FindObjectsOfType<Material>();
		_textures = UnityEngine.Object.FindObjectsOfType<UITexture>();
		_sprite = UnityEngine.Object.FindObjectsOfType<UISprite>();
		_systemParticle = UnityEngine.Object.FindObjectsOfType<ParticleSystem>();
		Array.Sort(_shaders, delegate(Shader t1, Shader t2)
		{
			int runtimeMemorySize = UnityEngine.Profiling.Profiler.GetRuntimeMemorySize(t1);
			int runtimeMemorySize2 = UnityEngine.Profiling.Profiler.GetRuntimeMemorySize(t2);
			if (runtimeMemorySize > runtimeMemorySize2)
			{
				return -1;
			}
			return (runtimeMemorySize != runtimeMemorySize2) ? 1 : 0;
		});
	}

	private void LoadAnimator()
	{
		_animator = Resources.FindObjectsOfTypeAll(typeof(Animator)) as Animator[];
		Array.Sort(_animator, delegate(Animator t1, Animator t2)
		{
			int runtimeMemorySize = UnityEngine.Profiling.Profiler.GetRuntimeMemorySize(t1);
			int runtimeMemorySize2 = UnityEngine.Profiling.Profiler.GetRuntimeMemorySize(t2);
			if (runtimeMemorySize > runtimeMemorySize2)
			{
				return -1;
			}
			return (runtimeMemorySize != runtimeMemorySize2) ? 1 : 0;
		});
	}

	private void LoadAnimation()
	{
		_animation = Resources.FindObjectsOfTypeAll(typeof(Animation)) as Animation[];
		Array.Sort(_animation, delegate(Animation t1, Animation t2)
		{
			int num = UnityEngine.Profiling.Profiler.GetRuntimeMemorySize(t1);
			int num2 = UnityEngine.Profiling.Profiler.GetRuntimeMemorySize(t2);
			if (num == 0)
			{
				num = (int)t1.clip.length;
			}
			if (num2 == 0)
			{
				num2 = (int)t2.clip.length;
			}
			if (num > num2)
			{
				return -1;
			}
			return (num != num2) ? 1 : 0;
		});
	}

	private void LoadTexture()
	{
		_ts = Resources.FindObjectsOfTypeAll(typeof(Texture)) as Texture[];
		Array.Sort(_ts, delegate(Texture t1, Texture t2)
		{
			int num = UnityEngine.Profiling.Profiler.GetRuntimeMemorySize(t1);
			int num2 = UnityEngine.Profiling.Profiler.GetRuntimeMemorySize(t2);
			if (num == 0)
			{
				num = t1.width * t1.height;
			}
			if (num2 == 0)
			{
				num2 = t2.width * t2.height;
			}
			if (num > num2)
			{
				return -1;
			}
			return (num != num2) ? 1 : 0;
		});
	}

	public override void Start()
	{
	}

	public override void OnDestroy()
	{
		_shaders = null;
		_ts = null;
		_mesh = null;
		_audioClip = null;
		_animationClip = null;
		_animator = null;
		_animation = null;
		_materials = null;
		_textures = null;
		_sprite = null;
		_systemParticle = null;
		_loadedSize = false;
		size = 0;
	}

	public override void OnDisable()
	{
		_shaders = null;
		_ts = null;
		_mesh = null;
		_audioClip = null;
		_animationClip = null;
		_animator = null;
		_animation = null;
		_materials = null;
		_textures = null;
		_sprite = null;
		_systemParticle = null;
		_loadedSize = false;
		size = 0;
	}

	public override void Update()
	{
	}

	public override void OnGUI()
	{
		if (_type.Equals(typeof(Shader)))
		{
			DrawInfoShaders();
		}
		else if (_type.Equals(typeof(Texture)))
		{
			DrawInfoTextures();
		}
		else if (_type.Equals(typeof(Mesh)))
		{
			DrawInfoMeshes();
		}
		else if (_type.Equals(typeof(AudioClip)))
		{
			DrawInfoAudioClip();
		}
		else if (_type.Equals(typeof(AnimationClip)))
		{
			DrawInfoAnimationClip();
		}
		else if (_type.Equals(typeof(Animator)))
		{
			DrawInfoAnimator();
		}
		else if (_type.Equals(typeof(Animation)))
		{
			DrawInfoAnimation();
		}
	}

	private void DrawInfoShaders()
	{
		GUILayout.BeginHorizontal();
		GUILayout.Label("Shaders information!");
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label("Total size -> " + GetSize(size).ToString());
		GUILayout.EndHorizontal();
		Shader[] shaders = _shaders;
		foreach (Shader shader in shaders)
		{
			if (!(shader != null))
			{
				continue;
			}
			int runtimeMemorySize = UnityEngine.Profiling.Profiler.GetRuntimeMemorySize(shader);
			GUILayout.BeginHorizontal();
			GUILayout.Label(("Shader -> " + shader.name + " size -> " + GetSize(runtimeMemorySize)).ToString());
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Label("Materials container shader :");
			GUILayout.EndHorizontal();
			if (!_loadedSize)
			{
				size += runtimeMemorySize;
			}
			Material[] materials = _materials;
			foreach (Material material in materials)
			{
				if (material != null && material.shader == shader)
				{
					GUILayout.BeginHorizontal();
					GUILayout.Label("Material -> " + material.name);
					GUILayout.EndHorizontal();
				}
			}
			UISprite[] sprite = _sprite;
			foreach (UISprite uISprite in sprite)
			{
				if (uISprite != null && uISprite.shader == shader)
				{
					GUILayout.BeginHorizontal();
					GUILayout.Label("Sprite -> " + uISprite.name);
					GUILayout.EndHorizontal();
				}
			}
			UITexture[] textures = _textures;
			foreach (UITexture uITexture in textures)
			{
				if (uITexture != null && uITexture.shader == shader)
				{
					GUILayout.BeginHorizontal();
					GUILayout.Label("Texture -> " + uITexture.name);
					GUILayout.EndHorizontal();
				}
			}
			ParticleSystem[] systemParticle = _systemParticle;
			foreach (ParticleSystem particleSystem in systemParticle)
			{
				if (particleSystem != null && (bool)particleSystem.GetComponent<Renderer>() && particleSystem.GetComponent<Renderer>().material != null && particleSystem.GetComponent<Renderer>().material.shader == shader)
				{
					GUILayout.BeginHorizontal();
					GUILayout.Label("Particle -> " + particleSystem.name);
					GUILayout.EndHorizontal();
				}
			}
		}
		_loadedSize = true;
	}

	private void DrawInfoTextures()
	{
		GUILayout.BeginHorizontal();
		GUILayout.Label("Textures information!");
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label("Total size -> " + GetSize(size).ToString());
		GUILayout.EndHorizontal();
		Texture[] ts = _ts;
		foreach (Texture texture in ts)
		{
			GUILayout.BeginHorizontal();
			if (texture is Texture2D)
			{
				Texture2D texture2D = texture as Texture2D;
				if (texture2D != null)
				{
					int num = UnityEngine.Profiling.Profiler.GetRuntimeMemorySize(texture2D);
					if (num == 0)
					{
						num = texture2D.width * texture2D.height;
					}
					if (!_loadedSize)
					{
						size += num;
					}
					GUILayout.Label(("Texture -> " + texture2D.name + " size " + GetSize(num)).ToString() + " width : " + texture2D.width + "xheight :" + texture2D.height);
				}
			}
			else if (texture is Texture3D)
			{
				Texture3D texture3D = texture as Texture3D;
				if (texture3D != null)
				{
					int num2 = UnityEngine.Profiling.Profiler.GetRuntimeMemorySize(texture3D);
					if (num2 == 0)
					{
						num2 = texture3D.width * texture3D.height;
					}
					if (!_loadedSize)
					{
						size += num2;
					}
					GUILayout.Label(("Texture -> " + texture3D.name + " size " + GetSize(num2)).ToString() + " width : " + texture3D.width + "xheight :" + texture3D.height);
				}
			}
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			GUILayout.Box(texture, GUILayout.Width(128f), GUILayout.Height(128f));
			GUILayout.EndHorizontal();
		}
		_loadedSize = true;
	}

	private void DrawInfoMeshes()
	{
		GUILayout.BeginHorizontal();
		GUILayout.Label("Meshes information!");
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label("Total size -> " + GetSize(size).ToString());
		GUILayout.EndHorizontal();
		Mesh[] mesh = _mesh;
		foreach (Mesh mesh2 in mesh)
		{
			GUILayout.BeginHorizontal();
			if (mesh2 != null)
			{
				int num = UnityEngine.Profiling.Profiler.GetRuntimeMemorySize(mesh2);
				if (num == 0)
				{
					num = mesh2.vertexCount;
				}
				if (!_loadedSize)
				{
					size += num;
				}
				GUILayout.Label(("Mesh -> " + mesh2.name + " size -> " + GetSize(num)).ToString());
			}
			GUILayout.EndHorizontal();
		}
		_loadedSize = true;
	}

	private void DrawInfoAudioClip()
	{
		GUILayout.BeginHorizontal();
		GUILayout.Label("Audio clip information!");
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label("Total size -> " + GetSize(size).ToString());
		GUILayout.EndHorizontal();
		AudioClip[] audioClip = _audioClip;
		foreach (AudioClip audioClip2 in audioClip)
		{
			GUILayout.BeginHorizontal();
			if (audioClip2 != null)
			{
				int num = UnityEngine.Profiling.Profiler.GetRuntimeMemorySize(audioClip2);
				if (num == 0)
				{
					num = (int)audioClip2.length;
				}
				if (!_loadedSize)
				{
					size += num;
				}
				GUILayout.Label(("Audio clip -> " + audioClip2.name + " size -> " + GetSize(num)).ToString());
			}
			GUILayout.EndHorizontal();
		}
		_loadedSize = true;
	}

	private void DrawInfoAnimationClip()
	{
		GUILayout.BeginHorizontal();
		GUILayout.Label("Animation clip information!");
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label("Total size -> " + GetSize(size).ToString());
		GUILayout.EndHorizontal();
		AnimationClip[] animationClip = _animationClip;
		foreach (AnimationClip animationClip2 in animationClip)
		{
			GUILayout.BeginHorizontal();
			if (animationClip2 != null)
			{
				int num = UnityEngine.Profiling.Profiler.GetRuntimeMemorySize(animationClip2);
				if (num == 0)
				{
					num = (int)animationClip2.length;
				}
				if (!_loadedSize)
				{
					size += num;
				}
				GUILayout.Label(("Animation clip -> " + animationClip2.name + " size -> " + GetSize(num)).ToString());
			}
			GUILayout.EndHorizontal();
		}
		_loadedSize = true;
	}

	private void DrawInfoAnimator()
	{
		GUILayout.BeginHorizontal();
		GUILayout.Label("Animator information!");
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label("Total size -> " + GetSize(size).ToString());
		GUILayout.EndHorizontal();
		Animator[] animator = _animator;
		foreach (Animator animator2 in animator)
		{
			GUILayout.BeginHorizontal();
			if (animator2 != null)
			{
				int runtimeMemorySize = UnityEngine.Profiling.Profiler.GetRuntimeMemorySize(animator2);
				GUILayout.Label(("Animator -> " + animator2.name + " size -> " + GetSize(runtimeMemorySize)).ToString());
				if (!_loadedSize)
				{
					size += runtimeMemorySize;
				}
			}
			GUILayout.EndHorizontal();
		}
		_loadedSize = true;
	}

	private void DrawInfoAnimation()
	{
		GUILayout.BeginHorizontal();
		GUILayout.Label("Animation information!");
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal();
		GUILayout.Label("Total size -> " + GetSize(size).ToString());
		GUILayout.EndHorizontal();
		Animation[] animation = _animation;
		foreach (Animation animation2 in animation)
		{
			GUILayout.BeginHorizontal();
			if (animation2 != null)
			{
				int runtimeMemorySize = UnityEngine.Profiling.Profiler.GetRuntimeMemorySize(animation2);
				GUILayout.Label(("Animation -> " + animation2.name + " size -> " + GetSize(runtimeMemorySize)).ToString());
				if (!_loadedSize)
				{
					size += runtimeMemorySize;
				}
			}
			GUILayout.EndHorizontal();
		}
		_loadedSize = true;
	}

	private string GetSize(int size)
	{
		if (size < 1000)
		{
			return size + "B";
		}
		if (size >= 1000 && size < 1000000)
		{
			return ((float)size / 1000f).ToString("F2") + "KB";
		}
		return ((float)size / 1000000f).ToString("F2") + "MB";
	}
}
