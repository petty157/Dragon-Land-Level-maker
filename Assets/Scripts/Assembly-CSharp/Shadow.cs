using UnityEngine;

public class Shadow : MonoBehaviour
{
	private const float kCheckExistShadow = 0.1f;

	public const string shadowTag = "Shadow";

	[HideInInspector]
	public GameObject attachObject;

	public float Scale = 1f;

	public Material shadowMaterial;

	public bool AttachToParent;

	public bool HaveToUpdateFloor;

	public int UpdateEveryFrames = 1;

	private int _frameCounter;

	private float _deltaCheckExistShadow;

	private GameObject _shadow;

	private Vector3 _scale = Vector3.one;

	private bool _isDelayTimeToAppearShadow;

	private float _deltaCheckPositionShadow;

	private float _delayPositionShadow = 0.1f;

	public float DelayPositionShadow
	{
		get
		{
			return _delayPositionShadow;
		}
		set
		{
			_delayPositionShadow = value;
		}
	}

	public GameObject MyShadow
	{
		get
		{
			return _shadow;
		}
	}

	private void EnableShadow()
	{
		_deltaCheckExistShadow = 0f;
		string text = "EnemyShadow";
		string fullPath = ResourcesFolderPathHelper.GetFullPath(text, ResourcesFolderPathHelper.ENEMY_PARTICLES);
		if (UpdateEveryFrames > 0)
		{
			if (base.transform.childCount > 0 && base.transform.GetChild(0).name == text)
			{
				_shadow = base.transform.GetChild(0).gameObject;
				_shadow.gameObject.SetActive(true);
			}
			else
			{
				_shadow = Object.Instantiate(ResourcesEx.Load(fullPath)) as GameObject;
			}
		}
		else if (_shadow != null)
		{
			_shadow.gameObject.SetActive(false);
			return;
		}
		if (!(_shadow != null))
		{
			return;
		}
		_scale = _shadow.transform.localScale;
		_shadow.name = "Shadow";
		_shadow.tag = "Shadow";
		_shadow.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("Shadow"));
		if ((bool)shadowMaterial)
		{
			MeshRenderer mr = _shadow.transform.GetChild(0).GetComponent<MeshRenderer>();
			mr.sharedMaterial = shadowMaterial;
			if (mr.sharedMaterial != null && (mr.sharedMaterial.shader == null || !mr.sharedMaterial.shader.isSupported))
			{
				Shader s = Shader.Find("Particles/Multiply");
				if (s == null || !s.isSupported) s = Shader.Find("Unlit/Transparent");
				if (s != null) mr.material.shader = s;
			}
		}
		if (AttachToParent)
		{
			if ((bool)attachObject)
			{
				_shadow.transform.parent = attachObject.transform;
			}
			else
			{
				_shadow.transform.parent = base.transform;
			}
		}
		UpdateHitWithFloor();
		_shadow.transform.localScale = Scale * _scale;
	}

	private void UpdateHitWithFloor()
	{
		RaycastHit hit;
		if (PhysicsHelper.DetectShadowPosition(base.transform, out hit) && UpdateEveryFrames > 0)
		{
			_shadow.gameObject.SetActive(true);
			_shadow.transform.position = hit.point + 0.01f * Vector3.up;
			if (_shadow.transform.up.y != 1f)
			{
				_shadow.transform.rotation = Quaternion.identity;
			}
		}
		else
		{
			_shadow.gameObject.SetActive(false);
		}
	}

	public void DetachShadow()
	{
		if ((bool)_shadow)
		{
			_shadow.transform.parent = null;
		}
	}

	private void UpdateTimeToAppearShadow()
	{
		_deltaCheckPositionShadow += Time.deltaTime;
		if (_deltaCheckPositionShadow >= _delayPositionShadow)
		{
			_deltaCheckPositionShadow = 0f;
			_isDelayTimeToAppearShadow = false;
			if (!_shadow)
			{
				EnableShadow();
			}
			else
			{
				UpdateHitWithFloor();
			}
		}
	}

	private void OnEnable()
	{
		_isDelayTimeToAppearShadow = true;
	}

	private void OnDestroy()
	{
		if ((bool)_shadow)
		{
			Object.Destroy(_shadow);
		}
	}

	public void OnReload()
	{
		if (!_shadow)
		{
			EnableShadow();
		}
		if (!_shadow)
		{
			return;
		}
		_shadow.transform.localScale = Scale * _scale;
		if (AttachToParent)
		{
			if ((bool)attachObject)
			{
				_shadow.transform.parent = attachObject.transform;
			}
			else
			{
				_shadow.transform.parent = base.transform;
			}
		}
	}

	private void Update()
	{
		if (_isDelayTimeToAppearShadow)
		{
			UpdateTimeToAppearShadow();
		}
		if ((bool)_shadow && !_shadow.gameObject.activeSelf && UpdateEveryFrames > 0)
		{
			_deltaCheckExistShadow += Time.deltaTime;
			if (_deltaCheckExistShadow > 0.1f)
			{
				_deltaCheckExistShadow = 0f;
				UpdateHitWithFloor();
			}
		}
		if (UpdateEveryFrames > 0 && HaveToUpdateFloor && (bool)_shadow)
		{
			_frameCounter++;
			if (_frameCounter >= UpdateEveryFrames)
			{
				UpdateHitWithFloor();
				_frameCounter -= UpdateEveryFrames;
			}
		}
	}

	public void RotateShadow(float angle)
	{
		if ((bool)_shadow)
		{
			_shadow.transform.localRotation = Quaternion.Euler(Vector3.up * angle);
		}
	}

	public void DestroyShadow()
	{
		OnDestroy();
	}
}
