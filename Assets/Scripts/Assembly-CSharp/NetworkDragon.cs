using Photon;
using UnityEngine;

public class NetworkDragon : Photon.MonoBehaviour
{
	public enum TypeTriggerAnimation
	{
		None = 0,
		DoubleJump = 1,
		Jump = 2,
		Hit = 3
	}

	private const float StartFraction = 0.1f;

	private const float FractionMultiplier = 1f;

	private const float TimeMultiplier = 3.5f;

	private float _updateLerpFraction;

	private Vector3 _correctPlayerPos;

	private Quaternion _correctPlayerRot;

	private PhotonView _photonView;

	private Animator _animator;

	private TypeTriggerAnimation _typeTriggerAnimation;

	private DragonCharacterController _dragon;

	private void Start()
	{
		_correctPlayerPos = base.transform.position;
		_correctPlayerRot = base.transform.rotation;
		_animator = GetComponentInChildren<Animator>();
		_photonView = GetComponent<PhotonView>();
		_dragon = GetComponent<DragonCharacterController>();
	}

	private void FixedUpdate()
	{
		if (!_photonView.isMine)
		{
			_updateLerpFraction = _updateLerpFraction * 1f + Time.deltaTime * 3.5f;
			base.transform.position = Vector3.Lerp(base.transform.position, _correctPlayerPos, _updateLerpFraction);
			base.transform.rotation = Quaternion.Lerp(base.transform.rotation, _correctPlayerRot, Time.deltaTime * 5f);
		}
	}

	public void setTriggerAnimation(TypeTriggerAnimation type)
	{
		_typeTriggerAnimation = type;
	}

	private void checkTriggerAnimation(PhotonStream stream)
	{
		switch ((TypeTriggerAnimation)(int)stream.ReceiveNext())
		{
		case TypeTriggerAnimation.Hit:
			_animator.SetTrigger("Hit");
			break;
		case TypeTriggerAnimation.DoubleJump:
			_animator.SetTrigger("DoubleJump");
			break;
		case TypeTriggerAnimation.Jump:
			_animator.SetTrigger("Jump");
			break;
		}
	}

	[PunRPC]
	private void Attack()
	{
		GetComponent<PowerUpsDragonController>().Attack();
	}

	[PunRPC]
	private void UseBooster(int networkBoosterType)
	{
		NetworkPowerUp networkPowerUp = new NetworkPowerUp((NetworkBoosterType)networkBoosterType);
		if (IGameController.IGCInstance != null)
		{
			networkPowerUp.UsePowerUp(IGameController.IGCInstance.GetProxyPlayer(_dragon));
		}
	}

	private void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		if (stream.isWriting)
		{
			stream.SendNext(base.transform.position);
			stream.SendNext(base.transform.rotation);
			if ((bool)_dragon)
			{
				stream.SendNext(_dragon.DragonMovementController.GetAnimatorSpeedParams());
				stream.SendNext(_dragon.IsGrounded);
				stream.SendNext(_dragon.DragonMovementController.IsFlying());
				stream.SendNext(_typeTriggerAnimation);
				if (_typeTriggerAnimation != TypeTriggerAnimation.None)
				{
					_typeTriggerAnimation = TypeTriggerAnimation.None;
				}
			}
			return;
		}
		_updateLerpFraction = 0.1f;
		_correctPlayerPos = (Vector3)stream.ReceiveNext();
		_correctPlayerRot = (Quaternion)stream.ReceiveNext();
		if ((bool)_animator)
		{
			Vector3 vector = (Vector3)stream.ReceiveNext();
			_animator.SetFloat("Speed", vector.x);
			_animator.SetFloat("SpeedVertical", vector.y);
			_animator.speed = vector.z;
			_animator.SetBool("Grounded", (bool)stream.ReceiveNext());
			_animator.SetBool("Fly", (bool)stream.ReceiveNext());
			checkTriggerAnimation(stream);
		}
	}
}
