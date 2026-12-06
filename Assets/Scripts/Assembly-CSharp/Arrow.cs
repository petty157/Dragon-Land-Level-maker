using UnityEngine;

public class Arrow : MonoBehaviour
{
	public enum TypeArrow
	{
		Dragon = 0,
		NormalMap = 1,
		MiniMap = 2
	}

	private const float kMaxTime = 0.5f;

	private const float kDistanceToPlayer = 0.4f;

	private const float kDistancePosition = 0.1f;

	public TypeArrow typeArrow;

	public GameObject targetToPoint;

	private GameObject _target;

	private float _offset;

	private float _deltaTime;

	private int _direction = -1;

	private UITexture _uitexture;

	private void Start()
	{
		SetupTarget();
	}

	private void SetupTarget()
	{
		if (_uitexture == null)
		{
			_uitexture = GetComponent<UITexture>();
		}
		if ((bool)targetToPoint)
		{
			_target = targetToPoint;
		}
		else if (SharedDataDragon.Instance.nodeMapController != null)
		{
			_target = SharedDataDragon.Instance.nodeMapController.GetTargetAuxiliarArrow(typeArrow);
		}
		if (UserState.Instance.IsCinematicActive(GameData.Instance.CurrentEpisodeId))
		{
			Disable();
		}
		else if (SharedDataDragon.Instance.nodeMapController.NodemapUnlocked && !SharedDataDragon.Instance.nodeMapController.NodeMapCompleted)
		{
			if (_uitexture != null)
			{
				_uitexture.enabled = _target != null;
			}
		}
		else
		{
			Disable();
		}
	}

	private void Update()
	{
		if (SharedDataDragon.Instance != null && SharedDataDragon.Instance.nodeMapController != null && SharedDataDragon.Instance.nodeMapController.NodemapUnlocked && (bool)_target && !SharedDataDragon.Instance.nodeMapController.NodeMapCompleted)
		{
			_offset += Time.deltaTime / 0.5f * 0.1f * (float)_direction;
			_deltaTime += Time.deltaTime;
			if (_deltaTime > 0.5f)
			{
				_deltaTime = 0f;
				_direction *= -1;
			}
			float z = base.transform.position.z;
			Vector3 position = Vector3.up * _offset + _target.transform.position + Vector3.up * 0.4f;
			position.z = z;
			base.transform.position = position;
		}
	}

	public void Reload()
	{
		SetupTarget();
	}

	public void Enable(bool animated = false)
	{
		if (animated)
		{
			_uitexture.enabled = true;
			iTween.FadeTo(base.gameObject, iTween.Hash("alpha", 1f, "time", 0.2f));
		}
		else if (_uitexture != null)
		{
			_uitexture.enabled = true;
		}
	}

	public void Disable(bool animated = false)
	{
		if (animated)
		{
			iTween.FadeTo(base.gameObject, iTween.Hash("alpha", 0f, "time", 0.2f));
		}
		else if (_uitexture != null)
		{
			_uitexture.enabled = false;
		}
	}
}
