using System.Collections.Generic;
using UnityEngine;

public class MovementPlatform : MonoBehaviour
{
	public enum localMovement
	{
		Forward = 0,
		Up = 1,
		Right = 2,
		Backward = 3
	}

	public float delay = 1f;

	public float time = 2f;

	public float offsetPosition = 4f;

	public float signMovement = 1f;

	public float forceApply = 2f;

	public bool applyForce = true;

	public bool rotation = true;

	public bool triggerEnemies;

	public bool parent;

	public bool applyChild = true;

	public bool applyParticleContact;

	public List<GameObject> enemies = new List<GameObject>();

	private Vector3 _intruderLocalScale;

	private Vector3 _originalDistance;

	private float _deltaTime = -1f;

	private float _deltaDelayTime;

	private GameObject _particle;

	public localMovement movement;

	private bool displacement;

	private GameObject player;

	private Vector3 lastPosition;

	private void Start()
	{
		lastPosition = base.transform.parent.position;
		_originalDistance = base.transform.parent.position;
		Rigidbody rigidbody = base.transform.parent.gameObject.AddComponent<Rigidbody>();
		rigidbody.isKinematic = true;
	}

	private void updateTime()
	{
		if (_deltaDelayTime < delay && _deltaTime == -1f)
		{
			_deltaDelayTime += Time.fixedDeltaTime;
		}
		else if (_deltaDelayTime >= delay && _deltaTime == -1f)
		{
			_deltaTime = 0f;
		}
		if (_deltaTime >= 0f)
		{
			_deltaTime += Time.fixedDeltaTime;
		}
		if (_deltaTime >= time)
		{
			_deltaTime = -1f;
			_deltaDelayTime = 0f;
			_originalDistance = base.transform.parent.position;
			if (applyParticleContact && signMovement < 0f)
			{
				GameObject gameObject = ResourcesEx.Load("dustBig") as GameObject;
				Transform transform = base.transform.parent.Find("positionDust");
				Object.Destroy(Object.Instantiate(gameObject, transform.position, gameObject.transform.rotation), 3f);
			}
			OnRotatePlatform();
		}
	}

	public void setParticle(GameObject particle)
	{
		_particle = particle;
	}

	private void Update()
	{
		lastPosition = base.transform.parent.position;
	}

	private void LateUpdate()
	{
		if ((bool)player && Physics.Raycast(base.transform.position + Vector3.up * 2f, -base.transform.up, 0.5f, 4194304) && player.transform.parent != null)
		{
			player.transform.parent = null;
		}
	}

	private void FixedUpdate()
	{
		if (!triggerEnemies)
		{
			updateTime();
			if ((double)_deltaTime != -1.0)
			{
				Vector3 localPosition = getLocalPosition();
				base.transform.parent.position += localPosition * offsetPosition * Time.deltaTime * (1f / time);
			}
		}
		if (displacement && applyForce && (bool)base.transform.parent)
		{
			player.GetComponent<CharacterController>().Move((base.transform.parent.position - lastPosition) * Time.deltaTime * forceApply);
		}
		lastPosition = base.transform.parent.position;
	}

	private void OnRotatePlatform()
	{
		if (rotation)
		{
			base.transform.parent.Rotate(Vector3.right * 180f);
		}
		else
		{
			signMovement *= -1f;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			_intruderLocalScale = other.transform.localScale;
			if (!applyChild)
			{
				return;
			}
			if (!triggerEnemies)
			{
				SetParentToDragon(other.gameObject);
			}
			else if (enemies.Count == 0)
			{
				player = other.gameObject;
				player.GetComponent<DragonCharacterController>().GetInputController().IgnoreInput = true;
				Object.Destroy(_particle);
				Transform transform = base.transform.parent.Find("attachPlayer");
				if (!transform)
				{
					transform = base.transform.parent;
				}
				other.transform.parent = transform;
			}
		}
		else if (other.CompareTag("Enemy"))
		{
			SetParentToDragon(other.gameObject);
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player") || other.CompareTag("Enemy"))
		{
			int layerMask = 0;
			RaycastHit hitInfo;
			if (Physics.Raycast(other.transform.position + Vector3.up * 0.5f, -Vector3.up, out hitInfo, 2f, layerMask) && other.transform.position.y < hitInfo.point.y)
			{
				Vector3 position = other.transform.position;
				position.y = hitInfo.point.y + 0.01f;
				other.transform.position = position;
			}
			displacement = true;
			if (other.CompareTag("Player"))
			{
				player = other.gameObject;
			}
			if ((bool)player)
			{
				float num = player.transform.position.y - base.transform.parent.position.y;
				if (num <= 1.1f && !player.transform.parent)
				{
					SetParentToDragon(player);
				}
				else if (num > 1.1f && (bool)player.transform.parent)
				{
					DeleteParentToDragon(player);
				}
			}
		}
		if (triggerEnemies && enemies.Count == 0)
		{
			Vector3 localPosition = getLocalPosition();
			Vector3 a = _originalDistance + localPosition * offsetPosition;
			if (Vector3.Distance(a, base.transform.parent.position) < 0.5f)
			{
				player.GetComponent<DragonCharacterController>().GetInputController().IgnoreInput = false;
				CameraHelper.CameraFixedOrientationTriggerWithoutRefresh();
			}
			else
			{
				base.transform.parent.position += localPosition * offsetPosition * Time.deltaTime * (1f / time);
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player") || other.CompareTag("Enemy"))
		{
			DeleteParentToDragon(other.gameObject);
		}
	}

	private void SetParentToDragon(GameObject other)
	{
		Transform transform = base.transform.parent.Find("attachPlayer");
		if (!transform)
		{
			transform = base.transform.parent;
		}
		other.transform.parent = transform;
	}

	private void DeleteParentToDragon(GameObject other)
	{
		Transform transform = base.transform.parent.Find("attachPlayer");
		if (!transform)
		{
			transform = base.transform.parent;
		}
		if (other.transform.parent == transform)
		{
			other.transform.parent = null;
			displacement = false;
			other.transform.localScale = _intruderLocalScale;
		}
	}

	public void removeMonster(GameObject monster)
	{
		if (enemies.Contains(monster))
		{
			int count = enemies.Count;
			enemies.Remove(monster);
			if (count > 0 && enemies.Count == 0)
			{
				GameObject gameObject = ResourcesEx.Load("platformPart") as GameObject;
				_particle = Object.Instantiate(gameObject, base.transform.position, gameObject.transform.rotation) as GameObject;
			}
		}
	}

	private Vector3 getLocalPosition()
	{
		switch (movement)
		{
		case localMovement.Forward:
			return base.transform.forward * signMovement;
		case localMovement.Right:
			return base.transform.right * signMovement;
		case localMovement.Up:
			return base.transform.up * signMovement;
		case localMovement.Backward:
			return base.transform.forward * -1f * signMovement;
		default:
			return Vector3.zero;
		}
	}
}
