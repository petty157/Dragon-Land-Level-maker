using UnityEngine;

public class CreatureBlink : MonoBehaviour
{
	private Transform eyelidR;

	private Transform eyelidL;

	private Transform eyelidOpenR;

	private Transform eyelidOpenL;

	private float timeEyelid;

	private bool _isOpen = true;

	private bool _isBlink = true;

	private bool _paused;

	private bool _destroyed;

	public bool IsBlink
	{
		get
		{
			return _isBlink;
		}
		set
		{
			_isBlink = value;
		}
	}

	public bool OpenEyes
	{
		get
		{
			return _isOpen;
		}
		set
		{
			_isOpen = value;
			if (eyelidR != null)
			{
				eyelidR.GetComponent<Renderer>().enabled = !value;
			}
			if (eyelidL != null)
			{
				eyelidL.GetComponent<Renderer>().enabled = !value;
			}
			if (eyelidOpenR != null)
			{
				eyelidOpenR.GetComponent<Renderer>().enabled = value;
			}
			if (eyelidOpenL != null)
			{
				eyelidOpenL.GetComponent<Renderer>().enabled = value;
			}
		}
	}

	private void Awake()
	{
		PrefabReferenceComponent componentInChildren = GetComponentInChildren<PrefabReferenceComponent>();
		if (componentInChildren != null)
		{
			componentInChildren.PrefabInstantiateEvent += OnPrefabLoaded;
		}
	}

	private void Start()
	{
		LoadElements();
	}

	private void LoadElements()
	{
		eyelidR = base.transform.GetChildRecursive("eyelidR") ?? base.transform.GetChildRecursive("eyeLidQ") ?? base.transform.GetChildRecursive("Lid_R");
		eyelidL = base.transform.GetChildRecursive("eyelidL") ?? base.transform.GetChildRecursive("eyeLidP") ?? base.transform.GetChildRecursive("Lid_L");
		eyelidOpenR = base.transform.GetChildRecursive("eyelidOpenR");
		eyelidOpenL = base.transform.GetChildRecursive("eyelidOpenL");

		Transform headBone = base.transform.GetChildRecursive("CATRigHub003_shopgui") ?? base.transform.GetChildRecursive("CATRigHub003");
		if (headBone != null)
		{
			if (eyelidR != null && eyelidR.parent != headBone)
			{
				eyelidR.parent = headBone;
				eyelidR.localPosition = new Vector3(0.21402287f, 0.5470695f, 0f);
				eyelidR.localRotation = new Quaternion(-0.5083517f, -0.4915064f, 0.5083517f, -0.4915064f);
				eyelidR.localScale = Vector3.one;
			}
			if (eyelidL != null && eyelidL.parent != headBone)
			{
				eyelidL.parent = headBone;
				eyelidL.localPosition = new Vector3(0.21402287f, 0.5470695f, 0f);
				eyelidL.localRotation = new Quaternion(-0.5083517f, -0.4915064f, 0.5083517f, -0.4915064f);
				eyelidL.localScale = Vector3.one;
			}
		}

		SkinnedMeshRenderer bodySmr = GetComponentInChildren<SkinnedMeshRenderer>();
		if (bodySmr != null && bodySmr.sharedMaterial != null)
		{
			if (eyelidR != null)
			{
				Renderer rendR = eyelidR.GetComponent<Renderer>();
				if (rendR != null && (rendR.sharedMaterial == null || (rendR.sharedMaterial.HasProperty("_MainTex") && rendR.sharedMaterial.mainTexture == null)))
				{
					rendR.sharedMaterial = bodySmr.sharedMaterial;
				}
			}
			if (eyelidL != null)
			{
				Renderer rendL = eyelidL.GetComponent<Renderer>();
				if (rendL != null && (rendL.sharedMaterial == null || (rendL.sharedMaterial.HasProperty("_MainTex") && rendL.sharedMaterial.mainTexture == null)))
				{
					rendL.sharedMaterial = bodySmr.sharedMaterial;
				}
			}
		}

		OpenEyes = _isOpen;
		if (!_destroyed)
		{
			return;
		}
		if (eyelidR != null)
		{
			Renderer component = eyelidR.GetComponent<Renderer>();
			if (component != null)
			{
				Object.Destroy(component.gameObject);
			}
		}
		if (eyelidL != null)
		{
			Renderer component2 = eyelidL.GetComponent<Renderer>();
			if (component2 != null)
			{
				Object.Destroy(component2.gameObject);
			}
		}
	}

	public void DestroyEyes()
	{
	}

	private void OnPrefabLoaded()
	{
		LoadElements();
	}

	private void Update()
	{
		if (_paused || _destroyed || !IsBlink || (!(eyelidR != null) && !(eyelidL != null)) || !(Time.realtimeSinceStartup > timeEyelid))
		{
			return;
		}
		OpenEyes = !_isOpen;
		if (_isOpen)
		{
			if (Random.value > 0.6f)
			{
				timeEyelid = Time.realtimeSinceStartup + 0.25f;
			}
			else
			{
				timeEyelid = Time.realtimeSinceStartup + Random.Range(1f, 3f);
			}
		}
		else
		{
			timeEyelid = Time.realtimeSinceStartup + 0.25f;
		}
	}

	public void SetPaused(bool paused)
	{
		_paused = paused;
	}
}
