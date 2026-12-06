using UnityEngine;

public class MagnetBehavior : MonoBehaviour
{
	[HideInInspector]
	public float MagnetForce = 6f;

	public float MagnetRadius;

	public bool EffectGround;

	public bool EffectAirDown;

	public bool EffectAirUp;

	public bool DisableJoystickAlways;

	private bool _isAffectingPlayer;

	private ProxyPlayer _playerAffected;

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && IGameController.IGCInstance != null)
		{
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(other.GetComponent<DragonCharacterController>());
			_playerAffected = proxyPlayer;
			_playerAffected.GetDragon().DragonMovementController.AddMagnet(this);
			_isAffectingPlayer = true;
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player") && IGameController.IGCInstance != null)
		{
			other.GetComponent<DragonCharacterController>().DragonMovementController.RemoveMagnet(this);
			_isAffectingPlayer = false;
			_playerAffected = null;
		}
	}

	private void OnDisable()
	{
		if (_isAffectingPlayer && _playerAffected != null)
		{
			_playerAffected.GetDragon().DragonMovementController.RemoveMagnet(this);
		}
	}
}
