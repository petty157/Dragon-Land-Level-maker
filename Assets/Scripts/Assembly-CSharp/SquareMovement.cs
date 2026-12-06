using System.Collections.Generic;
using UnityEngine;

public class SquareMovement : MonoBehaviour
{
	public enum localMovement
	{
		Forward = 0,
		Up = 1,
		Right = 2,
		Backward = 3,
		Down = 4
	}

	public float delay = 1f;

	public float time = 2f;

	public List<float> offsetPosition;

	public float signMovement = 1f;

	public float forceApply = 2f;

	public bool applyForce = true;

	public bool rotation = true;

	public bool triggerEnemies;

	public bool parent;

	public bool applyChild = true;

	public bool lostLife;

	public bool applyParticleContact;

	public List<GameObject> enemies = new List<GameObject>();

	private Vector3 _originalDistance;

	private float _deltaTime = -1f;

	private float _deltaDelayTime;

	private GameObject _particle;

	public List<localMovement> movement;

	private bool displacement;

	private int _indexMovement;

	private GameObject player;

	private Vector3 lastPosition;

	private void Start()
	{
		lastPosition = base.transform.parent.transform.position;
		_originalDistance = base.transform.parent.transform.position;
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
			_originalDistance = base.transform.parent.transform.position;
			if (applyParticleContact && signMovement < 0f)
			{
				GameObject gameObject = ResourcesEx.Load("dustBig") as GameObject;
				Transform transform = base.transform.parent.transform.Find("positionDust");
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

	private void FixedUpdate()
	{
		if (!triggerEnemies)
		{
			updateTime();
			Vector3 localPosition = getLocalPosition();
			if ((double)_deltaTime != -1.0)
			{
				base.transform.parent.transform.position += localPosition * offsetPosition[_indexMovement] * Time.deltaTime * (1f / time);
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
		_indexMovement++;
		if (rotation)
		{
			base.transform.parent.Rotate(Vector3.right * 180f);
		}
		else if (_indexMovement == movement.Count)
		{
			signMovement *= -1f;
		}
		if (_indexMovement == movement.Count)
		{
			_indexMovement = 0;
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!other.CompareTag("Player"))
		{
			return;
		}
		if (lostLife && other.GetComponent<LifePlayer>().GetHP() > 0)
		{
			other.GetComponent<LifePlayer>().TakesDamage(1, "SquareMovement");
			GameObject.FindGameObjectWithTag("Lifes").GetComponent<UILabel>().text = other.GetComponent<LifePlayer>().GetHP().ToString();
			Object.Destroy(Object.Instantiate(ResourcesEx.Load("damage_player"), other.transform.position + Vector3.up, Quaternion.identity), 3f);
		}
		if (!applyChild)
		{
			return;
		}
		if (!triggerEnemies)
		{
			Transform transform = base.transform.parent.gameObject.transform.Find("attachPlayer");
			if (!transform)
			{
				transform = base.transform.parent.gameObject.transform;
			}
			other.transform.parent = transform;
		}
		else if (enemies.Count == 0)
		{
			player = other.gameObject;
			player.GetComponent<DragonCharacterController>().GetInputController().IgnoreInput = true;
			Object.Destroy(_particle);
			Transform transform2 = base.transform.parent.gameObject.transform.Find("attachPlayer");
			if (!transform2)
			{
				transform2 = base.transform.parent.gameObject.transform;
			}
			other.transform.parent = transform2;
		}
	}

	private void OnTriggerEnemies()
	{
	}

	private void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			displacement = true;
			player = other.gameObject;
		}
		if (triggerEnemies && enemies.Count == 0)
		{
			Vector3 localPosition = getLocalPosition();
			Vector3 a = _originalDistance + localPosition * offsetPosition[_indexMovement];
			if (Vector3.Distance(a, base.transform.parent.transform.position) < 0.5f)
			{
				player.GetComponent<DragonCharacterController>().GetInputController().IgnoreInput = false;
			}
			else
			{
				base.transform.parent.transform.position += localPosition * offsetPosition[_indexMovement] * Time.deltaTime * (1f / time);
			}
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			other.transform.parent = null;
			displacement = false;
			other.transform.localScale = Vector3.one;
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
		switch (movement[_indexMovement])
		{
		case localMovement.Forward:
			return base.transform.forward * signMovement;
		case localMovement.Right:
			return base.transform.right * signMovement;
		case localMovement.Up:
			return base.transform.up * signMovement;
		case localMovement.Backward:
			return base.transform.forward * -1f * signMovement;
		case localMovement.Down:
			return base.transform.up * -1f * signMovement;
		default:
			return Vector3.zero;
		}
	}
}
