using SocialPoint.ObjectPool;
using UnityEngine;

public class CherryPrefab : StackableElement
{
	public enum TypeItem
	{
		Coin = 0,
		Life = 1,
		Gem = 2
	}

	public const string CoinPoolName = "Coin_pool";

	private const float kMaxTimeToEffectPicked = 4f;

	private const float kPickDistanceSqrt = 0.5f;

	private float FollowDistanceSqrt = 5.0625f;

	public bool shouldRaise = true;

	public bool rotateY;

	public bool applyShadow = true;

	public bool shadowToParent;

	public bool isRotateAround;

	public float distanceToHeight = 10f;

	public GameObject objectToRotate;

	public bool hasShadow = true;

	public int idGem;

	public TypeItem typeItem;

	[HideInInspector]
	public bool CanPickUp = true;

	private float destY;

	private float _deltaParticle;

	private float _maxDeltaParticle;

	private bool _firstEnter;

	private bool _FollowingTarget;

	private Transform _parent;

	private float kAntiForce = 15f;

	private float kFollowForce = 100f;

	private Vector3 FollowAntiForce = Vector3.zero;

	private float _followTime;

	private bool _counterToDisappear;

	public GameObject _owner;

	[HideInInspector]
	public ProxyPlayer Owner;

	public bool FollowTarget
	{
		set
		{
			if (value)
			{
				_firstEnter = false;
				_followTime = 0f;
				_counterToDisappear = true;
			}
			_FollowingTarget = value;
		}
	}

	private void Start()
	{
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.COINS);
	}

	private void OnEnable()
	{
		_counterToDisappear = false;
		_firstEnter = true;
		_deltaParticle = -1f;
		_maxDeltaParticle = 1f;
		_FollowingTarget = false;
		base.transform.rotation = Quaternion.LookRotation(Vector3.forward);
		base.transform.Rotate(Vector3.up * base.transform.position.magnitude * 15f);
		if (typeItem == TypeItem.Gem && UserState.Instance.GetLevelUserStateById(UserState.Instance.CurrentLevel).ExistGem(idGem))
		{
			Object.Destroy(base.gameObject);
		}
		if ((bool)GetComponent<Collider>())
		{
			Object.Destroy(GetComponent<Collider>());
		}
		if (shouldRaise)
		{
			destY = base.transform.position.y + 2f;
		}
		else
		{
			destY = base.transform.position.y;
		}
		if (hasShadow && !ScreenResolution.Instance.IsLowResolution)
		{
			AddShadow();
		}
	}

	private void Update()
	{
		if (Owner != null)
		{
			if (IsStackEnemy())
			{
				StackableEnemy.DestroyElement(base.gameObject);
			}
			Follow();
		}
		else if (_owner != null)
		{
			if (IsStackEnemy())
			{
				StackableEnemy.DestroyElement(base.gameObject);
			}
			Follow();
		}
		else if ((bool)IGameController.IGCInstance && IGameController.IGCInstance.LevelStarted && !IGameController.IGCInstance.LevelEnded && CanPickUp)
		{
			for (int i = 0; i < IGameController.IGCInstance.ProxyPlayers.Count; i++)
			{
				ProxyPlayer proxyPlayer = IGameController.IGCInstance.ProxyPlayers[i];
				if (Vector3.SqrMagnitude(base.transform.position - proxyPlayer.GetDragon().gameObject.transform.position) <= FollowDistanceSqrt)
				{
					PlayerEntersPickZones(proxyPlayer);
				}
			}
		}
		if (isRotateAround && (bool)objectToRotate)
		{
			float angle = 36f * Time.deltaTime;
			base.transform.RotateAround(objectToRotate.transform.position, objectToRotate.transform.up, angle);
		}
		if (_deltaParticle >= 0f)
		{
			_deltaParticle += Time.deltaTime;
			if (_deltaParticle >= _maxDeltaParticle)
			{
				_deltaParticle = -1f;
				if (base.gameObject.name.Contains("Coin_pool"))
				{
					RecicleCoin();
				}
				else
				{
					Object.Destroy(base.gameObject, 1f);
				}
			}
		}
		float num = Time.deltaTime * 100f;
		if (_FollowingTarget)
		{
			num *= 7f;
		}
		if (rotateY)
		{
			base.transform.Rotate(new Vector3(0f, num, 0f));
		}
		else
		{
			base.transform.Rotate(new Vector3(0f, 0f, num));
		}
		if (shouldRaise && base.transform.position.y < destY)
		{
			base.transform.position = base.transform.position + Vector3.forward * Time.deltaTime;
		}
	}

	private void RecicleCoin()
	{
		ChestItemThrowPhysics component = GetComponent<ChestItemThrowPhysics>();
		if ((bool)component)
		{
			Object.Destroy(component);
		}
		hasShadow = false;
		_owner = null;
		Owner = null;
		FollowTarget = false;
		_followTime = 0f;
		base.gameObject.Recycle();
	}

	private void Follow()
	{
		if (_FollowingTarget)
		{
			ChestItemThrowPhysics component = GetComponent<ChestItemThrowPhysics>();
			if ((bool)component)
			{
				Object.Destroy(component);
			}
			_followTime += Time.deltaTime;
			Vector3 vector = Vector3.zero;
			if (Owner != null)
			{
				vector = Owner.GetDragon().transform.position + Vector3.up * 0.5f - base.transform.position;
			}
			else if (_owner != null)
			{
				vector = _owner.transform.position + Vector3.up * 0.5f - base.transform.position;
			}
			Vector3 vector2 = FollowAntiForce;
			vector2 += vector.normalized * _followTime * kFollowForce;
			vector2 *= Time.deltaTime;
			if (vector2.sqrMagnitude > vector.sqrMagnitude)
			{
				vector2 = vector;
			}
			base.transform.position += vector2;
			if (vector.sqrMagnitude < 0.5f)
			{
				CherryPicked();
			}
			else if (_followTime > 4f)
			{
				CherryPicked();
			}
		}
		else if (_counterToDisappear)
		{
			_followTime += Time.deltaTime;
			if (_followTime > 4f)
			{
				CherryPicked();
			}
		}
	}

	private void PlayerEntersPickZones(GameObject owner)
	{
		if (!_firstEnter)
		{
			return;
		}
		FollowTarget = true;
		Vector3 vector = base.transform.position - owner.transform.position;
		vector.y = Mathf.Max(0f, vector.y);
		FollowAntiForce = vector + Vector3.up * Random.Range(0.3f, 0.6f) + Vector3.right * Random.Range(-0.5f, 0.5f) + Vector3.forward * Random.Range(-0.5f, 0.5f);
		FollowAntiForce = FollowAntiForce.normalized * kAntiForce;
		_owner = owner;
		_followTime = 0f;
		ChestItemThrowPhysics component = GetComponent<ChestItemThrowPhysics>();
		if ((bool)component)
		{
			Object.Destroy(component);
		}
		if (hasShadow && !ScreenResolution.Instance.IsLowResolution)
		{
			Shadow component2 = GetComponent<Shadow>();
			if (component2 != null)
			{
				component2.DestroyShadow();
			}
		}
	}

	private void PlayerEntersPickZones(ProxyPlayer owner)
	{
		if (!_firstEnter)
		{
			return;
		}
		FollowTarget = true;
		Vector3 vector = base.transform.position - owner.GetDragon().transform.position;
		vector.y = Mathf.Max(0f, vector.y);
		FollowAntiForce = vector + Vector3.up * Random.Range(0.3f, 0.6f) + Vector3.right * Random.Range(-0.5f, 0.5f) + Vector3.forward * Random.Range(-0.5f, 0.5f);
		FollowAntiForce = FollowAntiForce.normalized * kAntiForce;
		Owner = owner;
		_followTime = 0f;
		ChestItemThrowPhysics component = GetComponent<ChestItemThrowPhysics>();
		if ((bool)component)
		{
			Object.Destroy(component);
		}
		if (hasShadow && !ScreenResolution.Instance.IsLowResolution)
		{
			Shadow component2 = GetComponent<Shadow>();
			if (component2 != null)
			{
				component2.DestroyShadow();
			}
		}
	}

	public void CherryPicked()
	{
		FollowTarget = false;
		_counterToDisappear = false;
		if (!ScreenResolution.Instance.IsLowResolution)
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.COIN, base.transform.position);
		}
		_deltaParticle = 0f;
		if (typeItem == TypeItem.Coin)
		{
			if (GameController.instance != null)
			{
				bool isPlayer = false;
				if (Owner != null && Owner.GetDragon() != null)
				{
					DragonCharacterController component = Owner.GetDragon().GetComponent<DragonCharacterController>();
					if (component == null || component.GetLifePlayer() == null || !component.GetLifePlayer().Dead)
					{
						isPlayer = true;
					}
				}
				else if (_owner != null)
				{
					DragonCharacterController component2 = _owner.GetComponent<DragonCharacterController>();
					if (component2 == null || component2.GetLifePlayer() == null || !component2.GetLifePlayer().Dead)
					{
						isPlayer = true;
					}
				}
				else
				{
					isPlayer = true;
				}

				if (isPlayer)
				{
					GameController.instance.CoinPicked();
				}
			}
			if (IGameController.IGCInstance != null)
			{
				IGameController.IGCInstance.PlaySoundCoin();
			}
		}
		if (base.gameObject.name.Contains("Coin_pool"))
		{
			RecicleCoin();
		}
		else if (base.gameObject.name.Contains("Coin"))
		{
			Object.Destroy(base.gameObject);
		}
		else
		{
			base.gameObject.SetActive(false);
		}
	}

	public void ChangeMaterialToPuff()
	{
		MeshRenderer[] componentsInChildren = base.transform.GetComponentsInChildren<MeshRenderer>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i] != null && !componentsInChildren[i].name.Contains("DL_CustomQuad"))
			{
				componentsInChildren[i].sharedMaterial = (Material)Resources.Load(ResourcesFolderPathHelper.GetFullPath("Coin_Special", ResourcesFolderPathHelper.COINS));
			}
		}
	}

	public void AddShadow()
	{
		if (!GetComponent<Shadow>())
		{
			Shadow shadow = base.gameObject.AddComponent<Shadow>();
			shadow.Scale = 0.5f;
			shadow.shadowMaterial = Resources.Load("shadowCoin", typeof(Material)) as Material;
			shadow.AttachToParent = true;
			shadow.OnReload();
			shadow.RotateShadow(90f);
		}
	}

	public static GameObject Spawn(Vector3 position, bool followTarget, GameObject target, ProxyPlayer targetProxy = null)
	{
		GameObject gameObject = ParticleManager.Instance.SpawnCoin(position);
		if (gameObject != null)
		{
			CherryPrefab component = gameObject.GetComponent<CherryPrefab>();
			if (component != null)
			{
				component.hasShadow = false;
				component._owner = target;
				component.Owner = targetProxy;
				if (targetProxy != null)
				{
					component.PlayerEntersPickZones(targetProxy);
				}
				else if (target != null)
				{
					component.PlayerEntersPickZones(target);
				}
			}
		}
		return gameObject;
	}

	public static GameObject Spawn(Vector3 position)
	{
		GameObject gameObject = ParticleManager.Instance.SpawnCoin(position);
		if (gameObject != null)
		{
			CherryPrefab component = gameObject.GetComponent<CherryPrefab>();
			if (component != null)
			{
				component.hasShadow = false;
			}
		}
		return gameObject;
	}

	public void SetParent(Transform parent)
	{
		_parent = parent;
	}

	private void OnDestroy()
	{
		if (_parent != null)
		{
			Object.Destroy(_parent.gameObject);
		}
		Shadow component = GetComponent<Shadow>();
		if ((bool)component)
		{
			Object.Destroy(component);
		}
	}
}
