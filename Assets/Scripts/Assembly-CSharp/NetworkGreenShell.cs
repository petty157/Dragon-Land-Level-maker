using DarkTonic.MasterAudio;
using UnityEngine;

public class NetworkGreenShell : MonoBehaviour
{
	private const float kHorizontalSpeed = 15f;

	private const float CustomGravity = -10f;

	private const float kBounceSpeedLoss = 1f;

	private const float kVerticalSpeedUp = 3f;

	private const float kExplodeTime = 5f;

	private const float kMaxBounces = 6f;

	private const float StartFraction = 0.1f;

	private const float FractionMultiplier = 1f;

	private const float TimeMultiplier = 3.5f;

	public GameObject ProjectileMesh;

	public SphereCollider Collider;

	public SphereCollider Trigger;

	private PhotonView _photonView;

	public Vector3 _direction;

	public float _currentVerticalSpeed = 3f;

	private float _timeCounter;

	private bool _exploded;

	private int _bounceCount;

	private float _updateLerpFraction;

	private Vector3 _correctShellPos;

	private Quaternion _correctShellRot;

	private string tid_key = "tid_struck_by_greenshell";

	private float timeToStop = 2f;

	private ProxyPlayer pP;

	private DragonCharacterController dragon;

	private void Start()
	{
		_photonView = GetComponent<PhotonView>();
		_direction = base.transform.forward;
		_direction.y = 0f;
		_direction.Normalize();
	}

	private void FixedUpdate()
	{
		if (_photonView.isMine)
		{
			_timeCounter += Time.fixedDeltaTime;
			if (_timeCounter < 5f && !_exploded)
			{
				Vector3 position = base.transform.position;
				_direction.y = 0f;
				_direction.Normalize();
				position += _direction * 15f * Time.fixedDeltaTime;
				position += Vector3.up * _currentVerticalSpeed * Time.fixedDeltaTime;
				PrototypeHelper.MovementProjectile(base.transform, position);
				_currentVerticalSpeed += -10f * Time.fixedDeltaTime;
				ProjectileMesh.transform.Rotate(ProjectileMesh.transform.right * 20f);
			}
			else
			{
				_photonView.RPC("Explode", PhotonTargets.All, null);
			}
		}
		else
		{
			_updateLerpFraction = _updateLerpFraction * 1f + Time.deltaTime * 3.5f;
			base.transform.position = Vector3.Lerp(base.transform.position, _correctShellPos, _updateLerpFraction);
			base.transform.rotation = Quaternion.Lerp(base.transform.rotation, _correctShellRot, Time.deltaTime * 5f);
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (!_photonView.isMine)
		{
			return;
		}
		bool flag = false;
		ContactPoint[] contacts = collision.contacts;
		for (int i = 0; i < contacts.Length; i++)
		{
			ContactPoint contactPoint = contacts[i];
			if (!(collision.collider.tag != "Player"))
			{
				continue;
			}
			float num = Vector3.Angle(contactPoint.normal, Vector3.up);
			if (num < 5f)
			{
				_currentVerticalSpeed = 3f;
				flag = true;
				continue;
			}
			float num2 = Vector3.Angle(_direction, -contactPoint.normal);
			if (num2 < 90f)
			{
				Vector3 vector = Vector3.Reflect(_direction, contactPoint.normal);
				if (Vector3.Angle(contactPoint.normal, vector) < 90f)
				{
					_direction = vector;
					_direction.y = 0f;
					_direction.Normalize();
					ProjectileMesh.transform.rotation = Quaternion.LookRotation(_direction);
					flag = true;
				}
			}
		}
		if (flag)
		{
			_bounceCount++;
			if ((float)_bounceCount > 6f)
			{
				_photonView.RPC("Explode", PhotonTargets.All, null);
			}
		}
	}

	private void OnCollisionStay(Collision collision)
	{
		ContactPoint[] contacts = collision.contacts;
		for (int i = 0; i < contacts.Length; i++)
		{
			ContactPoint contactPoint = contacts[i];
			if (!(collision.collider.tag != "Player"))
			{
				continue;
			}
			float num = Vector3.Angle(contactPoint.normal, Vector3.up);
			if (num < 5f)
			{
				Debug.Log("Collision STAY UP");
				_currentVerticalSpeed = 3f;
				continue;
			}
			float num2 = Vector3.Angle(_direction, -contactPoint.normal);
			if (num2 < 90f)
			{
				Vector3 vector = Vector3.Reflect(_direction, contactPoint.normal);
				if (Vector3.Angle(contactPoint.normal, vector) < 90f)
				{
					Debug.Log("Collision STAY FORWARD");
					_direction = vector;
					_direction.y = 0f;
					_direction.Normalize();
					ProjectileMesh.transform.rotation = Quaternion.LookRotation(_direction);
				}
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!_photonView.isMine)
		{
			return;
		}
		if (!other.isTrigger && other.tag.Contains("Player"))
		{
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(component);
			if (component.GetComponent<PhotonView>().isMine)
			{
				if (!component.IsBot)
				{
					GUIMultiplayerMessages.instance.ShowBadNotification(tid_key);
				}
				MultiplayerGameController.instance.SlowPlayer(proxyPlayer, timeToStop);
				_photonView.RPC("Explode", PhotonTargets.All, null);
			}
		}
		else if (other.GetComponent<ResetPlayer>() != null)
		{
			_photonView.RPC("Explode", PhotonTargets.All, null);
		}
	}

	[PunRPC]
	private void Explode()
	{
		if (!_exploded)
		{
			_exploded = true;
			MasterAudio.PlaySound3DAtVector3AndForget("EFExplosion", base.transform.position);
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.NETWORK_MISSILE_EXPLOSION, base.transform.position, Quaternion.LookRotation(Vector3.up));
			if (_photonView.isMine)
			{
				PhotonNetwork.Destroy(base.gameObject);
			}
		}
	}

	private void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
	{
		if (stream.isWriting)
		{
			stream.SendNext(base.transform.position);
			stream.SendNext(base.transform.rotation);
		}
		else
		{
			_updateLerpFraction = 0.1f;
			_correctShellPos = (Vector3)stream.ReceiveNext();
			_correctShellRot = (Quaternion)stream.ReceiveNext();
		}
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.white;
		Gizmos.DrawLine(base.transform.position, base.transform.position + _direction * 3f + Vector3.up * _currentVerticalSpeed);
	}
}
