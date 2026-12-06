using System.Collections.Generic;
using UnityEngine;

public class ElasticTrampoline : MonoBehaviour
{
	private class ElasticJumpDragonFlags
	{
		public bool Inside;

		public bool ApplyFactorJump;

		public int JumpFactorCount;

		public bool ReadyToJump;

		public float ReadyToJumpTime;

		public ElasticJumpDragonFlags()
		{
			Inside = false;
			ApplyFactorJump = false;
			JumpFactorCount = 0;
			ReadyToJump = false;
		}
	}

	public List<float> JumpHeights;

	private List<ProxyPlayer> _dragonsInside;

	private Dictionary<ProxyPlayer, ElasticJumpDragonFlags> _elasticFlags;

	private void Awake()
	{
		_elasticFlags = new Dictionary<ProxyPlayer, ElasticJumpDragonFlags>();
	}

	private void Update()
	{
		List<ProxyPlayer> list = new List<ProxyPlayer>(_elasticFlags.Keys);
		foreach (ProxyPlayer item in list)
		{
			if (_elasticFlags.ContainsKey(item) && !_elasticFlags[item].Inside && item.GetDragon().IsGrounded)
			{
				_elasticFlags.Remove(item);
			}
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (!other.CompareTag("Player"))
		{
			return;
		}
		DragonCharacterController component = other.GetComponent<DragonCharacterController>();
		ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(component);
		if (component.DragonMovementController.GetYSpeed() < 0f && proxyPlayer == IGameController.IGCInstance.PlayerControllerProxyRef)
		{
			_elasticFlags[proxyPlayer].ApplyFactorJump = _elasticFlags[proxyPlayer].ApplyFactorJump || IGameController.IGCInstance.JoystickControllerRef.JumpButton.isPressed();
		}
		if (!component.IsGrounded || component.GetGamePlayController().IgnoreJumpUntilFallingDownFlag)
		{
			return;
		}
		if (!_elasticFlags[proxyPlayer].ReadyToJump)
		{
			_elasticFlags[proxyPlayer].ReadyToJump = true;
			_elasticFlags[proxyPlayer].ReadyToJumpTime = Time.time;
			GetComponent<Animator>().SetTrigger("downTrampoline");
		}
		else if (_elasticFlags[proxyPlayer].ReadyToJump && Time.time - _elasticFlags[proxyPlayer].ReadyToJumpTime > 0.11f)
		{
			if (_elasticFlags[proxyPlayer].ApplyFactorJump)
			{
				_elasticFlags[proxyPlayer].JumpFactorCount++;
				_elasticFlags[proxyPlayer].JumpFactorCount = Mathf.Min(_elasticFlags[proxyPlayer].JumpFactorCount, JumpHeights.Count - 1);
				component.GetGamePlayController().ElasticJump(JumpHeights[_elasticFlags[proxyPlayer].JumpFactorCount]);
			}
			else
			{
				_elasticFlags[proxyPlayer].JumpFactorCount = 0;
				component.GetGamePlayController().ElasticJump(JumpHeights[_elasticFlags[proxyPlayer].JumpFactorCount]);
			}
			_elasticFlags[proxyPlayer].ReadyToJump = false;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(component);
			if (!_elasticFlags.ContainsKey(proxyPlayer))
			{
				_elasticFlags[proxyPlayer] = new ElasticJumpDragonFlags();
			}
			_elasticFlags[proxyPlayer].Inside = true;
			component.GetInputController().IgnoreJump = true;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(component);
			_elasticFlags[proxyPlayer].Inside = false;
			_elasticFlags[proxyPlayer].ApplyFactorJump = false;
			component.GetInputController().IgnoreJump = component.GetGamePlayController().IgnoreJumpUntilFallingDownFlag;
		}
	}
}
