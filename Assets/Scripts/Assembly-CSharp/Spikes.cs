using System.Collections.Generic;
using UnityEngine;

public class Spikes : DamageObject
{
	public enum TypeDamageSpike
	{
		Hit = 0,
		Respawn = 1
	}

	private class ValClass
	{
		public float time = -1f;
	}

	private const float kExtraTimeCheckInsideSpikes = 0.1f;

	private const float kSizeTriggerUnsafe = 3f;

	private const float kScaleTrigger = 10f;

	public TypeDamageSpike typeDamageSkipe;

	private Dictionary<ProxyPlayer, ValClass> _proxiesInside = new Dictionary<ProxyPlayer, ValClass>();

	private BoxCollider _boxCollider;

	public override void Start()
	{
		if (!GetComponent<UnSafeZone>())
		{
			GameObject gameObject = Object.Instantiate(Resources.Load("UnsafeZone")) as GameObject;
			gameObject.transform.SetParent(base.transform);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localPosition += Vector3.forward * 3f;
			gameObject.transform.localPosition += Vector3.right * 3f;
			gameObject.transform.localScale = Vector3.one * 10f;
		}
		base.Start();
	}

	private void OnHit(DragonCharacterController dcc)
	{
		switch (typeDamageSkipe)
		{
		case TypeDamageSpike.Hit:
			dcc.GetCollisionController().HitByTrap(Vector3.up, AttackPower, "Spikes");
			break;
		case TypeDamageSpike.Respawn:
			OnRestartPlayer(dcc);
			break;
		}
	}

	private void Update()
	{
		foreach (KeyValuePair<ProxyPlayer, ValClass> item in _proxiesInside)
		{
			if (item.Key == null || !(item.Value.time >= 0f))
			{
				continue;
			}
			item.Value.time += Time.deltaTime;
			if (item.Value.time >= 1.6f)
			{
				if (!_boxCollider)
				{
					_boxCollider = GetComponent<BoxCollider>();
				}
				DragonCharacterController dragon = item.Key.GetDragon();
				bool flag = (bool)_boxCollider && _boxCollider.bounds.Contains(dragon.transform.position);
				if (dragon != null && !dragon.GetLifePlayer().Dead && !dragon.GetCollisionController().IsInmune && flag)
				{
					OnHit(dragon);
					item.Value.time = 0f;
				}
				else
				{
					item.Value.time = -1f;
				}
			}
		}
	}

	private void OnRestartPlayer(DragonCharacterController dcc)
	{
		ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(dcc);
		dcc.DragonMovementController.ResetSpecialAbilities();
		IGameController.IGCInstance.RestartController.RestartPlayer(proxyPlayer, false, AttackPower);
		if (!UserState.Instance.IsMicroSerieActive())
		{
			dcc.GetCollisionController().TemporallyInmune(5f);
		}
		dcc.Dead();
	}

	public override void OnTriggerStay(Collider other)
	{
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") || other.CompareTag("PlayerBot"))
		{
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(component);
			if (!_proxiesInside.ContainsKey(proxyPlayer))
			{
				_proxiesInside[proxyPlayer] = new ValClass();
			}
			_proxiesInside[proxyPlayer].time = 0f;
			if (component != null && !component.GetLifePlayer().Dead && !component.GetCollisionController().IsInmune)
			{
				OnHit(component);
			}
		}
		else
		{
			if (!other.CompareTag("Enemy"))
			{
				return;
			}
			IEnemy component2 = other.GetComponent<IEnemy>();
			if ((bool)component2)
			{
				if (component2.Tier == IEnemy.EnemyTier.TBOSS)
				{
					component2.TakesDamage(null, IEnemy.Hit.TRAP, AttackPower);
				}
				else
				{
					component2.InstantDeath();
				}
			}
		}
	}

	public void DisableCollider()
	{
		foreach (KeyValuePair<ProxyPlayer, ValClass> item in _proxiesInside)
		{
			item.Value.time = -1f;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (!other.CompareTag("Player") && !other.CompareTag("PlayerBot"))
		{
			return;
		}
		foreach (KeyValuePair<ProxyPlayer, ValClass> item in _proxiesInside)
		{
			if (item.Key == IGameController.IGCInstance.GetProxyPlayer(other.GetComponent<DragonCharacterController>()))
			{
				item.Value.time = -1f;
			}
		}
	}
}
