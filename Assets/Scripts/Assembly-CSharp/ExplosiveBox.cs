using System.Collections;
using UnityEngine;

public class ExplosiveBox : Box
{
	public enum TNTState
	{
		Stable = 0,
		ActiveCold = 1,
		ActiveWarm = 2,
		ActiveHot = 3
	}

	public MeshRenderer Box;

	public Material TNTMaterial;

	public Material TNTMaterial3;

	public Material TNTMaterial2;

	public Material TNTMaterial1;

	public float timeExplosion = 5f;

	public float DistanceExplosion = 4f;

	public Vector3 vectorOffsetRebount;

	private bool _exploded;

	private TNTState _currentState;

	private float _timeCounter;

	protected override void OnHit()
	{
		Init();
		if (!_hit)
		{
			_hit = true;
			_timeCounter = 0f;
			SetTNTBoxState(TNTState.ActiveCold);
			iTween.ShakePosition(Box.gameObject, iTween.Hash("amount", vectorOffsetRebount, "time", timeExplosion));
		}
	}

	private void Start()
	{
		_hit = false;
		IdBox = TypeBox.Explosive;
		_currentState = TNTState.Stable;
	}

	private void Update()
	{
		if (_hit)
		{
			_timeCounter += Time.deltaTime;
			if (_currentState == TNTState.ActiveCold && _timeCounter >= timeExplosion * 0.33f)
			{
				SetTNTBoxState(TNTState.ActiveWarm);
			}
			else if (_currentState == TNTState.ActiveWarm && _timeCounter >= timeExplosion * 0.66f)
			{
				SetTNTBoxState(TNTState.ActiveHot);
			}
			else if (!_exploded && _currentState == TNTState.ActiveHot && _timeCounter >= timeExplosion)
			{
				OnExplosion();
			}
		}
	}

	public void SetTNTBoxState(TNTState state)
	{
		if (_currentState < state)
		{
			if (state != TNTState.Stable)
			{
				_hit = true;
			}
			if (state == TNTState.ActiveCold)
			{
				_timeCounter = 0f;
			}
			if (state == TNTState.ActiveWarm)
			{
				_timeCounter = timeExplosion * 0.33f;
			}
			if (state == TNTState.ActiveHot)
			{
				_timeCounter = timeExplosion * 0.66f;
			}
			_currentState = state;
			Box.material = GetTNTMaterialForState(state);
		}
	}

	private Material GetTNTMaterialForState(TNTState state)
	{
		switch (state)
		{
		case TNTState.Stable:
			return TNTMaterial;
		case TNTState.ActiveCold:
			return TNTMaterial3;
		case TNTState.ActiveWarm:
			return TNTMaterial2;
		case TNTState.ActiveHot:
			return TNTMaterial1;
		default:
			return null;
		}
	}

	protected override void OnFinishActionMovementBox()
	{
	}

	public void OnExplosion()
	{
		_exploded = true;
		float t = ActivateExplotionsBoxes();
		Box.enabled = false;
		Object.Destroy(base.transform.parent.gameObject, t);
	}

	private IEnumerator OnHitInBox(Box box)
	{
		yield return new WaitForSeconds(0.05f);
		if (box.IdBox == TypeBox.Explosive)
		{
			box.GetComponent<ExplosiveBox>().SetTNTBoxState(TNTState.ActiveHot);
		}
		else
		{
			box.OnHitPlayer();
		}
		if (box.IdBox == TypeBox.Dynamic)
		{
			Object.Instantiate(Resources.Load("Particle box explosion"), box.transform.parent.position, Quaternion.identity);
		}
	}

	private float ActivateExplotionsBoxes()
	{
		float num = 0f;
		Box[] array = Object.FindObjectsOfType<Box>();
		Object.Instantiate(Resources.Load("Particle box explosion"), base.transform.parent.position, Quaternion.identity);
		for (int i = 0; i < array.Length; i++)
		{
			float num2 = Vector3.SqrMagnitude(array[i].transform.position - base.transform.parent.position);
			if (num2 < DistanceExplosion * DistanceExplosion && array[i].IdBox != TypeBox.Blocked)
			{
				StartCoroutine(OnHitInBox(array[i]));
				num += 0.05f;
			}
		}
		GameObject gameObject = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().gameObject;
		float num3 = Vector3.SqrMagnitude(gameObject.transform.position - base.transform.parent.position);
		if (num3 < DistanceExplosion * DistanceExplosion)
		{
			gameObject.GetComponent<DragonCollisionController>().HitByTrap(Vector3.zero, 5, "ExplosiveBox");
			num += 0.05f;
		}
		GameObject[] array2 = GameObject.FindGameObjectsWithTag("Enemy");
		for (int j = 0; j < array2.Length; j++)
		{
			float num4 = Vector3.SqrMagnitude(array2[j].transform.position - base.transform.parent.position);
			if (!array2[j].GetComponent<Rigidbody>() || num4 < DistanceExplosion * DistanceExplosion)
			{
			}
		}
		return num;
	}

	public override void OnHitPlayer(bool isPhysicAttack = true)
	{
		OnHit();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && !_hit)
		{
			OnHit();
		}
	}

	private void OnDrawGizmos()
	{
		Gizmos.DrawWireSphere(base.transform.position, DistanceExplosion);
	}
}
